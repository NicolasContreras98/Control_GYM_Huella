using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;

namespace Control_Gym.Capa_de_datos
{
    public class ConexionBD
    {
        private static ConexionBD instancia;
        private static readonly object _lockInstancia = new object();
        private SqlConnection conexion;

        private ConexionBD()
        {
        }

        public static ConexionBD Instancia
        {
            get
            {
                if (instancia == null)
                {
                    lock (_lockInstancia)
                    {
                        if (instancia == null)
                        {
                            instancia = new ConexionBD();
                        }
                    }
                }
                return instancia;
            }
        }

        public string ObtenerCadenaConexion()
        {
            return InicializadorBaseDatos.ObtenerCadenaConexionApp();
        }

        /// <summary>
        /// Devuelve una nueva conexión lista para usar dentro de un bloque using (aprovecha el Connection Pool de ADO.NET).
        /// </summary>
        public SqlConnection CrearConexionAbierta()
        {
            string cs = ObtenerCadenaConexion();

            for (int intento = 0; intento < 2; intento++)
            {
                SqlConnection conn = new SqlConnection(cs);
                try
                {
                    conn.Open();
                    return conn;
                }
                catch (SqlException) when (intento == 0)
                {
                    conn.Dispose();
                    SqlConnection.ClearAllPools();
                    Thread.Sleep(1000);
                }
                catch
                {
                    conn.Dispose();
                    throw;
                }
            }

            throw new InvalidOperationException("No se pudo abrir la conexión con SQL Server.");
        }

        public SqlConnection AbrirConexion()
        {
            string cs = ObtenerCadenaConexion();

            if (conexion == null || conexion.State == ConnectionState.Broken)
            {
                conexion?.Dispose();
                conexion = new SqlConnection(cs);
            }

            if (conexion.State == ConnectionState.Closed)
            {
                if (!string.Equals(conexion.ConnectionString, cs, StringComparison.OrdinalIgnoreCase))
                    conexion.ConnectionString = cs;

                conexion.Open();
            }

            return conexion;
        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State != ConnectionState.Closed)
            {
                conexion.Close();
            }
        }
    }
}