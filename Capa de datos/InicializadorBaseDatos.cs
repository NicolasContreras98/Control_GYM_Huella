using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

namespace Control_Gym.Capa_de_datos
{
    public static class InicializadorBaseDatos
    {
        private static readonly string RutaCacheInstancia = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Control_Gym",
            "instancia_sql.cfg");

        private static string _cadenaAppResuelta;

        public static void AsegurarBaseDeDatosCreada(Action<string> reportarEstado = null)
        {
            const bool permitirRecreacionAutomatica = false;

            reportarEstado?.Invoke("🔍 Conectando con el servidor de base de datos...");
            string cadenaMaster = ResolverCadenaMaster(out string nombreBaseDatos, reportarEstado);
            GuardarCadenaAppResuelta(cadenaMaster, nombreBaseDatos);

            reportarEstado?.Invoke("🛠️ Verificando estructura de la base de datos...");
            using (var conn = new SqlConnection(cadenaMaster))
            {
                conn.Open();
                if (BaseDeDatosExisteYCompleta(conn, nombreBaseDatos, out bool existePeroIncompleta))
                {
                    OptimizarOpcionesBaseDatos(conn, nombreBaseDatos);
                    return;
                }

                if (existePeroIncompleta)
                {
                    if (!permitirRecreacionAutomatica)
                    {
                        throw new Exception(
                            $"La base de datos '{nombreBaseDatos}' existe pero no pasó la verificación inicial " +
                            "(revisá tablas, perfiles o procedimientos almacenados en SSMS 2014 antes de iniciar la app).");
                    }

                    reportarEstado?.Invoke("🧹 Limpiando base de datos incompleta...");
                    EliminarBaseDatosIncompleta(conn, nombreBaseDatos);
                }
            }

            reportarEstado?.Invoke("📦 Leyendo script de base de datos inicial...");
            string scriptCompleto = LeerScriptIncrustado("BaseDeDatosControlGymHuella.sql");
            string[] bloquesCrudos = Regex.Split(scriptCompleto, @"^\s*GO(?:\s*--.*)?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            var bloques = new List<string>();
            foreach (string b in bloquesCrudos)
            {
                string limpio = b.Trim();
                if (string.IsNullOrWhiteSpace(limpio)) continue;

                if (Regex.IsMatch(limpio, @"ALTER\s+DATABASE\s+.*SET\s+AUTO_CLOSE\s+ON", RegexOptions.IgnoreCase))
                    continue;

                bloques.Add(limpio);
            }

            using (var conn = new SqlConnection(cadenaMaster))
            {
                conn.Open();
                bool opcionesAplicadas = false;

                try
                {
                    for (int i = 0; i < bloques.Count; i++)
                    {
                        string sql = bloques[i];
                        string etiquetaPaso = $"paso {i + 1} de {bloques.Count}";
                        bool esCreateDatabase = sql.IndexOf("CREATE DATABASE", StringComparison.OrdinalIgnoreCase) >= 0;

                        int maxIntentos = esCreateDatabase ? 3 : 1;
                        for (int intento = 1; intento <= maxIntentos; intento++)
                        {
                            reportarEstado?.Invoke(intento == 1
                                ? $"📦 Creando base de datos inicial ({etiquetaPaso})..."
                                : $"⏳ Preparando memoria de SQL Server (reintento {intento}/{maxIntentos})...");

                            try
                            {
                                using (var cmd = new SqlCommand(sql, conn))
                                {
                                    cmd.CommandTimeout = 180;
                                    cmd.ExecuteNonQuery();
                                }
                                break;
                            }
                            catch (SqlException ex) when (intento < maxIntentos && EsErrorArranqueOMemoriaSQL(ex))
                            {
                                try { EliminarBaseDatosIncompleta(conn, nombreBaseDatos); } catch { }
                                Thread.Sleep(2500);
                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"Error al ejecutar el {etiquetaPaso} del script inicial: {ex.Message}", ex);
                            }
                        }

                        if (!opcionesAplicadas && esCreateDatabase)
                        {
                            OptimizarOpcionesBaseDatos(conn, nombreBaseDatos);
                            opcionesAplicadas = true;
                        }
                    }

                    OptimizarOpcionesBaseDatos(conn, nombreBaseDatos);
                }
                catch
                {
                    try
                    {
                        conn.ChangeDatabase("master");
                        EliminarBaseDatosIncompleta(conn, nombreBaseDatos);
                    }
                    catch { }
                    throw;
                }
            }

            SqlConnection.ClearAllPools();
            reportarEstado?.Invoke("✅ Verificando disponibilidad de la base de datos...");
            EsperarBaseDeDatosLista(ObtenerCadenaConexionApp());
        }

