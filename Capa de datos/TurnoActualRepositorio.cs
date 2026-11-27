using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    public class TurnoActualRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public DataTable ObtenerCajaActiva()
        {
            string query = @"
                SELECT TOP 1
                    c.id_sesion AS id_caja, 
                    c.dni, 
                    c.fecha_apertura, 
                    ISNULL(c.monto_inicial, 0) AS monto_inicial, 
                    c.estado,
                    ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(p.nombre, ' ', p.apellido))), ''), ISNULL(NULLIF(c.dni, ''), 'Sistema')) AS nombre_empleado
                FROM sesiones_caja c
                LEFT JOIN perfiles p ON c.dni = p.dni
                WHERE c.estado = 'ABIERTA'
                ORDER BY c.fecha_apertura DESC";

            return HelperBD.EjecutarLectura(query);
        }

        public DataTable ObtenerTotalesFinancieros(int idSesion)
        {
            return HelperBD.EjecutarLectura("sp_ObtenerMontoTeorico", cmd =>
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_sesion", idSesion);
            });
        }

        public DataTable ObtenerMovimientosTurno(int idSesion)
        {
            string query = @"
                SELECT 
                    CONVERT(varchar(5), m.fecha, 108) AS hora,
                    m.tipo,
                    m.concepto,
                    ISNULL(NULLIF(LTRIM(RTRIM(m.medio_pago)), ''), 'Efectivo') AS medio_pago,
                    ISNULL(m.monto, 0) AS monto,
                    ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(p.nombre, ' ', p.apellido))), ''), ISNULL(NULLIF(m.dni, ''), 'Sistema')) AS usuario
                FROM movimientos_caja m
                LEFT JOIN perfiles p ON m.dni = p.dni
                WHERE m.id_sesion = @idSesion
                  AND ISNULL(m.estado, 1) = 1
                ORDER BY m.fecha DESC";

            return HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@idSesion", idSesion);
            });
        }

        public bool RegistrarMovimientoExtra(int idSesion, string tipo, string concepto, string medioPago, long monto, string dni)
        {
            string dniNorm = NormalizarDni(dni);

            string query = @"
                INSERT INTO movimientos_caja (id_sesion, tipo, concepto, medio_pago, monto, dni) 
                VALUES (@idSesion, @tipo, @concepto, @medioPago, @monto, @dni)";

            return HelperBD.EjecutarAccion(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@idSesion", idSesion);
                cmd.Parameters.AddWithValue("@tipo", (tipo ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@concepto", (concepto ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@medioPago", string.IsNullOrWhiteSpace(medioPago) ? "Efectivo" : medioPago.Trim());
                cmd.Parameters.AddWithValue("@monto", monto);
                cmd.Parameters.AddWithValue("@dni", dniNorm);
            });
        }
    }
}