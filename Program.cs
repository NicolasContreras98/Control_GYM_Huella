using Control_Gym.Capa_de_datos;
using Control_Gym.Capa_de_presentacion;
using Control_Gym.CkasesAuxiliares;
using libzkfpcsharp;
using System;
using System.Data;
using System.Windows.Forms;

namespace Control_Gym
{
    internal static class Program
    {
        // Estado espejo mantenido por compatibilidad; el hardware y el modo real viven en GestorBiometrico.
        public static bool isRegistering { get; set; } = false;
        public static bool isModifiying { get; set; } = false;
        public static bool isIdentifying { get; set; } = true;
        public static int idSocioSeleccionado { get; set; } = -1;
        public static zkfp fpInstance { get; set; } = null;
        public static int RegisterCount { get; set; } = 0;
        public static int REGISTER_FINGER_COUNT { get; set; } = 3;
        public static byte[][] RegTmps { get; set; } = CrearMatrizHuellas(3, 2048);
        public static byte[] CapTmp { get; set; } = new byte[2048];
        public static byte[] HuellaTemplate { get; set; } = null;

        public static byte[][] CrearMatrizHuellas(int cantidad, int tamanioTemplate = 2048)
        {
            int count = Math.Max(1, cantidad);
            var matriz = new byte[count][];
            for (int i = 0; i < count; i++)
                matriz[i] = new byte[tamanioTemplate];
            return matriz;
        }

        public static void ResetearEstadoHuellas()
        {
            RegisterCount = 0;
            REGISTER_FINGER_COUNT = 3;
            RegTmps = CrearMatrizHuellas(REGISTER_FINGER_COUNT, 2048);
            CapTmp = new byte[2048];
            HuellaTemplate = null;
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            TemaManager.CargarTema();

            try
            {
                bool requiereConfiguracion;

                // 1. Pantalla de carga asíncrona: despierta SQL Server, crea la BD si falta y verifica primer inicio
                using (var splash = new FrmSplash())
                {
                    if (splash.ShowDialog() != DialogResult.OK)
                    {
                        if (splash.ErrorInicializacion != null)
                            throw splash.ErrorInicializacion;

                        return;
                    }

                    requiereConfiguracion = splash.RequiereConfiguracionInicial;
                }

                // 2. Si falta registrar el administrador inicial, abre el asistente de 4 pasos
                if (requiereConfiguracion)
                {
                    using (var frmSetup = new FrmConfiguracionInicial())
                    {
                        if (frmSetup.ShowDialog() != DialogResult.OK)
                            return;

                        TutorialGuiadoManager.TutorialActivoEnCurso = frmSetup.IniciarTutorialAlFinalizar;
                    }

                    // 3. Inicia sesión automática con el administrador recién creado y abre caja
                    var loginRepo = new LoginRepositorio();
                    DataRow admin = loginRepo.ObtenerAdministradorInicial();

                    if (admin != null)
                    {
                        string dniAdmin = admin["dni"]?.ToString().Trim().ToUpperInvariant() ?? string.Empty;
                        string nombreCompleto = $"{admin["nombre"]} {admin["apellido"]}".Trim();
                        int idRol = Convert.ToInt32(admin["id_rol"]);
                        string perfil = admin["perfil"].ToString();

                        SesionUsuario.Dni = dniAdmin;
                        SesionUsuario.Nombre = nombreCompleto;
                        SesionUsuario.Rol = perfil;
                        SesionUsuario.IdRol = idRol;
                        SesionUsuario.CargarPermisos(loginRepo.ObtenerPermisosDeRol(idRol));

                        using (var frmAbrir = new FrmAbrirCaja())
                        {
                            if (frmAbrir.ShowDialog() == DialogResult.OK)
                            {
                                Application.Run(new FrmContenedor());
                                return;
                            }
                        }
                    }
                }

                Application.Run(new FrmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"🚨 No se pudo inicializar el sistema:\n\n{ex.Message}",
                    "Error de Inicialización",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                try
                {
                    GestorBiometrico.Instancia.ApagarDispositivo();
                }
                catch { }
            }
        }
    }
}