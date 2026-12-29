using System;
using System.Data;
using System.Data.SqlClient;

namespace Control_Gym.Capa_de_datos
{
    internal class MembresiaRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public DataTable ObtenerTodos()
        {
            DesactivarVencidosAutomaticamente();

            return HelperBD.EjecutarLectura(@"
        SELECT m.cod_membresia, m.cod_tipo_membresia, m.id_socio, s.dni_socio, (s.nombre + ' ' + s.apellido) AS nombre_completo,
               m.fecha_inicio, m.fecha_fin, t.nombre AS tipo_membresia, CAST(t.precio AS INT) AS precio, t.cantidad_dias, m.estado
        FROM membresias m
        LEFT JOIN tipos_membresias t ON m.cod_tipo_membresia = t.cod_tipo_membresia
        LEFT JOIN socios s ON m.id_socio = s.id_socio
        ORDER BY m.fecha_inicio DESC;");
        }

        public int Guardar(int codTipoMembresia, int idSocio, DateTime fechaInicio, DateTime fechaFin, int idSesionCaja, string dniEmpleado, string medioPago)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            return HelperBD.EjecutarTransaccionConRetorno<int>((conn, tx) =>
            {
                using (SqlCommand cmdCheckSocio = new SqlCommand(
                    "IF NOT EXISTS (SELECT 1 FROM socios WHERE id_socio = @id_socio AND estado = 1) RAISERROR('No se puede asignar una membresía a un socio desactivado.', 16, 1);", conn, tx))
                {
                    cmdCheckSocio.Parameters.AddWithValue("@id_socio", idSocio);
                    cmdCheckSocio.ExecuteNonQuery();
                }

                using (SqlCommand cmdCheckTipo = new SqlCommand(
                    "IF NOT EXISTS (SELECT 1 FROM tipos_membresias WHERE cod_tipo_membresia = @cod_tipo AND ISNULL(estado, 1) = 1) RAISERROR('El tipo de membresía seleccionado se encuentra desactivado.', 16, 1);", conn, tx))
                {
                    cmdCheckTipo.Parameters.AddWithValue("@cod_tipo", codTipoMembresia);
                    cmdCheckTipo.ExecuteNonQuery();
                }

                int idMembresia;
                string queryMem = "INSERT INTO membresias (cod_tipo_membresia, id_socio, fecha_inicio, fecha_fin, estado) VALUES (@cod_tipo, @id_socio, @inicio, @fin, 1); SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(queryMem, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@cod_tipo", codTipoMembresia);
                    cmd.Parameters.AddWithValue("@id_socio", idSocio);
                    cmd.Parameters.AddWithValue("@inicio", fechaInicio.Date);
                    cmd.Parameters.AddWithValue("@fin", fechaFin.Date);
                    idMembresia = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmdCuota = new SqlCommand("sp_RegistrarCuota", conn, tx))
                {
                    cmdCuota.CommandType = CommandType.StoredProcedure;
                    cmdCuota.Parameters.AddWithValue("@cod_membresia", idMembresia);
                    cmdCuota.Parameters.AddWithValue("@id_sesion", idSesionCaja);
                    cmdCuota.Parameters.AddWithValue("@dni", dniEmpNorm);
                    cmdCuota.Parameters.AddWithValue("@medio_pago", medioPago);
                    cmdCuota.ExecuteNonQuery();
                }

                string nombrePlan = ObtenerNombreTipoMembresia(conn, tx, codTipoMembresia);
                RegistrarAuditoria(conn, tx, idMembresia, dniEmpNorm,
                    $"Alta de membresía | Plan: {nombrePlan} ({fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}) | Pago: {medioPago}");

