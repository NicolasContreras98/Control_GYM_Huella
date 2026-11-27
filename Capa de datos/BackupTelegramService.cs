using System;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Control_Gym.Capa_de_datos
{
    public static class BackupTelegramService
    {
        public static async Task<(bool Exito, string Mensaje)> ProbarConexionAsync(string token, string chatId)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
                return (false, "Completa el Token del Bot y el Chat ID.");

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) })
                {
                    string url = $"https://api.telegram.org/bot{token.Trim()}/sendMessage";
                    var content = new FormUrlEncodedContent(new[]
                    {
                        new System.Collections.Generic.KeyValuePair<string, string>("chat_id", chatId.Trim()),
                        new System.Collections.Generic.KeyValuePair<string, string>("text", "✅ Conexión exitosa con Control Gym. Aquí recibirás tus respaldos diarios.")
                    });

                    HttpResponseMessage resp = await client.PostAsync(url, content);
                    if (resp.IsSuccessStatusCode)
                        return (true, "Mensaje de prueba enviado correctamente. Revisa tu Telegram.");

                    string detalle = await resp.Content.ReadAsStringAsync();
                    return (false, $"Telegram rechazó la solicitud ({(int)resp.StatusCode}): {detalle}");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error de red: {ex.Message}");
            }
        }

        public static async Task<(bool Exito, string Mensaje)> EjecutarBackupYEnviarAsync(string nombreGimnasio)
        {
            string token = Properties.Settings.Default.TelegramBotToken?.Trim();
            string chatId = Properties.Settings.Default.TelegramChatId?.Trim();

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
                return (false, "Configura primero el Token y el Chat ID del bot de Telegram.");

            string rutaBak = null;
            string rutaGz = null;

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // 1. Generar .bak en carpeta compartida accesible tanto para SQL Server como para la app
                rutaBak = await Task.Run(() => GenerarBackupSql());

                // 2. Comprimir en .gz en carpeta temporal
                string nombreLimpio = string.Join("_", nombreGimnasio.Split(Path.GetInvalidFileNameChars()));
                string nombreArchivo = $"Backup_{nombreLimpio}_{DateTime.Now:yyyyMMdd_HHmm}.bak.gz";
                rutaGz = Path.Combine(Path.GetTempPath(), nombreArchivo);

                await Task.Run(() => ComprimirArchivoGzip(rutaBak, rutaGz));

                // 3. Enviar documento al Bot de Telegram
                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromMinutes(3) })
                using (MultipartFormDataContent form = new MultipartFormDataContent())
                {
                    form.Add(new StringContent(chatId), "chat_id");
                    form.Add(new StringContent($"🏋️ Respaldo de Base de Datos — {nombreGimnasio}\n📅 {DateTime.Now:dd/MM/yyyy HH:mm}"), "caption");

                    byte[] bytesArchivo = File.ReadAllBytes(rutaGz);
                    ByteArrayContent fileContent = new ByteArrayContent(bytesArchivo);
                    form.Add(fileContent, "document", nombreArchivo);

                    string url = $"https://api.telegram.org/bot{token}/sendDocument";
                    HttpResponseMessage response = await client.PostAsync(url, form);

                    if (!response.IsSuccessStatusCode)
                    {
                        string errorTg = await response.Content.ReadAsStringAsync();
                        return (false, $"Error al subir a Telegram: {errorTg}");
                    }
                }

                Properties.Settings.Default.UltimoBackupTelegram = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                Properties.Settings.Default.Save();

                return (true, "Respaldo enviado correctamente a Telegram.");
            }
            catch (Exception ex)
            {
                return (false, $"Error al realizar el respaldo: {ex.Message}");
            }
            finally
            {
                try { if (!string.IsNullOrEmpty(rutaBak) && File.Exists(rutaBak)) File.Delete(rutaBak); } catch { }
                try { if (!string.IsNullOrEmpty(rutaGz) && File.Exists(rutaGz)) File.Delete(rutaGz); } catch { }
            }
        }

        private static string ObtenerCarpetaBackupCompartida()
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "Control_Gym",
                "Backups"
            );

            Directory.CreateDirectory(carpeta);

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(carpeta);
                DirectorySecurity security = dirInfo.GetAccessControl();
                SecurityIdentifier everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
                security.AddAccessRule(new FileSystemAccessRule(
                    everyone,
                    FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None,
                    AccessControlType.Allow
                ));
                dirInfo.SetAccessControl(security);
            }
            catch
            {
                // Si el sistema ya otorga permisos por defecto en ProgramData, continúa sin interrumpir
            }

            return carpeta;
        }

        private static string GenerarBackupSql()
        {
            using (SqlConnection con = ConexionBD.Instancia.CrearConexionAbierta())
            {
                string baseDatos = con.Database;
                string carpetaBackup = ObtenerCarpetaBackupCompartida();

                string rutaBak = Path.Combine(carpetaBackup, $"{baseDatos}_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
                string sql = $"BACKUP DATABASE [{baseDatos}] TO DISK = @ruta WITH INIT, FORMAT";

                using (SqlCommand cmdBak = new SqlCommand(sql, con))
                {
                    cmdBak.CommandTimeout = 180;
                    cmdBak.Parameters.AddWithValue("@ruta", rutaBak);
                    cmdBak.ExecuteNonQuery();
                }

                return rutaBak;
            }
        }

        private static void ComprimirArchivoGzip(string origen, string destinoGz)
        {
            using (FileStream fsOrigen = new FileStream(origen, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (FileStream fsDestino = File.Create(destinoGz))
            using (GZipStream gzip = new GZipStream(fsDestino, CompressionLevel.Optimal))
            {
                fsOrigen.CopyTo(gzip);
            }
        }
    }
}