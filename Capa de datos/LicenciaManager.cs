using Microsoft.Win32;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Control_Gym.Capa_de_datos
{
    public class DatosLicencia
    {
        public bool EsValida { get; set; }
        public string MensajeError { get; set; }
        public string Plan { get; set; }          // "Mensual", "1 Año", "3 Años", "5 Años", "10 Años"
        public DateTime FechaEmision { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public string HardwareId { get; set; }
    }

    public static class LicenciaManager
    {
        // ⚠️ Cuando hagamos el Generador de Licencias, pegarás aquí tu Clave Pública XML:
        private const string CLAVE_PUBLICA_XML = "<RSAKeyValue><Modulus>ty3/Xyp6aDJ34XLkspIt2RdK8lY5R+H1lKx8Ez6A5SFuRfdbpCONFFyTOUqc1dr3Va6YnQfERr0jE5picT0fwVBXQgtZLLBG/EQk23yX6PGNPxrucsagPh6wpRTHJyBEV0shvjjA19YVLdgiVpLRd075defZAYcDhjV52LbQAVk=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        public static (string PublicaXml, string PrivadaXml) GenerarParDeClavesRSA()
        {
            using (var rsa = new RSACryptoServiceProvider(1024))
            {
                return (rsa.ToXmlString(false), rsa.ToXmlString(true));
            }
        }

        public static string EmitirClaveLicencia(string clavePrivadaXml, string nombrePlan, int diasDuracion, string hardwareIdOpcional = "")
        {
            DateTime emision = DateTime.UtcNow.Date;
            DateTime expiracion = emision.AddDays(diasDuracion);

            string payload = $"{nombrePlan}|{emision:yyyyMMdd}|{expiracion:yyyyMMdd}|{hardwareIdOpcional.Trim()}";
            byte[] datosBytes = Encoding.UTF8.GetBytes(payload);

            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(clavePrivadaXml);
                byte[] firma = rsa.SignData(datosBytes, CryptoConfig.MapNameToOID("SHA256"));
                return "CGYM-" + Convert.ToBase64String(datosBytes) + "." + Convert.ToBase64String(firma);
            }
        }

        public static DatosLicencia ValidarClaveLicencia(
    string claveIngresada,
    DateTime? ultimaActividadRegistradaBD = null,
    DateTime? fechaExpiracionBD = null,
    string planBD = null)
        {
            var resultado = new DatosLicencia { EsValida = false };

            if (string.IsNullOrWhiteSpace(claveIngresada))
            {
                resultado.MensajeError = "No se encontró una clave de licencia registrada.";
                return resultado;
            }

            // Modo temporal de desarrollo/primer inicio: acepta cualquier administrador creado desde ConfiguracionInicial
            if (claveIngresada.Trim().Equals("PENDIENTE-ACTIVACION", StringComparison.OrdinalIgnoreCase))
            {
                if (fechaExpiracionBD.HasValue && DateTime.Now > fechaExpiracionBD.Value)
                {
                    resultado.MensajeError = $"El período inicial venció el {fechaExpiracionBD.Value:dd/MM/yyyy}.";
                    return resultado;
                }

                resultado.EsValida = true;
                resultado.Plan = string.IsNullOrWhiteSpace(planBD) ? "Inicial (30 días)" : planBD;
                resultado.FechaExpiracion = fechaExpiracionBD ?? DateTime.Now.AddDays(30);
                return resultado;
            }

            if (!claveIngresada.Trim().StartsWith("CGYM-"))
            {
                resultado.MensajeError = "Formato de clave de licencia inválido.";
                return resultado;
            }

            try
            {
                string sinPrefijo = claveIngresada.Trim().Substring(5);
                string[] partes = sinPrefijo.Split('.');
                if (partes.Length != 2)
                {
                    resultado.MensajeError = "La clave de licencia está incompleta o dañada.";
                    return resultado;
                }

                byte[] datosBytes = Convert.FromBase64String(partes[0]);
                byte[] firmaBytes = Convert.FromBase64String(partes[1]);

                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(CLAVE_PUBLICA_XML);
                    if (!rsa.VerifyData(datosBytes, CryptoConfig.MapNameToOID("SHA256"), firmaBytes))
                    {
                        resultado.MensajeError = "Firma de licencia adulterada o no autorizada.";
                        return resultado;
                    }
                }

                string[] campos = Encoding.UTF8.GetString(datosBytes).Split('|');
                if (campos.Length < 4)
                {
                    resultado.MensajeError = "Estructura interna de licencia inválida.";
                    return resultado;
                }

                resultado.Plan = campos[0];
                resultado.FechaEmision = DateTime.ParseExact(campos[1], "yyyyMMdd", null);
                resultado.FechaExpiracion = DateTime.ParseExact(campos[2], "yyyyMMdd", null).Date.AddHours(23).AddMinutes(59);
                resultado.HardwareId = campos[3];

                if (!string.IsNullOrEmpty(resultado.HardwareId))
                {
                    string hwidActual = ObtenerHardwareIdEquipo();
                    if (!string.Equals(resultado.HardwareId, hwidActual, StringComparison.OrdinalIgnoreCase))
                    {
                        resultado.MensajeError = "Esta licencia pertenece a otro equipo.";
                        return resultado;
                    }
                }

                if (ultimaActividadRegistradaBD.HasValue && DateTime.Now < ultimaActividadRegistradaBD.Value.AddHours(-2))
                {
                    resultado.MensajeError = "Se detectó un cambio incorrecto en la fecha/hora del sistema. Ajuste el reloj de Windows.";
                    return resultado;
                }

                if (DateTime.Now > resultado.FechaExpiracion)
                {
                    resultado.MensajeError = $"Tu licencia ({resultado.Plan}) venció el {resultado.FechaExpiracion:dd/MM/yyyy}.";
                    return resultado;
                }

                resultado.EsValida = true;
                return resultado;
            }
            catch
            {
                resultado.MensajeError = "No se pudo verificar la clave de licencia.";
                return resultado;
            }
        }

        public static string ObtenerHardwareIdEquipo()
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (RegistryKey subKey = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography"))
                {
                    object guid = subKey?.GetValue("MachineGuid");
                    if (guid != null && !string.IsNullOrWhiteSpace(guid.ToString()))
                        return guid.ToString().Trim().ToUpperInvariant();
                }
            }
            catch { }
            return Environment.MachineName.ToUpperInvariant();
        }
    }
}