        public static string ObtenerCadenaConexionApp()
        {
            if (!string.IsNullOrWhiteSpace(_cadenaAppResuelta))
                return _cadenaAppResuelta;

            string nombreBD = ObtenerNombreBaseDatosConfig();
            string cadenaCache = LeerCadenaCache();
            string baseCs = !string.IsNullOrWhiteSpace(cadenaCache)
                 ? cadenaCache
                 : @"Server=(localdb)\MSSQLLocalDB;Database=control_gym_huella;Integrated Security=True;";

            var builder = new SqlConnectionStringBuilder(baseCs)
            {
                InitialCatalog = nombreBD,
                ConnectTimeout = 30,
                Pooling = true
            };

            _cadenaAppResuelta = builder.ConnectionString;
            return _cadenaAppResuelta;
        }

        private static void GuardarCadenaAppResuelta(string cadenaMaster, string nombreBaseDatos)
        {
            var builder = new SqlConnectionStringBuilder(cadenaMaster)
            {
                InitialCatalog = nombreBaseDatos,
                ConnectTimeout = 30,
                Pooling = true
            };
            _cadenaAppResuelta = builder.ConnectionString;
        }

        private static bool BaseDeDatosExisteYCompleta(SqlConnection connMaster, string nombreBaseDatos, out bool existePeroIncompleta)
        {
            existePeroIncompleta = false;

            using (var cmd = new SqlCommand("SELECT DB_ID(@nombreBD)", connMaster))
            {
                cmd.Parameters.AddWithValue("@nombreBD", nombreBaseDatos);
                object resultado = cmd.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value)
                    return false;
            }

