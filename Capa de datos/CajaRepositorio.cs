using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    public class CajaRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        // Verifica si hay una caja actualmente ABIERTA en la BD
        public DataTable VerificarCajaAbierta()
        {
            return HelperBD.EjecutarLectura("sp_VerificarCajaAbierta", cmd =>
            {
                cmd.CommandType = CommandType.StoredProcedure;
            });
        }

        // Registra la apertura de caja y devuelve el ID generado
        public int AbrirCaja(string dni, long montoInicial, string observaciones = null)
        {
            string dniNorm = NormalizarDni(dni);

            return HelperBD.EjecutarEscalar<int>("sp_AbrirCaja", cmd =>
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dni", dniNorm);
                cmd.Parameters.AddWithValue("@monto_inicial", montoInicial);
                cmd.Parameters.AddWithValue("@observaciones", string.IsNullOrWhiteSpace(observaciones) ? (object)DBNull.Value : observaciones.Trim());
            });
        }

        // Cierra la sesión de caja
        public bool CerrarCaja(int idSesion, long montoTeorico, long montoReal, string observaciones)
        {
            return HelperBD.EjecutarAccion("sp_CerrarCaja", cmd =>
            {
                cmd.Parameters.AddWithValue("@id_sesion", idSesion);
                cmd.Parameters.AddWithValue("@monto_final_teorico", montoTeorico);
                cmd.Parameters.AddWithValue("@monto_final_real", montoReal);
                cmd.Parameters.AddWithValue("@observaciones", string.IsNullOrWhiteSpace(observaciones) ? (object)DBNull.Value : observaciones.Trim());
            }, CommandType.StoredProcedure);
        }

        // Obtiene el último monto real con el que se cerró la caja previa
        public long ObtenerUltimoMontoFinal()
        {
            return HelperBD.EjecutarEscalar<long>("sp_ObtenerUltimoMontoFinal", cmd =>
            {
                cmd.CommandType = CommandType.StoredProcedure;
            });
        }
    }
}