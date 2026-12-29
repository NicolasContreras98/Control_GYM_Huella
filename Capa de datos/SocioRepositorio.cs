using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_datos
{
    public class SocioRepositorio
    {
        public class InfoMembresiaSocio
        {
            public int CodMembresia { get; set; }
            public string TipoMembresia { get; set; }
            public DateTime FechaFin { get; set; }
            public bool EstadoMembresia { get; set; }
            public bool EstaVigentePorFecha => FechaFin.Date >= DateTime.Today;
        }

        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public DataTable CargarDatos()
        {
            new MembresiaRepositorio().DesactivarVencidosAutomaticamente();

            return HelperBD.EjecutarLectura(
                "SELECT id_socio, dni_socio, nombre, apellido, CASE WHEN estado = 1 THEN 'ACTIVO' ELSE 'INACTIVO' END AS estado, telefono, fecha_nac, domicilio, email, fecha_creacion, foto FROM socios");
        }

        public DataTable ObtenerDatosSocio(int idSocio) =>
            HelperBD.EjecutarLectura("SELECT s.nombre, s.apellido, s.dni_socio, s.foto, m.cod_tipo_membresia, m.fecha_inicio, m.fecha_fin, CAST(DATEDIFF(DAY, GETDATE(), m.fecha_fin) AS INT) as diferencia FROM socios s LEFT JOIN membresias m ON s.id_socio = m.id_socio WHERE s.id_socio = @id_socio",
                cmd => cmd.Parameters.AddWithValue("@id_socio", idSocio));

        public int TraerIdSocioPorDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            return HelperBD.EjecutarEscalar<int>("SELECT CAST(id_socio AS INT) FROM socios WHERE dni_socio = @dni_socio",
                cmd => cmd.Parameters.AddWithValue("@dni_socio", dniNorm));
        }

        public void GuardarSocio(string dni, string nombre, string apellido, bool estado, DateTime fechaNacimiento, string telefono, string domicilio, string email, byte[] huella, byte[] foto)
        {
            string dniNorm = NormalizarDni(dni);
            HelperBD.EjecutarAccion("sp_GuardarSocioConHuella", cmd =>
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dni", dniNorm);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@fechaNacimiento", fechaNacimiento);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@domicilio", domicilio);
                cmd.Parameters.AddWithValue("@email", email);

                SqlParameter paramHuella = new SqlParameter("@huella", SqlDbType.VarBinary, -1);
                paramHuella.Value = (object)huella ?? DBNull.Value;
                cmd.Parameters.Add(paramHuella);

                SqlParameter paramFoto = new SqlParameter("@foto", SqlDbType.VarBinary, -1);
                paramFoto.Value = (object)foto ?? DBNull.Value;
                cmd.Parameters.Add(paramFoto);
            });
        }

        public bool ModificarSocio(int id_socio, string dni, string nombre, string apellido, bool estado, DateTime fechaNacimiento, string telefono, string domicilio, string email, byte[] foto)
        {
            string dniNorm = NormalizarDni(dni);
            string query = @"UPDATE socios 
                    SET dni_socio = @dni, nombre = @nombre, apellido = @apellido, estado = @estado,
                        fecha_nac = @fechaNacimiento, telefono = @telefono, 
                        domicilio = @domicilio, email = @email, foto = @foto 
                    WHERE id_socio = @id_socio";

            bool exito = HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_socio", id_socio);
                    cmd.Parameters.AddWithValue("@dni", dniNorm);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@apellido", apellido);
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@fechaNacimiento", fechaNacimiento);
                    cmd.Parameters.AddWithValue("@telefono", telefono);
                    cmd.Parameters.AddWithValue("@domicilio", domicilio);
                    cmd.Parameters.AddWithValue("@email", email);

                    SqlParameter paramFoto = new SqlParameter("@foto", SqlDbType.VarBinary, -1);
                    paramFoto.Value = (object)foto ?? DBNull.Value;
                    cmd.Parameters.Add(paramFoto);

                    cmd.ExecuteNonQuery();
                }
            });

            if (exito) MessageBox.Show("✨ Datos del socio modificados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return exito;
        }

        public InfoMembresiaSocio ObtenerUltimaMembresiaSocio(int id_socio)
        {
            DataTable dt = HelperBD.EjecutarLectura(@"
                SELECT TOP 1 m.cod_membresia, m.fecha_fin, m.estado, ISNULL(t.nombre, 'Membresía') AS tipo_membresia
                FROM membresias m
                LEFT JOIN tipos_membresias t ON m.cod_tipo_membresia = t.cod_tipo_membresia
                WHERE m.id_socio = @id_socio
                ORDER BY m.fecha_fin DESC, m.cod_membresia DESC",
                cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio));

            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new InfoMembresiaSocio
            {
                CodMembresia = Convert.ToInt32(r["cod_membresia"]),
                TipoMembresia = r["tipo_membresia"].ToString(),
                FechaFin = Convert.ToDateTime(r["fecha_fin"]),
                EstadoMembresia = r["estado"] != DBNull.Value && Convert.ToBoolean(r["estado"])
            };
        }

        public bool TieneMembresiaActiva(int id_socio)
        {
            return HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM membresias WHERE id_socio = @id_socio AND estado = 1 AND CAST(fecha_fin AS DATE) >= CAST(GETDATE() AS DATE)",
                cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio)) > 0;
        }

        public void ActivarSocio(int id_socio, bool reactivarMembresiaVigente = false, int idSesionCaja = 0, string dniEmpleado = "")
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            bool exito = HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE socios SET estado = 1 WHERE id_socio = @id_socio", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_socio", id_socio);
                    cmd.ExecuteNonQuery();
                }

                if (reactivarMembresiaVigente)
                {
                    int codMembresia = 0;
                    using (SqlCommand cmdGetMem = new SqlCommand(@"
                        SELECT TOP 1 cod_membresia
                        FROM membresias
                        WHERE id_socio = @id_socio AND estado = 0 AND CAST(fecha_fin AS DATE) >= CAST(GETDATE() AS DATE)
                        ORDER BY fecha_fin DESC, cod_membresia DESC", conn, tx))
                    {
                        cmdGetMem.Parameters.AddWithValue("@id_socio", id_socio);
                        object res = cmdGetMem.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                            codMembresia = Convert.ToInt32(res);
                    }

                    if (codMembresia > 0)
                    {
                        using (SqlCommand cmdActMem = new SqlCommand("UPDATE membresias SET estado = 1 WHERE cod_membresia = @codMem", conn, tx))
                        {
                            cmdActMem.Parameters.AddWithValue("@codMem", codMembresia);
                            cmdActMem.ExecuteNonQuery();
                        }

                        // Reactivar únicamente la última cuota anulada de esa membresía vigente
                        int codCuota = 0;
                        long montoCuota = 0;
                        DateTime fechaPagoCuota = DateTime.MinValue;

                        using (SqlCommand cmdGetCuota = new SqlCommand(
                            "SELECT TOP 1 cod_cuota, monto, fecha_pago FROM cuotas WHERE cod_membresia = @codMem AND estado = 0 ORDER BY cod_cuota DESC", conn, tx))
                        {
                            cmdGetCuota.Parameters.AddWithValue("@codMem", codMembresia);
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

                        if (!string.IsNullOrWhiteSpace(dniEmpNorm))
                        {
                            using (SqlCommand cmdAud = new SqlCommand(
                                "INSERT INTO auditoria_membresias (cod_membresia, dni_empleado, detalle) VALUES (@id, @dni, @detalle)", conn, tx))
                            {
                                cmdAud.Parameters.AddWithValue("@id", codMembresia);
                                cmdAud.Parameters.AddWithValue("@dni", dniEmpNorm);
                                cmdAud.Parameters.AddWithValue("@detalle", "Reactivación automática por alta de socio | Membresía y cuota vigente reactivadas");
                                cmdAud.ExecuteNonQuery();
                            }
                        }
                    }
                }
            });

            if (exito) MessageBox.Show("✨ El socio ha sido activado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void DesactivarSocio(int id_socio, bool desactivarFinanzas, string dniEmpleado = "")
        {
            string dniEmpNorm = NormalizarDni(dniEmpleado);

            bool exito = HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE socios SET estado = 0 WHERE id_socio = @id_socio", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_socio", id_socio);
                    cmd.ExecuteNonQuery();
                }

                if (desactivarFinanzas)
                {
                    int codMembresia = 0;
                    using (SqlCommand cmdGetMem = new SqlCommand(@"
                        SELECT TOP 1 cod_membresia
                        FROM membresias
                        WHERE id_socio = @id_socio AND estado = 1
                        ORDER BY fecha_fin DESC, cod_membresia DESC", conn, tx))
                    {
                        cmdGetMem.Parameters.AddWithValue("@id_socio", id_socio);
                        object res = cmdGetMem.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                            codMembresia = Convert.ToInt32(res);
                    }

                    if (codMembresia > 0)
                    {
                        using (SqlCommand cmdDesMem = new SqlCommand("UPDATE membresias SET estado = 0 WHERE cod_membresia = @codMem", conn, tx))
                        {
                            cmdDesMem.Parameters.AddWithValue("@codMem", codMembresia);
                            cmdDesMem.ExecuteNonQuery();
                        }

                        // Anular SOLO la última cuota vigente, conservando las cuotas históricas anteriores
                        int codCuota = 0;
                        long montoCuota = 0;
                        DateTime fechaPagoCuota = DateTime.MinValue;

                        using (SqlCommand cmdGetCuota = new SqlCommand(
                            "SELECT TOP 1 cod_cuota, monto, fecha_pago FROM cuotas WHERE cod_membresia = @codMem AND estado = 1 ORDER BY cod_cuota DESC", conn, tx))
                        {
                            cmdGetCuota.Parameters.AddWithValue("@codMem", codMembresia);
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
                            using (SqlCommand cmdAnularCuota = new SqlCommand("UPDATE cuotas SET estado = 0 WHERE cod_cuota = @codCuota", conn, tx))
                            {
                                cmdAnularCuota.Parameters.AddWithValue("@codCuota", codCuota);
                                cmdAnularCuota.ExecuteNonQuery();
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

                        if (!string.IsNullOrWhiteSpace(dniEmpNorm))
                        {
                            using (SqlCommand cmdAud = new SqlCommand(
                                "INSERT INTO auditoria_membresias (cod_membresia, dni_empleado, detalle) VALUES (@id, @dni, @detalle)", conn, tx))
                            {
                                cmdAud.Parameters.AddWithValue("@id", codMembresia);
                                cmdAud.Parameters.AddWithValue("@dni", dniEmpNorm);
                                cmdAud.Parameters.AddWithValue("@detalle", "Desactivación automática por baja de socio | Cuota vigente anulada (historial previo conservado)");
                                cmdAud.ExecuteNonQuery();
                            }
                        }
                    }
                }
            });

            if (exito) MessageBox.Show("✨ El socio ha sido desactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 🌟 Devuelve el estado exacto del socio: -1 (No existe), 1 (Activo), 0 (Inactivo)
        public int VerificarEstadoDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            object result = HelperBD.EjecutarEscalar<object>(
                "SELECT estado FROM socios WHERE dni_socio = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm));

            if (result == null || result == DBNull.Value) return -1;
            return Convert.ToBoolean(result) ? 1 : 0;
        }

        public bool VerificarSiYaTieneHuella(int id_socio) =>
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(id_socio) AS INT) FROM huellas_digitales WHERE id_socio = @id_socio",
                cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio)) > 0;

        public bool ResetearHuella(int id_socio)
        {
            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM huellas_digitales WHERE id_socio = @id_socio", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_socio", id_socio);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // 🌟 1. Validaciones para CREAR
        public bool DniExiste(string dni) =>
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE dni_socio = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni))) > 0;

        public bool EmailExiste(string email) =>
            !string.IsNullOrWhiteSpace(email) && email != "@" &&
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE email = @email",
                cmd => cmd.Parameters.AddWithValue("@email", email)) > 0;

        public bool TelefonoExiste(string telefono) =>
            !string.IsNullOrWhiteSpace(telefono) &&
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE telefono = @telefono",
                cmd => cmd.Parameters.AddWithValue("@telefono", telefono)) > 0;

        // 🌟 2. Validaciones para EDITAR
        public bool DniExisteEnOtroSocio(string dni, int idSocio) =>
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE dni_socio = @dni AND id_socio <> @idSocio",
                cmd => { cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)); cmd.Parameters.AddWithValue("@idSocio", idSocio); }) > 0;

        public bool EmailExisteEnOtroSocio(string email, int idSocio) =>
            !string.IsNullOrWhiteSpace(email) && email != "@" &&
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE email = @email AND id_socio <> @idSocio",
                cmd => { cmd.Parameters.AddWithValue("@email", email); cmd.Parameters.AddWithValue("@idSocio", idSocio); }) > 0;

        public bool TelefonoExisteEnOtroSocio(string telefono, int idSocio) =>
            !string.IsNullOrWhiteSpace(telefono) &&
            HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM socios WHERE telefono = @telefono AND id_socio <> @idSocio",
                cmd => { cmd.Parameters.AddWithValue("@telefono", telefono); cmd.Parameters.AddWithValue("@idSocio", idSocio); }) > 0;

        public bool SocioEstaActivo(int id_socio)
        {
            return HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM socios WHERE id_socio = @id_socio AND estado = 1",
                cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio)) > 0;
        }
    }
}