            try
            {
                string dbEscapada = nombreBaseDatos.Replace("]", "]]");
                string sqlVerificacion = $@"
                    SELECT 
                        (SELECT COUNT(*) FROM [{dbEscapada}].sys.tables) AS CantTablas,
                        CASE WHEN OBJECT_ID(N'[{dbEscapada}].dbo.sp_ObtenerMontoTeorico', N'P') IS NOT NULL THEN 1 ELSE 0 END AS TieneSP,
                        (SELECT COUNT(*) FROM [{dbEscapada}].dbo.perfiles) AS CantPerfiles;";

                using (var cmdCheck = new SqlCommand(sqlVerificacion, connMaster))
                {
                    cmdCheck.CommandTimeout = 30;
                    using (var reader = cmdCheck.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int cantTablas = Convert.ToInt32(reader["CantTablas"]);
                            int tieneSp = Convert.ToInt32(reader["TieneSP"]);
                            int cantPerfiles = Convert.ToInt32(reader["CantPerfiles"]);

                            if (cantTablas >= 8 && tieneSp == 1 && cantPerfiles >= 1)
                                return true;
                        }
                    }
                }
            }
            catch { }

            existePeroIncompleta = true;
            return false;
        }

        private static void EliminarBaseDatosIncompleta(SqlConnection connMaster, string nombreBaseDatos)
        {
            try
            {
                string dbEscapada = nombreBaseDatos.Replace("]", "]]");
                string sql = $@"
                    IF DB_ID(N'{nombreBaseDatos.Replace("'", "''")}') IS NOT NULL
                    BEGIN
                        ALTER DATABASE [{dbEscapada}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                        DROP DATABASE [{dbEscapada}];
                    END";

                using (var cmd = new SqlCommand(sql, connMaster))
                {
                    cmd.CommandTimeout = 60;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo limpiar la base de datos incompleta '{nombreBaseDatos}'. Si tenés SQL Server Management Studio abierto, cerrá sus pestañas e intentá nuevamente.\nDetalle: {ex.Message}", ex);
            }
        }

        private static void OptimizarOpcionesBaseDatos(SqlConnection connMaster, string nombreBaseDatos)
        {
            try
            {
                string dbEscapada = nombreBaseDatos.Replace("]", "]]");
                string sql = $@"
                    IF DATABASEPROPERTYEX(@nombreBD, 'IsAutoClose') = 1
                        EXEC('ALTER DATABASE [{dbEscapada}] SET AUTO_CLOSE OFF WITH NO_WAIT');
                    IF DATABASEPROPERTYEX(@nombreBD, 'Recovery') <> 'SIMPLE'
                        EXEC('ALTER DATABASE [{dbEscapada}] SET RECOVERY SIMPLE WITH NO_WAIT');";

                using (var cmd = new SqlCommand(sql, connMaster))
                {
                    cmd.Parameters.AddWithValue("@nombreBD", nombreBaseDatos);
                    cmd.CommandTimeout = 30;
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Continúa si el usuario SQL no tiene permisos ALTER DATABASE
            }
        }

        private static void EsperarBaseDeDatosLista(string cadenaApp)
        {
            Exception ultimoError = null;
            for (int intento = 0; intento < 12; intento++)
            {
                try
                {
                    using (var conn = new SqlConnection(cadenaApp))
                    {
                        conn.Open();
                        using (var cmd = new SqlCommand("SELECT 1", conn))
                        {
                            cmd.CommandTimeout = 15;
                            cmd.ExecuteScalar();
                        }
                        return;
                    }
                }
                catch (Exception ex)
                {
                    ultimoError = ex;
                    Thread.Sleep(500);
                }
            }

            if (ultimoError != null)
                throw new Exception($"La base de datos se creó pero no respondió a tiempo: {ultimoError.Message}", ultimoError);
        }

        private static string ResolverCadenaMaster(out string nombreBaseDatos, Action<string> reportarEstado)
        {
            nombreBaseDatos = ObtenerNombreBaseDatosConfig();

            string cadenaCache = LeerCadenaCache();
            if (!string.IsNullOrWhiteSpace(cadenaCache))
            {
                if (IntentarConectarConReintentos(cadenaCache, intentos: 3, reportarEstado, out string cadenaLista))
                    return cadenaLista;

                LimpiarCadenaCache();
            }

            var candidatas = ObtenerCadenasCandidatas();
            Exception ultimoError = null;

            foreach (string cadena in candidatas)
            {
                if (ProbarConexionUnica(cadena, timeoutSegundos: 5, out string cadenaOk, out Exception ex))
                {
                    GuardarCadenaCache(cadenaOk);
                    return cadenaOk;
                }
                if (ultimoError == null)
                    ultimoError = ex;
            }

            reportarEstado?.Invoke("⏳ Despertando motor SQL Server (puede demorar unos segundos)...");
            ultimoError = null;

            for (int i = 0; i < candidatas.Count; i++)
            {
                Thread.Sleep(1500);
                if (ProbarConexionUnica(candidatas[i], timeoutSegundos: 15, out string cadenaOk, out Exception ex))
                {
                    GuardarCadenaCache(cadenaOk);
                    return cadenaOk;
                }
                if (ultimoError == null)
                    ultimoError = ex;
            }

            throw new Exception("No se pudo conectar a ninguna instancia local de SQL Server tras varios intentos.", ultimoError);
        }

        private static bool IntentarConectarConReintentos(string cadenaBase, int intentos, Action<string> reportarEstado, out string cadenaExitosa)
        {
            cadenaExitosa = null;
            int[] timeouts = { 8, 15, 25 };

            for (int intento = 0; intento < intentos; intento++)
            {
                if (intento > 0)
                {
                    reportarEstado?.Invoke($"⏳ Despertando motor SQL Server (intento {intento + 1}/{intentos})...");
                    Thread.Sleep(1500);
                }

                int timeout = timeouts[Math.Min(intento, timeouts.Length - 1)];
                if (ProbarConexionUnica(cadenaBase, timeout, out cadenaExitosa, out _))
                    return true;
            }

            return false;
        }

        private static bool ProbarConexionUnica(string cadenaBase, int timeoutSegundos, out string cadenaAjustada, out Exception error)
        {
            error = null;
            var builder = new SqlConnectionStringBuilder(cadenaBase)
            {
                InitialCatalog = "master",
                ConnectTimeout = timeoutSegundos
            };
            cadenaAjustada = builder.ConnectionString;

            try
            {
                using (var conn = new SqlConnection(cadenaAjustada))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex;
                return false;
            }
        }

        private static string ObtenerNombreBaseDatosConfig()
        {
            try
            {
                string rutaConfig = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
                if (File.Exists(rutaConfig))
                {
                    var doc = new XmlDocument();
                    doc.Load(rutaConfig);

                    XmlNodeList nodos = doc.SelectNodes("//connectionStrings/add");
                    if (nodos != null)
                    {
                        foreach (XmlNode nodo in nodos)
                        {
                            string cs = nodo.Attributes?["connectionString"]?.Value;
                            if (string.IsNullOrWhiteSpace(cs)) continue;

                            var builder = new SqlConnectionStringBuilder(cs);
                            if (!string.IsNullOrWhiteSpace(builder.InitialCatalog))
                                return builder.InitialCatalog;
                        }
                    }
                }
            }
            catch { }

            return "control_gym_huella";
        }

        private static List<string> ObtenerCadenasCandidatas()
        {
            var candidatas = new List<string>();

            try
            {
                string rutaConfig = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
                if (File.Exists(rutaConfig))
                {
                    var doc = new XmlDocument();
                    doc.Load(rutaConfig);

                    XmlNodeList nodos = doc.SelectNodes("//connectionStrings/add");
                    if (nodos != null)
                    {
                        foreach (XmlNode nodo in nodos)
                        {
                            string cs = nodo.Attributes?["connectionString"]?.Value;
                            if (string.IsNullOrWhiteSpace(cs)) continue;

                            var builder = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
                            candidatas.Add(builder.ConnectionString);
                        }
                    }
                }
            }
            catch { }

            candidatas.Add(@"Server=ARREGLO-PC\SQLEXPRESS;Database=master;Integrated Security=True;");
            candidatas.Add(@"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;");
            candidatas.Add(@"Server=localhost\SQLEXPRESS;Database=master;Integrated Security=True;");
            candidatas.Add(@"Server=.\SQLEXPRESS;Database=master;Integrated Security=True;");
            candidatas.Add(@"Server=.;Database=master;Integrated Security=True;");

            return candidatas;
        }

        private static string LeerCadenaCache()
        {
            try
            {
                if (File.Exists(RutaCacheInstancia))
                    return File.ReadAllText(RutaCacheInstancia).Trim();
            }
            catch { }
            return null;
        }

        private static void GuardarCadenaCache(string cadena)
        {
            try
            {
                string carpeta = Path.GetDirectoryName(RutaCacheInstancia);
                if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                File.WriteAllText(RutaCacheInstancia, cadena);
            }
            catch { }
        }

        private static void LimpiarCadenaCache()
        {
            try
            {
                if (File.Exists(RutaCacheInstancia))
                    File.Delete(RutaCacheInstancia);
            }
            catch { }
        }

        private static string LeerScriptIncrustado(string nombreArchivo)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string recurso = Array.Find(assembly.GetManifestResourceNames(), r => r.EndsWith(nombreArchivo, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(recurso))
                throw new FileNotFoundException($"No se encontró el recurso incrustado '{nombreArchivo}'. Verifica que su Acción de compilación sea 'Recurso incrustado'.");

            using (Stream stream = assembly.GetManifestResourceStream(recurso))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }

        private static bool EsErrorArranqueOMemoriaSQL(SqlException ex)
        {
            // 701/802/8645: Memoria insuficiente al iniciar motor, 5120/18054: Acceso temporal a archivos MDF/LDF
            return ex.Number == 701 || ex.Number == 802 || ex.Number == 8645 ||
                   ex.Number == 5120 || ex.Number == 18054;
        }
    }
}