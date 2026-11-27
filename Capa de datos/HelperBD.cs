using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_datos
{
    internal static class HelperBD
    {
        private static readonly ConexionBD conexionBD = ConexionBD.Instancia;

        public static DataTable EjecutarLectura(string query, Action<SqlCommand> configurarParametros = null)
        {
            try
            {
                return EjecutarConReintento(() =>
                {
                    DataTable tabla = new DataTable();
                    using (SqlConnection conn = conexionBD.CrearConexionAbierta())
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 60;
                        configurarParametros?.Invoke(cmd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            tabla.Load(reader);
                        }
                    }
                    return tabla;
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error de BD:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        public static T EjecutarEscalar<T>(string query, Action<SqlCommand> configurarParametros = null)
        {
            try
            {
                return EjecutarConReintento(() =>
                {
                    using (SqlConnection conn = conexionBD.CrearConexionAbierta())
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandTimeout = 60;
                        configurarParametros?.Invoke(cmd);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null && resultado != DBNull.Value
                            ? (T)Convert.ChangeType(resultado, typeof(T))
                            : default;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error de BD:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return default;
            }
        }

        public static bool EjecutarAccionTransaccional(Action<SqlConnection, SqlTransaction> operaciones)
        {
            using (SqlConnection conn = conexionBD.CrearConexionAbierta())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    operaciones(conn, tx);
                    tx.Commit();
                    return true;
                }
                catch
                {
                    try { tx.Rollback(); } catch { }
                    throw;
                }
            }
        }

        public static T EjecutarTransaccionConRetorno<T>(Func<SqlConnection, SqlTransaction, T> operaciones)
        {
            using (SqlConnection conn = conexionBD.CrearConexionAbierta())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    T resultado = operaciones(conn, tx);
                    tx.Commit();
                    return resultado;
                }
                catch (Exception ex)
                {
                    try { tx.Rollback(); } catch { }
                    MessageBox.Show($"🚨 Error de Transacción:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return default;
                }
            }
        }

        public static bool EjecutarAccion(string query, Action<SqlCommand> configurarParametros = null, CommandType tipoComando = CommandType.Text)
        {
            try
            {
                using (SqlConnection conn = conexionBD.CrearConexionAbierta())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = tipoComando;
                    cmd.CommandTimeout = 60;
                    configurarParametros?.Invoke(cmd);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException) { throw; }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error en operación de BD:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static T EjecutarConReintento<T>(Func<T> operacion)
        {
            for (int intento = 0; ; intento++)
            {
                try
                {
                    return operacion();
                }
                catch (SqlException ex) when (intento == 0 && EsErrorTransitorio(ex))
                {
                    SqlConnection.ClearAllPools();
                    Thread.Sleep(1000);
                }
            }
        }

        private static bool EsErrorTransitorio(SqlException ex)
        {
            // -2/-1: Timeout/conexión rota, 64/233: Error de transporte, 258: Espera agotada,
            // 1205: Deadlock, 4060: Base de datos iniciando/despertando, 10053/10054: Reset de socket
            return ex.Number == -2 || ex.Number == -1 || ex.Number == 64 || ex.Number == 233 ||
                   ex.Number == 258 || ex.Number == 1205 || ex.Number == 4060 ||
                   ex.Number == 10053 || ex.Number == 10054;
        }
    }
}