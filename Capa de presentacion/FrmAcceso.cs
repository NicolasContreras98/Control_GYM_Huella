using Control_Gym.Capa_de_datos;
using libzkfpcsharp;
using Sample;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Threading;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAcceso : Form
    {
        /* ===================================================== */
        /* 1) 🏗️ CAMPOS / CONSTRUCTOR Y EVENTOS HIJOS          */
        /* ===================================================== */

        private const int TEMPLATE_SIZE = 2048;
        private const int MESSAGE_CAPTURED_OK = 0x0400 + 6;
        public string dni_global = string.Empty;

        private readonly SpeechSynthesizer sintetizadorVoz = new SpeechSynthesizer();

        private readonly HuellaRepositorio _huellaRepositorio = new HuellaRepositorio();
        private readonly AccesoRepositorio _chequeoRepositorio = new AccesoRepositorio();

        public IntPtr formHandle = IntPtr.Zero;
        private bool isTimeToDie = true;
        public byte[] FPBuffer;
        private byte[] RegTmp = new byte[TEMPLATE_SIZE];
        public int cbCapTmp = TEMPLATE_SIZE;
        private int regTempLen = 0;
        private int fid = Program.idSocioSeleccionado;
        private int mfpWidth = 0;
        private int mfpHeight = 0;
        private Thread captureThread = null;
        private readonly Random random = new Random();
        private int idSocioEncontrado = -1;
        private string metodo = Properties.Settings.Default.MetodoVerificacion;
        private readonly System.Windows.Forms.Timer _timerBusquedaDni = new System.Windows.Forms.Timer { Interval = 1100 };

        [DllImport("user32.dll", EntryPoint = "SendMessageA")]
        public static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, IntPtr lParam);

        public FrmAcceso()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);

            txtDni.MaxLength = 20;
            txtDni.KeyPress += TxtDni_KeyPress;
            txtDni.KeyDown += TxtDni_KeyDown;
            txtDni.TextChanged += TxtDni_TextChanged;

            _timerBusquedaDni.Tick += (s, e) =>
            {
                _timerBusquedaDni.Stop();
                ProcesarBusquedaDni();
            };

            this.Load += (s, e) =>
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    FrmContenedor contenedor = Application.OpenForms.OfType<FrmContenedor>().FirstOrDefault();
                    InicializarFormulario(contenedor);
                }
            };
        }

        /* ===================================================== */
        /* 2) 📥 CARGA INICIAL DE DATOS Y TEMA                   */
        /* ===================================================== */

        public void InicializarFormulario(FrmContenedor contenedor)
        {
            try
            {
                formHandle = this.Handle;

                Program.isRegistering = false;
                Program.isModifiying = false;
                Program.isIdentifying = true;

                metodo = Properties.Settings.Default.MetodoVerificacion;
                if (string.IsNullOrEmpty(metodo)) metodo = "Lector de huellas";

                bool modoTeclado = metodo.Equals("Teclado", StringComparison.OrdinalIgnoreCase)
                                || metodo.Equals("Teclado numérico", StringComparison.OrdinalIgnoreCase);

                if (modoTeclado)
                {
                    DetenerLectorBiometrico();
                }
                else
                {
                    InitializeDevice();
                }

                txtDni.Visible = modoTeclado;
                pnlBordeHuella.Visible = !modoTeclado;

                lblInstruccion.Text = modoTeclado ? "⌨️ INGRESE SU DOCUMENTO :" : "👆 COLOQUE SU HUELLA :";

                LimpiarLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error técnico al inicializar: {ex.Message}", "❌ Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void FocalizarInputDni()
        {
            if (txtDni.Visible && txtDni.CanFocus)
            {
                this.BeginInvoke((Action)(() =>
                {
                    txtDni.Focus();
                    txtDni.SelectAll();
                }));
            }
        }

        private bool SuperaLimiteAccesoDiario(int idSocio, int diasRestantes)
        {
            if (diasRestantes <= 0) return false;
            if (!Properties.Settings.Default.LimitarAccesoDiario) return false;

            return _chequeoRepositorio.SocioYaIngresoHoy(idSocio);
        }

        /* ===================================================== */
        /* 3) 🛠️ GESTIÓN DE BÚSQUEDA Y AVATARES                  */
        /* ===================================================== */

        private void TxtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void TxtDni_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _timerBusquedaDni.Stop();
                ProcesarBusquedaDni();
            }
        }

        private void TxtDni_TextChanged(object sender, EventArgs e)
        {
            _timerBusquedaDni.Stop();
            string doc = (txtDni.Text ?? string.Empty).Trim();

            if (doc.Length >= 5)
            {
                _timerBusquedaDni.Start();
            }
        }

        private void ProcesarBusquedaDni()
        {
            string dni = (txtDni.Text ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(dni)) return;

            bool esValido = dni.Length >= 5 &&
                            dni.Length <= 20 &&
                            dni.Any(char.IsDigit) &&
                            dni.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-');

            if (esValido)
            {
                BuscarSocioPorDni(dni);
                txtDni.Clear();
            }
        }

        private void BuscarSocioPorDni(string dni)
        {
            try
            {
                dni_global = dni;
                InfoAccesoSocio info = _chequeoRepositorio.ObtenerEstadoAccesoPorDni(dni);

                if (info != null)
                {
                    EvaluarYMostrarAcceso(info);
                }
                else
                {
                    LimpiarLabels();
                    ActualizarEstadoAcceso(-1, "🔍 SOCIO\nNO ENCONTRADO");
                    PlayEmbeddedSound("error");
                    timer1.Stop();
                    timer1.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al buscar documento: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EvaluarYMostrarAcceso(InfoAccesoSocio info)
        {
            timer1.Stop();
            timer1.Start();

            lblNombreCompleto.Text = $"{info.Nombre}\n{info.Apellido}";
            CargarFotoSocio(info.Nombre, info.Apellido, info.Foto);
            lblValorTipoMembresia.Text = info.NombreMembresia;
            lblInicio.Text = info.FechaInicioTexto;
            lblFin.Text = info.FechaFinTexto;

            if (!info.TieneMembresiaActiva)
            {
                lblDiasRestantes.Text = "0";
                ActualizarEstadoAcceso(0, "ACCESO DENEGADO\n(SIN MEMBRESÍA ACTIVA)", info.Nombre);
                PlayEmbeddedSound("error");
                return;
            }

            if (info.AunNoInicia)
            {
                lblDiasRestantes.Text = Math.Max(0, info.DiasRestantes).ToString();
                ActualizarEstadoAcceso(0, $"⏳ MEMBRESÍA NO INICIADA\n(INICIA EL {info.FechaInicioTexto.ToUpperInvariant()})", info.Nombre);
                PlayEmbeddedSound("error");
                return;
            }

            int dias = Math.Max(0, info.DiasRestantes);
            lblDiasRestantes.Text = dias.ToString();

            bool yaIngresoHoy = SuperaLimiteAccesoDiario(info.IdSocio, dias);
            if (dias > 0 && !yaIngresoHoy)
                RegistrarAsistencia(info.IdSocio);

            ActualizarEstadoAcceso(dias, "", info.Nombre, yaIngresoHoy);
        }

        private void AsignarImagenPictureBox(PictureBox pb, Image nuevaImagen)
        {
            if (pb == null) return;
            Image anterior = pb.Image;
            pb.Image = nuevaImagen;
            anterior?.Dispose();
        }

        // 🖼️ Avatar Genérico "En Espera" - Ahora con Padding para no desbordar
        private Bitmap DibujarAvatarEnEspera()
        {
            Bitmap bmp = new Bitmap(150, 150);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(TemaManager.FondoSecundario);

                using (Brush brushFondo = new SolidBrush(Color.FromArgb(24, 119, 242)))
                {
                    g.FillEllipse(brushFondo, 8, 8, 134, 134);
                }

                using (Brush brushSilueta = new SolidBrush(Color.White))
                {
                    g.FillEllipse(brushSilueta, 54, 33, 42, 42);
                    g.FillEllipse(brushSilueta, 30, 88, 90, 50);
                }
            }
            return bmp;
        }

        private void CargarFotoSocio(string nombre, string apellido, byte[] bytesFoto)
        {
            if (bytesFoto != null && bytesFoto.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(bytesFoto))
                using (Image imgTemp = Image.FromStream(ms))
                {
                    AsignarImagenPictureBox(picPerfil, new Bitmap(imgTemp));
                    return;
                }
            }

            string iniciales = "";
            if (!string.IsNullOrEmpty(nombre)) iniciales += nombre.Substring(0, 1).ToUpper();
            if (!string.IsNullOrEmpty(apellido)) iniciales += apellido.Substring(0, 1).ToUpper();

            Bitmap bmp = new Bitmap(150, 150);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(TemaManager.FondoSecundario);

                using (Brush brush = new SolidBrush(TemaManager.Acento))
                {
                    g.FillEllipse(brush, 15, 15, 120, 120);
                }

                using (Font font = new Font(TemaManager.ObtenerFuente().FontFamily, 36, FontStyle.Bold))
                {
                    SizeF textSize = g.MeasureString(iniciales, font);
                    float x = (150 - textSize.Width) / 2;
                    float y = (150 - textSize.Height) / 2;
                    g.DrawString(iniciales, font, Brushes.White, x, y);
                }
            }
            AsignarImagenPictureBox(picPerfil, bmp);
        }

        // 🌟 Modificamos la firma para recibir el nombreCorto
        private void ActualizarEstadoAcceso(int diasRestantes, string mensajeForzado = "", string nombreCorto = "", bool limiteAlcanzado = false)
        {
            if (!string.IsNullOrEmpty(mensajeForzado))
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.Text = mensajeForzado;

                if (mensajeForzado.Contains("NO ENCONTRAD")) EmitirVoz("Socio no encontrado.");
                else if (mensajeForzado.Contains("SIN MEMBRESÍA")) EmitirVoz($"Acceso denegado. {nombreCorto}, no posee una membresía activa.");
                else if (mensajeForzado.Contains("NO INICIADA")) EmitirVoz($"Acceso denegado. {nombreCorto}, su membresía aún no ha comenzado.");

                return;
            }

            if (limiteAlcanzado)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.Text = "⛔ ACCESO DENEGADO\n(YA INGRESÓ HOY)";
                PlayEmbeddedSound("error");
                EmitirVoz($"Acceso denegado. {nombreCorto}, ya registraste tu ingreso del día de hoy.");
                return;
            }

            if (diasRestantes > 5)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(22, 163, 74);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.Text = "✅ ACCESO\nPERMITIDO";
                PlayEmbeddedSound("exito");
                EmitirVoz($"Acceso permitido. Bienvenido {nombreCorto}, le quedan {diasRestantes} días.");
            }
            else if (diasRestantes <= 5 && diasRestantes >= 1)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(245, 158, 11);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.Text = "⚠️ ACCESO\n(CUOTA PRÓXIMA A VENCER)";
                PlayEmbeddedSound("exito");
                EmitirVoz($"Acceso permitido. Bienvenido {nombreCorto}. Atención, su cuota vence en {diasRestantes} {(diasRestantes == 1 ? "día" : "días")}.");
            }
            else
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.Text = "ACCESO DENEGADO\n(CUOTA VENCIDA)";
                PlayEmbeddedSound("error");
                EmitirVoz($"Acceso denegado. Lo siento {nombreCorto}, su cuota está vencida.");
            }
        }

        private void LimpiarLabels()
        {
            lblNombreCompleto.Text = "⏳ ESPERANDO\nSOCIO...";
            lblInicio.Text = "--/--";
            lblFin.Text = "--/--";
            lblDiasRestantes.Text = "-";
            lblValorTipoMembresia.Text = "---";

            AsignarImagenPictureBox(picFPImg, null);
            AsignarImagenPictureBox(picPerfil, DibujarAvatarEnEspera());
            if (txtDni.Visible) txtDni.Focus();

            lblEstadoAcceso.BackColor = Color.FromArgb(71, 85, 105);
            lblEstadoAcceso.ForeColor = Color.White;
            lblEstadoAcceso.Text = "💤 SISTEMA EN ESPERA";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LimpiarLabels();
        }

        private void EmitirVoz(string mensaje)
        {
            if (Properties.Settings.Default.ActivarVoz)
            {
                sintetizadorVoz.SpeakAsyncCancelAll();
                sintetizadorVoz.SpeakAsync(mensaje);
            }
        }

        // ===================================================== 
        // A PARTIR DE AQUÍ VA EXACTAMENTE TU CÓDIGO DE ZKTECO
        // ===================================================== 

        private void HandleVerification()
        {
            try
            {
                List<(int id_socio, byte[] huella)> huellasDB = _huellaRepositorio.ObtenerHuellasDesdeDB();
                bool verificacionExitosa = false;

                foreach (var (idSocio, huellaGuardada) in huellasDB)
                {
                    if (Program.fpInstance.Match(Program.CapTmp, huellaGuardada) > 0)
                    {
                        verificacionExitosa = true;
                        idSocioEncontrado = idSocio;
                        break;
                    }
                }

                if (verificacionExitosa)
                {
                    InfoAccesoSocio info = _chequeoRepositorio.ObtenerEstadoAccesoPorId(idSocioEncontrado);
                    if (info != null)
                    {
                        EvaluarYMostrarAcceso(info);
                        return;
                    }
                }

                LimpiarLabels();
                ActualizarEstadoAcceso(-1, "❌ HUELLA\nNO ENCONTRADA");
                PlayEmbeddedSound("error");
                timer1.Stop();
                timer1.Start();
            }
            catch (Exception ex) { MessageBox.Show($"🚨 Error en verificación: {ex.Message}"); }
        }

        private void RegistrarAsistencia(int idSocio)
        {
            try { _chequeoRepositorio.RegistrarAsistencia(idSocio); }
            catch (Exception ex) { MessageBox.Show($"🚨 Error técnico al registrar asistencia: {ex.Message}"); }
        }

        private FrmSocio ObtenerFormSocio() => Application.OpenForms.OfType<FrmSocio>().FirstOrDefault();

        public static void PlayEmbeddedSound(string soundName)
        {
            if (!Properties.Settings.Default.ActivarSonidos) return;

            string resourceName = $"Control_Gym.Iconos.{soundName}.wav";
            using (Stream soundStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (soundStream != null)
                {
                    soundStream.Position = 0;
                    using (SoundPlayer player = new SoundPlayer(soundStream)) { player.Play(); }
                }
            }
        }

        private void DetenerLectorBiometrico()
        {
            try
            {
                isTimeToDie = true;
                if (captureThread != null && captureThread.IsAlive)
                    captureThread.Join(500);
                captureThread = null;

                if (Program.fpInstance != null)
                {
                    Program.fpInstance.CloseDevice();
                    Program.fpInstance.Finalize();
                }
            }
            catch { }
        }

        private void DisconnectDevice()
        {
            _timerBusquedaDni.Stop();
            _timerBusquedaDni.Dispose();
            DetenerLectorBiometrico();

            try
            {
                sintetizadorVoz.SpeakAsyncCancelAll();
                sintetizadorVoz.Dispose();
            }
            catch { }

            AsignarImagenPictureBox(picFPImg, null);
            AsignarImagenPictureBox(picPerfil, null);
        }

        private void FrmChequeo_FormClosing(object sender, FormClosingEventArgs e) => DisconnectDevice();

        private void FrmChequeo_Leave(object sender, EventArgs e)
        {
            Program.isRegistering = false; Program.isModifiying = false; Program.isIdentifying = false;
        }

        private void InitializeDevice()
        {
            DetenerLectorBiometrico();

            if (Program.fpInstance == null)
                Program.fpInstance = new zkfp();

            if (zkfp.ZKFP_ERR_OK == Program.fpInstance.Initialize())
            {
                if (zkfp2.GetDeviceCount() > 0) OpenDevice(0);
                else
                {
                    Program.fpInstance.Finalize();
                    MessageBox.Show(
                        "⚠ No se detectó ningún lector de huellas conectado.\n\nConecte el lector USB o cambie el método de verificación a 'Teclado' desde el módulo de Configuración.",
                        "Dispositivo Biométrico No Encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void OpenDevice(int deviceIndex)
        {
            if (zkfp.ZKFP_ERR_OK != Program.fpInstance.OpenDevice(deviceIndex)) return;

            Program.RegisterCount = 0;
            regTempLen = 0;
            fid = Program.idSocioSeleccionado;

            if (Program.RegTmps == null || Program.RegTmps.Length < Program.REGISTER_FINGER_COUNT)
                Program.RegTmps = new byte[Program.REGISTER_FINGER_COUNT][];

            for (int i = 0; i < Program.REGISTER_FINGER_COUNT; i++)
                Program.RegTmps[i] = new byte[TEMPLATE_SIZE];

            SetDeviceParameters();
            FPBuffer = new byte[mfpWidth * mfpHeight];

            isTimeToDie = false;
            captureThread = new Thread(DoCapture) { IsBackground = true };
            captureThread.Start();
        }

        private void SetDeviceParameters()
        {
            byte[] paramValue = new byte[4];
            int size = 4;
            Program.fpInstance.GetParameters(1, paramValue, ref size);
            zkfp2.ByteArray2Int(paramValue, ref mfpWidth);
            size = 4;
            Program.fpInstance.GetParameters(2, paramValue, ref size);
            zkfp2.ByteArray2Int(paramValue, ref mfpHeight);
        }

        private void DoCapture()
        {
            try
            {
                while (!isTimeToDie)
                {
                    cbCapTmp = TEMPLATE_SIZE;
                    if (Program.fpInstance != null &&
                        Program.fpInstance.AcquireFingerprint(FPBuffer, Program.CapTmp, ref cbCapTmp) == zkfp.ZKFP_ERR_OK)
                    {
                        SendMessage(formHandle, MESSAGE_CAPTURED_OK, IntPtr.Zero, IntPtr.Zero);
                    }
                    Thread.Sleep(100);
                }
            }
            catch { }
        }

        protected override void DefWndProc(ref Message m)
        {
            if (m.Msg == MESSAGE_CAPTURED_OK)
            {
                DisplayFingerPrintImage();
                if (Program.isRegistering) HandleRegistration();
                else if (Program.isModifiying) HandleModification();
                else HandleVerification();
            }
            else base.DefWndProc(ref m);
        }

        private void DisplayFingerPrintImage(PictureBox pictureBox = null)
        {
            MemoryStream ms = new MemoryStream();
            try
            {
                BitmapFormat.GetBitmap(FPBuffer, mfpWidth, mfpHeight, ref ms);
                AsignarImagenPictureBox(pictureBox ?? picFPImg, new Bitmap(ms));
            }
            finally
            {
                ms?.Dispose();
            }
        }

        private void HandleModification()
        {
            try
            {
                FrmSocio formSocio = ObtenerFormSocio();
                if (formSocio != null && formSocio.picHuella != null) DisplayFingerPrintImage(formSocio.picHuella);

                if (Program.RegisterCount == 0) fid = random.Next(1, 100000);

                int score = 0;
                if (zkfp.ZKFP_ERR_OK == Program.fpInstance.Identify(Program.CapTmp, ref fid, ref score))
                    Program.fpInstance.DelRegTemplate(fid);

                if (Program.RegTmps == null) Program.RegTmps = new byte[Program.REGISTER_FINGER_COUNT][];

                if (Program.RegisterCount > 0 && Program.fpInstance.Match(Program.CapTmp, Program.RegTmps[Program.RegisterCount - 1]) <= 0)
                {
                    MessageBox.Show($"⚠ Por favor, use el mismo dedo {Program.REGISTER_FINGER_COUNT} veces.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Array.Copy(Program.CapTmp, Program.RegTmps[Program.RegisterCount], cbCapTmp);
                Program.RegisterCount++;

                if (formSocio != null)
                    formSocio.lblResultadoHuella.Text = $"Presione el mismo dedo {Program.REGISTER_FINGER_COUNT - Program.RegisterCount} veces más";

                if (Program.RegisterCount >= Program.REGISTER_FINGER_COUNT) FinalizeModification();
            }
            catch (Exception ex) { MessageBox.Show($"🚨 Error en HandleModification: {ex.Message}"); }
        }

        private void HandleRegistration()
        {
            try
            {
                FrmSocio formSocio = ObtenerFormSocio();
                if (formSocio != null && formSocio.picHuella != null) DisplayFingerPrintImage(formSocio.picHuella);

                if (Program.RegisterCount == 0) fid = random.Next(1, 100000);

                int score = 0;
                if (zkfp.ZKFP_ERR_OK == Program.fpInstance.Identify(Program.CapTmp, ref fid, ref score))
                    Program.fpInstance.DelRegTemplate(fid);

                if (Program.RegTmps == null) Program.RegTmps = new byte[Program.REGISTER_FINGER_COUNT][];

                if (Program.RegisterCount > 0 && Program.fpInstance.Match(Program.CapTmp, Program.RegTmps[Program.RegisterCount - 1]) <= 0)
                {
                    MessageBox.Show($"⚠ Por favor, use el mismo dedo {Program.REGISTER_FINGER_COUNT} veces.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Array.Copy(Program.CapTmp, Program.RegTmps[Program.RegisterCount], cbCapTmp);
                Program.RegisterCount++;

                if (formSocio != null)
                    formSocio.lblResultadoHuella.Text = $"Presione el mismo dedo {Program.REGISTER_FINGER_COUNT - Program.RegisterCount} veces más";

                if (Program.RegisterCount >= Program.REGISTER_FINGER_COUNT) FinalizeRegistration();
            }
            catch (Exception ex) { MessageBox.Show($"🚨 Error en HandleRegistration: {ex.Message}"); }
        }

        private void FinalizeModification()
        {
            try
            {
                FrmSocio formSocio = ObtenerFormSocio();
                Program.RegisterCount = 0;

                int ret = Program.fpInstance.GenerateRegTemplate(Program.RegTmps[0], Program.RegTmps[1], Program.RegTmps[2], RegTmp, ref regTempLen);

                if (zkfp.ZKFP_ERR_OK == ret)
                {
                    fid = random.Next(1, 100000);
                    ret = Program.fpInstance.AddRegTemplate(fid, RegTmp);

                    if (zkfp.ZKFP_ERR_OK == ret && Program.isModifiying)
                    {
                        if (_huellaRepositorio.GuardarHuella(Program.idSocioSeleccionado, RegTmp))
                        {
                            MessageBox.Show("✨ Huella digital modificada y guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Program.isRegistering = false;
                            Program.isIdentifying = true;
                            Program.isModifiying = false;
                            Program.HuellaTemplate = RegTmp;
                            Program.idSocioSeleccionado = -1;

                            if (formSocio != null) formSocio.InicializarFormulario();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"🚨 Error: {ex.Message}"); }
        }

        private void FinalizeRegistration()
        {
            try
            {
                FrmSocio formSocio = ObtenerFormSocio();
                Program.RegisterCount = 0;

                int ret = Program.fpInstance.GenerateRegTemplate(Program.RegTmps[0], Program.RegTmps[1], Program.RegTmps[2], RegTmp, ref regTempLen);

                if (zkfp.ZKFP_ERR_OK == ret)
                {
                    fid = random.Next(1, 100000);
                    ret = Program.fpInstance.AddRegTemplate(fid, RegTmp);

                    if (zkfp.ZKFP_ERR_OK == ret)
                    {
                        Program.isRegistering = false;
                        Program.isIdentifying = true;
                        Program.HuellaTemplate = RegTmp;

                        if (formSocio != null)
                        {
                            formSocio.lblResultadoHuella.Text = "✨ Huella capturada. Guarde el Socio.";
                            formSocio.btnCancelarRegHuella.Visible = false;
                            formSocio.btnRegistrarHuella.Visible = false;

                            var btnGuardar = formSocio.Controls.Find("btnGuardarModal", true).FirstOrDefault() as Button;
                            var btnCancelar = formSocio.Controls.Find("btnCancelarModal", true).FirstOrDefault() as Button;

                            if (btnGuardar != null) btnGuardar.Enabled = true;
                            if (btnCancelar != null) btnCancelar.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"🚨 Error: {ex.Message}"); }
        }
    }
}