                return idMembresia;
            });
        }

        // 🛡️ Modificar: corrige plan y fecha inicio (±3 días), actualiza cuota/caja y audita Antes -> Después
        public void Modificar(int codMembresia, int codTipoMembresia, DateTime fechaInicio, DateTime fechaFin, string medioPagoNuevo, string dniEmpleado)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);
            string medioPagoLimpio = (medioPagoNuevo ?? string.Empty).Trim();

            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                string resumenAnterior = ObtenerResumenMembresia(conn, tx, codMembresia);

                string nombrePlanNuevo = $"Plan #{codTipoMembresia}";
                long precioNuevo = 0;

                using (SqlCommand cmdPlan = new SqlCommand("SELECT nombre, precio FROM tipos_membresias WHERE cod_tipo_membresia = @tipo", conn, tx))
                {
                    cmdPlan.Parameters.AddWithValue("@tipo", codTipoMembresia);
                    using (SqlDataReader dr = cmdPlan.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nombrePlanNuevo = dr["nombre"]?.ToString() ?? nombrePlanNuevo;
                            precioNuevo = Convert.ToInt64(dr["precio"]);
                        }
                    }
                }

                using (SqlCommand cmdMembresia = new SqlCommand(
                    "UPDATE membresias SET cod_tipo_membresia = @tipo, fecha_inicio = @inicio, fecha_fin = @fin WHERE cod_membresia = @id", conn, tx))
                {
                    cmdMembresia.Parameters.AddWithValue("@tipo", codTipoMembresia);
                    cmdMembresia.Parameters.AddWithValue("@inicio", fechaInicio.Date);
                    cmdMembresia.Parameters.AddWithValue("@fin", fechaFin.Date);
                    cmdMembresia.Parameters.AddWithValue("@id", codMembresia);
                    cmdMembresia.ExecuteNonQuery();
                }

                int codCuota = 0;
                long montoAnterior = 0;
                DateTime fechaPagoCuota = DateTime.MinValue;
                string medioPagoAnterior = string.Empty;

                using (SqlCommand cmdGetCuota = new SqlCommand(
                    "SELECT TOP 1 cod_cuota, monto, fecha_pago FROM cuotas WHERE cod_membresia = @id AND estado = 1 ORDER BY cod_cuota DESC", conn, tx))
                {
                    cmdGetCuota.Parameters.AddWithValue("@id", codMembresia);
                    using (SqlDataReader dr = cmdGetCuota.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            codCuota = Convert.ToInt32(dr["cod_cuota"]);
                            montoAnterior = Convert.ToInt64(dr["monto"]);
                            fechaPagoCuota = Convert.ToDateTime(dr["fecha_pago"]);
                        }
                    }
                }

                if (codCuota > 0)
                {
                    using (SqlCommand cmdGetMedio = new SqlCommand(@"
                        SELECT TOP 1 medio_pago
                        FROM movimientos_caja
                        WHERE tipo = 'Ingreso'
                          AND estado = 1
                          AND monto = @montoAnt
                          AND ABS(DATEDIFF(SECOND, fecha, @fechaPago)) <= 5
                          AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%')", conn, tx))
                    {
                        cmdGetMedio.Parameters.AddWithValue("@montoAnt", montoAnterior);
                        cmdGetMedio.Parameters.AddWithValue("@fechaPago", fechaPagoCuota);
                        object resMedio = cmdGetMedio.ExecuteScalar();
                        if (resMedio != null && resMedio != DBNull.Value)
                            medioPagoAnterior = resMedio.ToString().Trim();
                    }

                    if (string.IsNullOrWhiteSpace(medioPagoLimpio))
                        medioPagoLimpio = medioPagoAnterior;

                    if (montoAnterior != precioNuevo || !string.Equals(medioPagoAnterior, medioPagoLimpio, StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlCommand cmdUpdCuota = new SqlCommand(@"
                            UPDATE cuotas SET monto = @monto WHERE cod_cuota = @codCuota;
                            IF COL_LENGTH('cuotas', 'medio_pago') IS NOT NULL
                                EXEC sp_executesql N'UPDATE cuotas SET medio_pago = @mp WHERE cod_cuota = @cc', N'@mp NVARCHAR(50), @cc INT', @mp = @medioPago, @cc = @codCuota;", conn, tx))
                        {
                            cmdUpdCuota.Parameters.AddWithValue("@monto", precioNuevo);
                            cmdUpdCuota.Parameters.AddWithValue("@codCuota", codCuota);
                            cmdUpdCuota.Parameters.AddWithValue("@medioPago", medioPagoLimpio);
                            cmdUpdCuota.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdUpdMov = new SqlCommand(@"
                            UPDATE TOP (1) movimientos_caja
                            SET monto = @montoNuevo,
                                medio_pago = CASE WHEN @medioPago <> '' THEN @medioPago ELSE medio_pago END,
                                concepto = CASE 
                                    WHEN CHARINDEX('(', concepto) > 0 AND CHARINDEX(')', concepto) > CHARINDEX('(', concepto)
                                        THEN CONCAT(LEFT(concepto, CHARINDEX('(', concepto)), @planNuevo, SUBSTRING(concepto, CHARINDEX(')', concepto), LEN(concepto)))
                                    ELSE concepto
                                END
                            WHERE tipo = 'Ingreso'
                              AND estado = 1
                              AND monto = @montoAnt
                              AND ABS(DATEDIFF(SECOND, fecha, @fechaPago)) <= 5
                              AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%')", conn, tx))
                        {
                            cmdUpdMov.Parameters.AddWithValue("@montoNuevo", precioNuevo);
                            cmdUpdMov.Parameters.AddWithValue("@medioPago", medioPagoLimpio);
                            cmdUpdMov.Parameters.AddWithValue("@planNuevo", nombrePlanNuevo);
                            cmdUpdMov.Parameters.AddWithValue("@montoAnt", montoAnterior);
                            cmdUpdMov.Parameters.AddWithValue("@fechaPago", fechaPagoCuota);
                            cmdUpdMov.ExecuteNonQuery();
                        }
                    }
                }

                string detallePago = !string.IsNullOrWhiteSpace(medioPagoLimpio) && !string.Equals(medioPagoAnterior, medioPagoLimpio, StringComparison.OrdinalIgnoreCase)
                    ? $" | Pago: {(string.IsNullOrWhiteSpace(medioPagoAnterior) ? "N/D" : medioPagoAnterior)} -> {medioPagoLimpio}"
                    : (string.IsNullOrWhiteSpace(medioPagoLimpio) ? "" : $" | Pago: {medioPagoLimpio}");

                RegistrarAuditoria(conn, tx, codMembresia, dniEmpNorm,
                    $"Edición directa | Antes: {resumenAnterior} -> Después: {nombrePlanNuevo} (${precioNuevo:N0}) [{fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}]{detallePago}");
            });
        }

        // 🛡️ Desactivar con auditoría completa (indica si anuló o conservó finanzas)
        public void Desactivar(int idMembresia, bool anularFinanzas, string dniEmpleado)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                string resumenAnterior = ObtenerResumenMembresia(conn, tx, idMembresia);

                using (SqlCommand cmdMembresia = new SqlCommand("UPDATE membresias SET estado = 0 WHERE cod_membresia = @id", conn, tx))
                {
                    cmdMembresia.Parameters.AddWithValue("@id", idMembresia);
                    cmdMembresia.ExecuteNonQuery();
                }

                if (anularFinanzas)
                {
                    int codCuota = 0;
                    long montoCuota = 0;
                    DateTime fechaPagoCuota = DateTime.MinValue;

                    using (SqlCommand cmdGetCuota = new SqlCommand(
                        "SELECT TOP 1 cod_cuota, monto, fecha_pago FROM cuotas WHERE cod_membresia = @id AND estado = 1 ORDER BY cod_cuota DESC", conn, tx))
                    {
                        cmdGetCuota.Parameters.AddWithValue("@id", idMembresia);
                        using (SqlDataReader dr = cmdGetCuota.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                codCuota = Convert.ToInt32(dr["cod_cuota"]);
                                montoCuota = Convert.ToInt64(dr["monto"]);
                                fechaPagoCuota = Convert.ToDateTime(dr["fecha_pago"]);
                            }
                        }
                    }

                    if (codCuota > 0)
                    {
                        using (SqlCommand cmdCuota = new SqlCommand("UPDATE cuotas SET estado = 0 WHERE cod_cuota = @codCuota", conn, tx))
                        {
                            cmdCuota.Parameters.AddWithValue("@codCuota", codCuota);
                            cmdCuota.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdAnularMov = new SqlCommand(@"
                            UPDATE TOP (1) movimientos_caja
                            SET estado = 0
                            WHERE tipo = 'Ingreso'
                              AND estado = 1
                              AND monto = @monto
                              AND ABS(DATEDIFF(SECOND, fecha, @fechaPago)) <= 5
                              AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%')", conn, tx))
                        {
                            cmdAnularMov.Parameters.AddWithValue("@monto", montoCuota);
                            cmdAnularMov.Parameters.AddWithValue("@fechaPago", fechaPagoCuota);
                            cmdAnularMov.ExecuteNonQuery();
                        }
                    }
                }

                RegistrarAuditoria(conn, tx, idMembresia, dniEmpNorm,
                    $"Desactivación | {resumenAnterior} | Cuota vigente anulada: {(anularFinanzas ? "Sí (historial previo conservado)" : "No")}");
            });
        }

        public void Activar(int id)
        {
            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmdMembresia = new SqlCommand("UPDATE membresias SET estado = 1 WHERE cod_membresia = @id", conn, tx))
                {
                    cmdMembresia.Parameters.AddWithValue("@id", id);
                    cmdMembresia.ExecuteNonQuery();
                }
            });
        }

        public bool RenovarMembresia(int codMembresia, int nuevoCodTipo, DateTime fechaInicio, DateTime fechaFin, int id_sesion_caja, string dni, string medio_pago)
        {
            string dniNorm = NormalizarDni(dni);

            try
            {
                return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
                {
                    using (SqlCommand cmdActSocio = new SqlCommand(@"
                        UPDATE socios
                        SET estado = 1
                        WHERE id_socio = (SELECT id_socio FROM membresias WHERE cod_membresia = @id)
                          AND estado = 0;", conn, tx))
                    {
                        cmdActSocio.Parameters.AddWithValue("@id", codMembresia);
                        cmdActSocio.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdCheckTipo = new SqlCommand(
                        "IF NOT EXISTS (SELECT 1 FROM tipos_membresias WHERE cod_tipo_membresia = @tipo AND ISNULL(estado, 1) = 1) RAISERROR('El tipo de membresía seleccionado se encuentra desactivado.', 16, 1);", conn, tx))
                    {
                        cmdCheckTipo.Parameters.AddWithValue("@tipo", nuevoCodTipo);
                        cmdCheckTipo.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdCheckDuplicada = new SqlCommand(@"
                        IF EXISTS (
                            SELECT 1 FROM membresias
                            WHERE id_socio = (SELECT id_socio FROM membresias WHERE cod_membresia = @id)
                              AND estado = 1
                              AND cod_membresia <> @id
                        )
                        RAISERROR('El socio ya posee otra membresía activa.', 16, 1);", conn, tx))
                    {
                        cmdCheckDuplicada.Parameters.AddWithValue("@id", codMembresia);
                        cmdCheckDuplicada.ExecuteNonQuery();
                    }

                    string resumenAnterior = ObtenerResumenMembresia(conn, tx, codMembresia);

                    using (SqlCommand cmdUpdate = new SqlCommand("UPDATE membresias SET cod_tipo_membresia = @tipo, fecha_inicio = @inicio, fecha_fin = @fin, estado = 1 WHERE cod_membresia = @id", conn, tx))
                    {
                        cmdUpdate.Parameters.AddWithValue("@tipo", nuevoCodTipo);
                        cmdUpdate.Parameters.AddWithValue("@inicio", fechaInicio.Date);
                        cmdUpdate.Parameters.AddWithValue("@fin", fechaFin.Date);
                        cmdUpdate.Parameters.AddWithValue("@id", codMembresia);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdCuota = new SqlCommand("sp_RegistrarCuota", conn, tx))
                    {
                        cmdCuota.CommandType = CommandType.StoredProcedure;
                        cmdCuota.Parameters.AddWithValue("@cod_membresia", codMembresia);
                        cmdCuota.Parameters.AddWithValue("@id_sesion", id_sesion_caja);
                        cmdCuota.Parameters.AddWithValue("@dni", dniNorm);
                        cmdCuota.Parameters.AddWithValue("@medio_pago", medio_pago);
                        cmdCuota.ExecuteNonQuery();
                    }

                    string nombrePlan = ObtenerNombreTipoMembresia(conn, tx, nuevoCodTipo);
                    RegistrarAuditoria(conn, tx, codMembresia, dniNorm,
                        $"Renovación | Antes: {resumenAnterior} -> Después: {nombrePlan} ({fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}) | Pago: {medio_pago}");
                });
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show($"⚠️ {ex.Message}", "Operación Bloqueada", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }
        }

        public bool TieneTipoMembresia(int id_socio, int cod_tipo)
        {
            int count = HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM membresias WHERE id_socio = @id_socio AND cod_tipo_membresia = @cod_tipo AND estado = 1", cmd =>
            {
                cmd.Parameters.AddWithValue("@id_socio", id_socio);
                cmd.Parameters.AddWithValue("@cod_tipo", cod_tipo);
            });
            return count > 0;
        }

        public bool SocioTieneMembresiaActiva(int id_socio)
        {
            int count = HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM membresias WHERE id_socio = @id_socio AND estado = 1", cmd =>
            {
                cmd.Parameters.AddWithValue("@id_socio", id_socio);
            });
            return count > 0;
        }

        public bool SocioTieneMembresiaInactiva(int id_socio, out int codMembresiaInactiva)
        {
            codMembresiaInactiva = -1;
            object result = HelperBD.EjecutarEscalar<object>("SELECT TOP 1 cod_membresia FROM membresias WHERE id_socio = @id_socio AND estado = 0 ORDER BY fecha_fin DESC", cmd =>
            {
                cmd.Parameters.AddWithValue("@id_socio", id_socio);
            });

            if (result != null && result != DBNull.Value)
            {
                codMembresiaInactiva = Convert.ToInt32(result);
                return true;
            }
            return false;
        }

        public void ActivarConOpcionDeCuota(int idMembresia, bool crearNuevaCuota, int idSesionCaja, string dniEmpleado, string medioPago)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                string resumenActual = ObtenerResumenMembresia(conn, tx, idMembresia);

                using (SqlCommand cmdMembresia = new SqlCommand("UPDATE membresias SET estado = 1 WHERE cod_membresia = @id", conn, tx))
                {
                    cmdMembresia.Parameters.AddWithValue("@id", idMembresia);
                    cmdMembresia.ExecuteNonQuery();
                }

                if (crearNuevaCuota)
                {
                    using (SqlCommand cmdCuota = new SqlCommand("sp_RegistrarCuota", conn, tx))
                    {
                        cmdCuota.CommandType = CommandType.StoredProcedure;
                        cmdCuota.Parameters.AddWithValue("@cod_membresia", idMembresia);
                        cmdCuota.Parameters.AddWithValue("@id_sesion", idSesionCaja);
                        cmdCuota.Parameters.AddWithValue("@dni", dniEmpNorm);
                        cmdCuota.Parameters.AddWithValue("@medio_pago", medioPago);
                        cmdCuota.ExecuteNonQuery();
                    }
                }

                string detalleCobro = crearNuevaCuota ? $"Nueva cuota cobrada ({medioPago})" : "Cuota previa conservada";
                RegistrarAuditoria(conn, tx, idMembresia, dniEmpNorm,
                    $"Reactivación | {resumenActual} | {detalleCobro}");
            });
        }

        public DataRow ObtenerDatosMembresia(int codMembresia)
        {
            DataTable dt = HelperBD.EjecutarLectura(@"
                SELECT m.cod_tipo_membresia, m.fecha_inicio, m.fecha_fin, m.estado,
                       ISNULL((
                           SELECT TOP 1 mc.medio_pago
                           FROM cuotas c
                           INNER JOIN movimientos_caja mc
                               ON mc.tipo = 'Ingreso'
                              AND mc.monto = c.monto
                              AND ABS(DATEDIFF(SECOND, mc.fecha, c.fecha_pago)) <= 5
                              AND (mc.concepto LIKE '%Membresía%' OR mc.concepto LIKE '%Renovación%')
                           WHERE c.cod_membresia = m.cod_membresia
                           ORDER BY c.cod_cuota DESC
                       ), '') AS medio_pago
                FROM membresias m
                WHERE m.cod_membresia = @id",
                cmd => cmd.Parameters.AddWithValue("@id", codMembresia));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // 🛡️ Solo computa ediciones directas para no consumir el cupo con altas, renovaciones o bajas
        public int ContarEdicionesMes(int codMembresia)
        {
            return HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM auditoria_membresias WHERE cod_membresia = @id AND detalle LIKE 'Edición directa%' AND MONTH(fecha_edicion) = MONTH(GETDATE()) AND YEAR(fecha_edicion) = YEAR(GETDATE())",
                cmd => cmd.Parameters.AddWithValue("@id", codMembresia));
        }

        public int ContarEdicionesEmpleadoMes(string dniEmpleado)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);
            return HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM auditoria_membresias WHERE dni_empleado = @dni AND detalle LIKE 'Edición directa%' AND MONTH(fecha_edicion) = MONTH(GETDATE()) AND YEAR(fecha_edicion) = YEAR(GETDATE())",
                cmd => cmd.Parameters.AddWithValue("@dni", dniEmpNorm));
        }

        private string ObtenerNombreTipoMembresia(SqlConnection conn, SqlTransaction tx, int codTipo)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT nombre FROM tipos_membresias WHERE cod_tipo_membresia = @tipo", conn, tx))
            {
                cmd.Parameters.AddWithValue("@tipo", codTipo);
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value ? res.ToString() : $"Plan #{codTipo}";
            }
        }

        private string ObtenerResumenMembresia(SqlConnection conn, SqlTransaction tx, int codMembresia)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT t.nombre AS tipo, ISNULL(t.precio, 0) AS precio, m.fecha_inicio, m.fecha_fin
                FROM membresias m
                LEFT JOIN tipos_membresias t ON m.cod_tipo_membresia = t.cod_tipo_membresia
                WHERE m.cod_membresia = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", codMembresia);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        string tipo = dr["tipo"]?.ToString() ?? "N/D";
                        long precio = Convert.ToInt64(dr["precio"]);
                        DateTime ini = Convert.ToDateTime(dr["fecha_inicio"]);
                        DateTime fin = Convert.ToDateTime(dr["fecha_fin"]);
                        return $"{tipo} (${precio:N0}) [{ini:dd/MM/yyyy} al {fin:dd/MM/yyyy}]";
                    }
                }
            }
            return "Sin datos previos";
        }

        private void RegistrarAuditoria(SqlConnection conn, SqlTransaction tx, int codMembresia, string dniEmpleado, string detalle)
        {
            using (SqlCommand cmdAuditoria = new SqlCommand("INSERT INTO auditoria_membresias (cod_membresia, dni_empleado, detalle) VALUES (@id, @dni, @detalle)", conn, tx))
            {
                cmdAuditoria.Parameters.AddWithValue("@id", codMembresia);
                cmdAuditoria.Parameters.AddWithValue("@dni", NormalizarDni(dniEmpleado));
                cmdAuditoria.Parameters.AddWithValue("@detalle", detalle);
                cmdAuditoria.ExecuteNonQuery();
            }
        }

        public DataTable ObtenerHistorialCambios() =>
            HelperBD.EjecutarLectura(@"
                SELECT a.id_auditoria,
                       a.fecha_edicion,
                       ISNULL(p.nombre + ' ' + p.apellido, 'Doc: ' + a.dni_empleado) AS empleado,
                       ISNULL(s.dni_socio, '-') AS dni_socio,
                       ISNULL(s.nombre + ' ' + s.apellido, 'Socio eliminado') AS socio,
                       a.detalle
                FROM auditoria_membresias a
                LEFT JOIN perfiles p ON a.dni_empleado = p.dni
                LEFT JOIN membresias m ON a.cod_membresia = m.cod_membresia
                LEFT JOIN socios s ON m.id_socio = s.id_socio
                ORDER BY a.fecha_edicion DESC;"
            );

        // 🛡️ Reactiva una membresía vigente junto con su última cuota asociada en la sesión de caja abierta
        public void ReactivarMembresiaYCuota(int idMembresia, int idSesionCaja, string dniEmpleado)
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            try
            {
                HelperBD.EjecutarAccionTransaccional((conn, tx) =>
                {
                    using (SqlCommand cmdCheckSocio = new SqlCommand(@"
                        IF NOT EXISTS (
                            SELECT 1 FROM membresias m
                            INNER JOIN socios s ON m.id_socio = s.id_socio
                            WHERE m.cod_membresia = @id AND s.estado = 1
                        )
                        RAISERROR('No se puede reactivar la membresía de un socio desactivado.', 16, 1);", conn, tx))
                    {
                        cmdCheckSocio.Parameters.AddWithValue("@id", idMembresia);
                        cmdCheckSocio.ExecuteNonQuery();
                    }

                    string resumenActual = ObtenerResumenMembresia(conn, tx, idMembresia);

                    using (SqlCommand cmdMembresia = new SqlCommand("UPDATE membresias SET estado = 1 WHERE cod_membresia = @id", conn, tx))
                    {
                        cmdMembresia.Parameters.AddWithValue("@id", idMembresia);
                        cmdMembresia.ExecuteNonQuery();
                    }

                    int codCuota = 0;
                    long montoCuota = 0;
                    DateTime fechaPagoCuota = DateTime.MinValue;

                    using (SqlCommand cmdGetCuota = new SqlCommand(
                        "SELECT TOP 1 cod_cuota, monto, fecha_pago FROM cuotas WHERE cod_membresia = @id AND estado = 0 ORDER BY cod_cuota DESC", conn, tx))
                    {
                        cmdGetCuota.Parameters.AddWithValue("@id", idMembresia);
                        using (SqlDataReader dr = cmdGetCuota.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                codCuota = Convert.ToInt32(dr["cod_cuota"]);
                                montoCuota = Convert.ToInt64(dr["monto"]);
                                fechaPagoCuota = Convert.ToDateTime(dr["fecha_pago"]);
                            }
                        }
                    }

                    if (codCuota > 0)
                    {
                        using (SqlCommand cmdActCuota = new SqlCommand("UPDATE cuotas SET estado = 1 WHERE cod_cuota = @codCuota", conn, tx))
                        {
                            cmdActCuota.Parameters.AddWithValue("@codCuota", codCuota);
                            cmdActCuota.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdActMov = new SqlCommand(@"
                            UPDATE TOP (1) movimientos_caja
                            SET estado = 1,
                                id_sesion = CASE WHEN @idSesion > 0 THEN @idSesion ELSE id_sesion END,
                                fecha = CASE WHEN @idSesion > 0 THEN GETDATE() ELSE fecha END
                            WHERE tipo = 'Ingreso'
                              AND estado = 0
                              AND monto = @monto
                              AND ABS(DATEDIFF(SECOND, fecha, @fechaPago)) <= 5
                              AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%')", conn, tx))
                        {
                            cmdActMov.Parameters.AddWithValue("@idSesion", idSesionCaja);
                            cmdActMov.Parameters.AddWithValue("@monto", montoCuota);
                            cmdActMov.Parameters.AddWithValue("@fechaPago", fechaPagoCuota);
                            cmdActMov.ExecuteNonQuery();
                        }
                    }

                    RegistrarAuditoria(conn, tx, idMembresia, dniEmpNorm,
                        $"Reactivación | {resumenActual} | Cuota asociada reactivada en caja");
                });
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show($"⚠️ {ex.Message}", "Operación Bloqueada", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        public void DesactivarVencidosAutomaticamente()
        {
            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                // 1. Desactivar membresías vencidas (sin tocar cuotas ni movimientos_caja)
                using (SqlCommand cmdMem = new SqlCommand(@"
            UPDATE membresias
            SET estado = 0
            WHERE estado = 1
              AND CAST(fecha_fin AS DATE) < CAST(GETDATE() AS DATE);", conn, tx))
                {
                    cmdMem.ExecuteNonQuery();
                }

                // 2. Desactivar socios activos cuya membresía más reciente ya venció
                //    (no afecta socios sin membresía ni socios con alguna membresía vigente)
                using (SqlCommand cmdSoc = new SqlCommand(@"
            ;WITH UltimaMembresia AS (
                SELECT
                    id_socio,
                    fecha_fin,
                    ROW_NUMBER() OVER (
                        PARTITION BY id_socio
                        ORDER BY fecha_fin DESC, cod_membresia DESC
                    ) AS rn
                FROM membresias
            )
            UPDATE s
            SET s.estado = 0
            FROM socios s
            INNER JOIN UltimaMembresia um
                ON um.id_socio = s.id_socio
               AND um.rn = 1
            WHERE s.estado = 1
              AND CAST(um.fecha_fin AS DATE) < CAST(GETDATE() AS DATE)
              AND NOT EXISTS (
                  SELECT 1
                  FROM membresias m2
                  WHERE m2.id_socio = s.id_socio
                    AND m2.estado = 1
                    AND CAST(m2.fecha_fin AS DATE) >= CAST(GETDATE() AS DATE)
              );", conn, tx))
                {
                    cmdSoc.ExecuteNonQuery();
                }
            });
        }
    }
}