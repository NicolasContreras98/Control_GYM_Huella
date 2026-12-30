using Control_Gym.Capa_de_datos;
using Control_Gym.ClasesAuxiliares;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAcceso : Form
    {
        /* ===================================================== */
        /* 1) 🏗️ CAMPOS / CONSTRUCTOR Y EVENTOS HIJOS          */
        /* ===================================================== */

        public string dni_global = string.Empty;

        private readonly SpeechSynthesizer sintetizadorVoz = new SpeechSynthesizer();
        private readonly AccesoRepositorio _chequeoRepositorio = new AccesoRepositorio();

        private string metodo = Properties.Settings.Default.MetodoVerificacion;
        private readonly System.Windows.Forms.Timer _timerBusquedaDni = new System.Windows.Forms.Timer { Interval = 1100 };

        private readonly System.Windows.Forms.Timer _timerEscaneo = new System.Windows.Forms.Timer { Interval = 20 };
        private bool _esperandoFinBarridoBiometrico = false;
        private bool _tieneResultadoBiometricoPendiente = false;
        private int? _idSocioPendiente = null;
        private string _errorVerificacionPendiente = null;
        private double _faseEscaneo = 0; // 0.0 -> 1.0 baja | 1.0 -> 2.0 sube
        private int _lineaEscaneoY = 2;
        private bool _estaEscaneando = false;
        private Color _colorMarcoHuella = Color.FromArgb(148, 163, 184); // Gris en reposo
        private readonly Color _colorEscaneoNaranja = Color.FromArgb(230, 81, 0);

        private bool _eventosBiometricosSuscriptos = false;
        private bool _dispositivoSinLectorAvisado = false;

        public FrmAcceso()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);

            txtDni.MaxLength = 20;
            txtDni.KeyPress += TxtDni_KeyPress;
            txtDni.KeyDown += TxtDni_KeyDown;
            txtDni.TextChanged += TxtDni_TextChanged;
            this.VisibleChanged += FrmAcceso_VisibleChanged;
            this.Leave += FrmAcceso_Leave;
            this.FormClosing += FrmChequeo_FormClosing;

            _timerBusquedaDni.Tick += (s, e) =>
            {
                _timerBusquedaDni.Stop();
                ProcesarBusquedaDni();
            };

            typeof(Panel).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, pnlBordeHuella, new object[] { true });

            pnlBordeHuella.Padding = new Padding(8);
            pnlBordeHuella.Paint += PnlBordeHuella_Paint;
            picFPImg.Paint += PicFPImg_Paint;

            _timerEscaneo.Tick += (s, e) =>
            {
                if (!_estaEscaneando || picFPImg.Height <= 8) return;

                int minY = 2;
                int maxY = picFPImg.Height - 2;

                _faseEscaneo += 0.11;

                if (_faseEscaneo <= 1.0)
                {
                    _lineaEscaneoY = minY + (int)Math.Round((maxY - minY) * _faseEscaneo);
                }
                else if (_faseEscaneo < 2.0)
                {
                    double tSubida = _faseEscaneo - 1.0;
                    _lineaEscaneoY = maxY - (int)Math.Round((maxY - minY) * tSubida);
                }
                else
                {
                    _lineaEscaneoY = minY;
                    _estaEscaneando = false;
                    _timerEscaneo.Stop();
                    picFPImg.Invalidate();

                    if (_esperandoFinBarridoBiometrico && _tieneResultadoBiometricoPendiente)
                    {
                        AplicarResultadoVerificacionPendiente();
                    }
                    return;
                }

                picFPImg.Invalidate();
            };

            SuscribirEventosBiometricos();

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
                SuscribirEventosBiometricos();

                metodo = Properties.Settings.Default.MetodoVerificacion;
                if (string.IsNullOrEmpty(metodo)) metodo = "Lector de huellas";

                bool modoTeclado = metodo.Equals("Teclado", StringComparison.OrdinalIgnoreCase)
                                || metodo.Equals("Teclado numérico", StringComparison.OrdinalIgnoreCase);

                if (modoTeclado)
                {
                    GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Inactivo, -1);
                }
                else
                {
                    if (GestorBiometrico.Instancia.AsegurarDispositivoAbierto(out string error))
                    {
                        _dispositivoSinLectorAvisado = false;
                        if (EstaActivoEnPantalla())
                            GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Verificacion, -1);
                    }
                    else if (!_dispositivoSinLectorAvisado)
                    {
                        _dispositivoSinLectorAvisado = true;
                        MessageBox.Show(
                            $"⚠ {error}\n\nConecte el lector USB o cambie el método de verificación a 'Teclado' desde el módulo de Configuración.",
                            "Dispositivo Biométrico No Encontrado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }

                txtDni.Visible = modoTeclado;
                pnlBordeHuella.Visible = !modoTeclado;

                lblInstruccion.Text = modoTeclado ? "⌨️ INGRESE SU DOCUMENTO :" : "👆 COLOQUE SU HUELLA :";

                LimpiarLabels();

                AplicarEscalaAdaptativaAcceso();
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

                using (Font font = TemaManager.ObtenerFuenteEscalada(picPerfil, 26f, FontStyle.Bold))
                {
                    SizeF textSize = g.MeasureString(iniciales, font);
                    float x = (150 - textSize.Width) / 2;
                    float y = (150 - textSize.Height) / 2;
                    g.DrawString(iniciales, font, Brushes.White, x, y);
                }
            }
            AsignarImagenPictureBox(picPerfil, bmp);
        }

        private void ActualizarEstadoAcceso(int diasRestantes, string mensajeForzado = "", string nombreCorto = "", bool limiteAlcanzado = false)
        {
            if (!string.IsNullOrEmpty(mensajeForzado))
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.SetTextoSanitizado(mensajeForzado);
                EstablecerEstadoMarcoHuella("denegado");

                if (mensajeForzado.Contains("NO ENCONTRAD")) EmitirVoz("Socio no encontrado.");
                else if (mensajeForzado.Contains("SIN MEMBRESÍA")) EmitirVoz($"Acceso denegado. {nombreCorto}, no posee una membresía activa.");
                else if (mensajeForzado.Contains("NO INICIADA")) EmitirVoz($"Acceso denegado. {nombreCorto}, su membresía aún no ha comenzado.");

                return;
            }

            if (limiteAlcanzado)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.SetTextoSanitizado("⛔ ACCESO DENEGADO\n(YA INGRESÓ HOY)");
                EstablecerEstadoMarcoHuella("denegado");
                PlayEmbeddedSound("error");
                EmitirVoz($"Acceso denegado. {nombreCorto}, ya registraste tu ingreso del día de hoy.");
                return;
            }

            if (diasRestantes > 5)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(22, 163, 74);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.SetTextoSanitizado("✅ ACCESO\nPERMITIDO");
                EstablecerEstadoMarcoHuella("permitido");
                PlayEmbeddedSound("exito");
                EmitirVoz($"Acceso permitido. Bienvenido {nombreCorto}, le quedan {diasRestantes} días.");
            }
            else if (diasRestantes <= 5 && diasRestantes >= 1)
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(245, 158, 11);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.SetTextoSanitizado("⚠️ ACCESO\n(CUOTA PRÓXIMA A VENCER)");
                EstablecerEstadoMarcoHuella("alerta");
                PlayEmbeddedSound("exito");
                EmitirVoz($"Acceso permitido. Bienvenido {nombreCorto}. Atención, su cuota vence en {diasRestantes} {(diasRestantes == 1 ? "día" : "días")}.");
            }
            else
            {
                lblEstadoAcceso.BackColor = Color.FromArgb(220, 38, 38);
                lblEstadoAcceso.ForeColor = Color.White;
                lblEstadoAcceso.SetTextoSanitizado("ACCESO DENEGADO\n(CUOTA VENCIDA)");
                EstablecerEstadoMarcoHuella("denegado");
                PlayEmbeddedSound("error");
                EmitirVoz($"Acceso denegado. Lo siento {nombreCorto}, su cuota está vencida.");
            }
        }

        private void LimpiarLabels()
        {
            LimpiarEstadoVerificacionPendiente();
            timer1.Stop();

            lblNombreCompleto.SetTextoSanitizado("⏳ ESPERANDO\nSOCIO...");
            lblInicio.SetTextoSanitizado("--/--");
            lblFin.SetTextoSanitizado("--/--");
            lblDiasRestantes.SetTextoSanitizado("-");
            lblValorTipoMembresia.SetTextoSanitizado("---");

            AsignarImagenPictureBox(picFPImg, null);
            AsignarImagenPictureBox(picPerfil, DibujarAvatarEnEspera());
            EstablecerEstadoMarcoHuella("reposo");
            if (txtDni.Visible) txtDni.Focus();

            lblEstadoAcceso.BackColor = Color.FromArgb(71, 85, 105);
            lblEstadoAcceso.ForeColor = Color.White;
            lblEstadoAcceso.SetTextoSanitizado("💤 SISTEMA EN ESPERA");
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

        private void PnlBordeHuella_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlBordeHuella.Width - 1;
            int h = pnlBordeHuella.Height - 1;
            int largo = 22;
            int grosor = 3;

            using (Pen penFondo = new Pen(Color.FromArgb(75, _colorMarcoHuella), 1))
            {
                g.DrawRectangle(penFondo, 2, 2, w - 4, h - 4);
            }

            using (Pen pen = new Pen(_colorMarcoHuella, grosor))
            {
                g.DrawLine(pen, 1, 1, largo, 1);
                g.DrawLine(pen, 1, 1, 1, largo);

                g.DrawLine(pen, w - largo, 1, w, 1);
                g.DrawLine(pen, w, 1, w, largo);

                g.DrawLine(pen, 1, h - largo, 1, h);
                g.DrawLine(pen, 1, h, largo, h);

                g.DrawLine(pen, w - largo, h, w, h);
                g.DrawLine(pen, w, h - largo, w, h);
            }
        }

        private void PicFPImg_Paint(object sender, PaintEventArgs e)
        {
            if (!_estaEscaneando) return;

            var g = e.Graphics;
            int w = picFPImg.Width;
            int y = Math.Max(0, Math.Min(picFPImg.Height - 1, _lineaEscaneoY));

            using (Pen penGlow = new Pen(Color.FromArgb(90, 255, 167, 38), 6))
                g.DrawLine(penGlow, 0, y, w, y);

            using (Pen penLinea = new Pen(Color.FromArgb(255, 167, 38), 2))
                g.DrawLine(penLinea, 0, y, w, y);
        }

        private void EstablecerEstadoMarcoHuella(string estado)
        {
            switch (estado)
            {
                case "escaneando":
                    _estaEscaneando = true;
                    _faseEscaneo = 0;
                    _lineaEscaneoY = 2;
                    _colorMarcoHuella = _colorEscaneoNaranja;
                    _timerEscaneo.Stop();
                    _timerEscaneo.Start();
                    break;
                case "permitido":
                    _estaEscaneando = false;
                    _timerEscaneo.Stop();
                    _colorMarcoHuella = Color.FromArgb(22, 163, 74);
                    break;
                case "alerta":
                    _estaEscaneando = false;
                    _timerEscaneo.Stop();
                    _colorMarcoHuella = Color.FromArgb(245, 158, 11);
                    break;
                case "denegado":
                    _estaEscaneando = false;
                    _timerEscaneo.Stop();
                    _colorMarcoHuella = Color.FromArgb(220, 38, 38);
                    break;
                default:
                    _estaEscaneando = false;
                    _timerEscaneo.Stop();
                    _colorMarcoHuella = Color.FromArgb(148, 163, 184);
                    break;
            }
            pnlBordeHuella.Invalidate();
            picFPImg.Invalidate();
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

        /* ===================================================== */
        /* 4) 👆 INTEGRACIÓN CON GESTOR BIOMÉTRICO              */
        /* ===================================================== */

        private void SuscribirEventosBiometricos()
        {
            if (_eventosBiometricosSuscriptos) return;

            var gestor = GestorBiometrico.Instancia;
            gestor.ImagenCapturada += Gestor_ImagenCapturada;
            gestor.ProgresoRegistro += Gestor_ProgresoRegistro;
            gestor.RegistroCompletado += Gestor_RegistroCompletado;
            gestor.ModificacionCompletada += Gestor_ModificacionCompletada;
            gestor.VerificacionCompletada += Gestor_VerificacionCompletada;
            gestor.ErrorBiometrico += Gestor_ErrorBiometrico;
            _eventosBiometricosSuscriptos = true;
        }

        private void DesuscribirEventosBiometricos()
        {
            if (!_eventosBiometricosSuscriptos) return;

            var gestor = GestorBiometrico.Instancia;
            gestor.ImagenCapturada -= Gestor_ImagenCapturada;
            gestor.ProgresoRegistro -= Gestor_ProgresoRegistro;
            gestor.RegistroCompletado -= Gestor_RegistroCompletado;
            gestor.ModificacionCompletada -= Gestor_ModificacionCompletada;
            gestor.VerificacionCompletada -= Gestor_VerificacionCompletada;
            gestor.ErrorBiometrico -= Gestor_ErrorBiometrico;
            _eventosBiometricosSuscriptos = false;
        }

        private void EjecutarEnUi(Action accion)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired) this.BeginInvoke(accion);
            else accion();
        }

        private void Gestor_ImagenCapturada(Image imagen, ModoBiometrico modo)
        {
            EjecutarEnUi(() =>
            {
                if (modo == ModoBiometrico.Verificacion)
                {
                    if (!EstaActivoEnPantalla())
                    {
                        imagen?.Dispose();
                        return;
                    }
                    timer1.Stop();
                    _tieneResultadoBiometricoPendiente = false;
                    _idSocioPendiente = null;
                    _errorVerificacionPendiente = null;
                    _esperandoFinBarridoBiometrico = true;

                    AsignarImagenPictureBox(picFPImg, imagen);
                    EstablecerEstadoMarcoHuella("escaneando");
                    return;
                }

                FrmSocio formSocio = ObtenerFormSocio();
                if (formSocio != null && !formSocio.IsDisposed && formSocio.picHuella != null)
                {
                    Action asignar = () =>
                    {
                        Image anterior = formSocio.picHuella.Image;
                        formSocio.picHuella.Image = imagen;
                        anterior?.Dispose();
                    };
                    if (formSocio.InvokeRequired) formSocio.BeginInvoke(asignar);
                    else asignar();
                }
                else
                {
                    imagen?.Dispose();
                }
            });
        }

        private void Gestor_ProgresoRegistro(string mensaje, int faltantes)
        {
            FrmSocio formSocio = ObtenerFormSocio();
            if (formSocio == null || formSocio.IsDisposed) return;

            Action act = () => formSocio.lblResultadoHuella.Text = mensaje;
            if (formSocio.InvokeRequired) formSocio.BeginInvoke(act);
            else act();
        }

        private void Gestor_RegistroCompletado(byte[] template)
        {
            FrmSocio formSocio = ObtenerFormSocio();
            if (formSocio == null || formSocio.IsDisposed) return;

            Action actualizarUi = () =>
            {
                formSocio.lblResultadoHuella.Text = "✨ Huella capturada. Guarde el Socio.";
                formSocio.btnCancelarRegHuella.Visible = false;
                formSocio.btnRegistrarHuella.Visible = false;
                formSocio.btnRegistrarHuella.Enabled = false;

                formSocio.NotificarHuellaActualizada();

                if (formSocio.Controls.Find("btnGuardarModal", true).FirstOrDefault() is Button btnGuardar)
                {
                    btnGuardar.Enabled = true;
                    btnGuardar.Visible = true;
                }

                if (formSocio.Controls.Find("btnCancelarModal", true).FirstOrDefault() is Button btnCancelar)
                    btnCancelar.Enabled = true;
            };

            if (formSocio.InvokeRequired) formSocio.BeginInvoke(actualizarUi);
            else actualizarUi();
        }

        private void Gestor_ModificacionCompletada(int idSocio, byte[] template)
        {
            FrmSocio formSocio = ObtenerFormSocio();

            Action mostrarMsg = () => MessageBox.Show(
                "✨ Huella digital modificada y guardada correctamente.",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            EjecutarEnUi(mostrarMsg);

            if (formSocio == null || formSocio.IsDisposed) return;

            Action actualizarUi = () =>
            {
                formSocio.lblResultadoHuella.Text = "✨ Huella actualizada.";
                formSocio.btnCancelarRegHuella.Visible = false;
                formSocio.btnRegistrarHuella.Visible = false;
                formSocio.btnRegistrarHuella.Enabled = true;
                formSocio.btnBorrarHuella.Visible = true;

                formSocio.NotificarHuellaActualizada();

                if (formSocio.Controls.Find("btnGuardarModal", true).FirstOrDefault() is Button btnGuardar)
                {
                    btnGuardar.Enabled = true;
                    btnGuardar.Visible = true;
                }

                if (formSocio.Controls.Find("btnCancelarModal", true).FirstOrDefault() is Button btnCancelar)
                    btnCancelar.Enabled = true;
            };

            if (formSocio.InvokeRequired) formSocio.BeginInvoke(actualizarUi);
            else actualizarUi();
        }

        private void Gestor_VerificacionCompletada(int? idSocioEncontrado, byte[] template)
        {
            EjecutarEnUi(() =>
            {
                if (!EstaActivoEnPantalla())
                {
                    LimpiarEstadoVerificacionPendiente();
                    return;
                }

                _idSocioPendiente = idSocioEncontrado;
                _errorVerificacionPendiente = null;
                _tieneResultadoBiometricoPendiente = true;

                if (!_estaEscaneando || !_esperandoFinBarridoBiometrico)
                {
                    AplicarResultadoVerificacionPendiente();
                }
            });
        }

        private void Gestor_ErrorBiometrico(string mensaje)
        {
            EjecutarEnUi(() =>
            {
                MessageBox.Show($"⚠ {mensaje}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        private void FrmAcceso_Leave(object sender, EventArgs e)
        {
            _estaEscaneando = false;
            _timerEscaneo.Stop();
            timer1.Stop();
            LimpiarEstadoVerificacionPendiente();
            GestorBiometrico.Instancia.PausarSiNoEstaEnSocio();
        }

        private void FrmAcceso_VisibleChanged(object sender, EventArgs e)
        {
            if (!EstaActivoEnPantalla())
            {
                _estaEscaneando = false;
                _timerEscaneo.Stop();
                timer1.Stop();
                LimpiarEstadoVerificacionPendiente();
                GestorBiometrico.Instancia.PausarSiNoEstaEnSocio();
                return;
            }

            bool modoTeclado = metodo.Equals("Teclado", StringComparison.OrdinalIgnoreCase)
                            || metodo.Equals("Teclado numérico", StringComparison.OrdinalIgnoreCase);

            if (!modoTeclado && GestorBiometrico.Instancia.AsegurarDispositivoAbierto(out _))
                GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Verificacion, -1);

            LimpiarLabels();
            if (txtDni.Visible) FocalizarInputDni();

            AplicarEscalaAdaptativaAcceso();
        }

        public void ActivarVerificacionSiCorresponde()
        {
            if (this.IsDisposed) return;

            SuscribirEventosBiometricos();

            metodo = Properties.Settings.Default.MetodoVerificacion;
            if (string.IsNullOrEmpty(metodo)) metodo = "Lector de huellas";

            bool modoTeclado = metodo.Equals("Teclado", StringComparison.OrdinalIgnoreCase)
                            || metodo.Equals("Teclado numérico", StringComparison.OrdinalIgnoreCase);

            txtDni.Visible = modoTeclado;
            pnlBordeHuella.Visible = !modoTeclado;
            lblInstruccion.Text = modoTeclado ? "⌨️ INGRESE SU DOCUMENTO :" : "👆 COLOQUE SU HUELLA :";

            if (modoTeclado)
            {
                GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Inactivo, -1);
                return;
            }

            if (GestorBiometrico.Instancia.AsegurarDispositivoAbierto(out string error))
            {
                _dispositivoSinLectorAvisado = false;
                GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Verificacion, -1);
            }
            else if (!_dispositivoSinLectorAvisado)
            {
                _dispositivoSinLectorAvisado = true;
                MessageBox.Show(
                    $"⚠ {error}\n\nConecte el lector USB o cambie el método de verificación a 'Teclado' desde el módulo de Configuración.",
                    "Dispositivo Biométrico No Encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void FrmChequeo_FormClosing(object sender, FormClosingEventArgs e)
        {
            _timerBusquedaDni.Stop();
            _timerBusquedaDni.Dispose();
            _timerEscaneo.Stop();
            _timerEscaneo.Dispose();

            LimpiarEstadoVerificacionPendiente();
            DesuscribirEventosBiometricos();

            try
            {
                sintetizadorVoz.SpeakAsyncCancelAll();
                sintetizadorVoz.Dispose();
            }
            catch { }

            AsignarImagenPictureBox(picFPImg, null);
            AsignarImagenPictureBox(picPerfil, null);
        }

        private bool EstaActivoEnPantalla()
        {
            if (this.IsDisposed || !this.IsHandleCreated || !this.Visible)
                return false;

            Form formPadre = this.FindForm();
            if (formPadre != null && (formPadre.IsDisposed || !formPadre.Visible))
                return false;

            return true;
        }

        private void AplicarResultadoVerificacionPendiente()
        {
            int? idSocioEncontrado = _idSocioPendiente;
            string errorMsg = _errorVerificacionPendiente;
            LimpiarEstadoVerificacionPendiente();

            try
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    MessageBox.Show($"🚨 Error en verificación: {errorMsg}");
                    return;
                }

                if (idSocioEncontrado.HasValue)
                {
                    InfoAccesoSocio info = _chequeoRepositorio.ObtenerEstadoAccesoPorId(idSocioEncontrado.Value);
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
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error en verificación: {ex.Message}");
            }
        }

        private void LimpiarEstadoVerificacionPendiente()
        {
            _esperandoFinBarridoBiometrico = false;
            _tieneResultadoBiometricoPendiente = false;
            _idSocioPendiente = null;
            _errorVerificacionPendiente = null;
        }

        public void AplicarEscalaAdaptativaAcceso()
        {
            if (this.IsDisposed) return;

            bool pantallaBaja = this.Height < 620 || this.Width < 1060;
            float deltaPantalla = pantallaBaja ? -2f : 0f;

            lblTituloTop.Font = TemaManager.ObtenerFuenteEscalada(lblTituloTop, deltaPantalla, FontStyle.Bold);
            lblTituloDatos.Font = TemaManager.ObtenerFuenteEscalada(lblTituloDatos, deltaPantalla, FontStyle.Bold);
            lblTituloEstado.Font = TemaManager.ObtenerFuenteEscalada(lblTituloEstado, deltaPantalla, FontStyle.Bold);

            lblInstruccion.Font = TemaManager.ObtenerFuenteEscalada(lblInstruccion, pantallaBaja ? -6f : 0f, FontStyle.Bold);
            lblNombreCompleto.Font = TemaManager.ObtenerFuenteEscalada(lblNombreCompleto, pantallaBaja ? -4f : 0f, FontStyle.Bold);
            lblEstadoAcceso.Font = TemaManager.ObtenerFuenteEscalada(lblEstadoAcceso, pantallaBaja ? -6f : 0f, FontStyle.Bold);

            label2.Font = TemaManager.ObtenerFuenteEscalada(label2, deltaPantalla, FontStyle.Regular);
            label3.Font = TemaManager.ObtenerFuenteEscalada(label3, deltaPantalla, FontStyle.Regular);
            label4.Font = TemaManager.ObtenerFuenteEscalada(label4, deltaPantalla, FontStyle.Bold);
            lblTipoMembresia.Font = TemaManager.ObtenerFuenteEscalada(lblTipoMembresia, deltaPantalla, FontStyle.Regular);

            lblInicio.Font = TemaManager.ObtenerFuenteEscalada(lblInicio, deltaPantalla, FontStyle.Bold);
            lblFin.Font = TemaManager.ObtenerFuenteEscalada(lblFin, deltaPantalla, FontStyle.Bold);
            lblDiasRestantes.Font = TemaManager.ObtenerFuenteEscalada(lblDiasRestantes, deltaPantalla, FontStyle.Bold);
            lblValorTipoMembresia.Font = TemaManager.ObtenerFuenteEscalada(lblValorTipoMembresia, deltaPantalla, FontStyle.Bold);

            int altoDisponible = Math.Max(78, pnlInputContenedor.ClientSize.Height - 12);
            int ladoHuella = Math.Min(150, pantallaBaja ? Math.Min(110, altoDisponible) : altoDisponible);
            pnlBordeHuella.Size = new Size(ladoHuella, ladoHuella);
            pnlBordeHuella.Location = new Point(10, Math.Max(4, (pnlInputContenedor.ClientSize.Height - ladoHuella) / 2));

            int ladoPerfil = pantallaBaja ? 96 : 130;
            picPerfil.Size = new Size(ladoPerfil, ladoPerfil);
            pnlSocioTop.Height = Math.Max(115, ladoPerfil + 24);
            lblNombreCompleto.SetBounds(picPerfil.Right + 14, 12, Math.Max(120, pnlSocioTop.Width - picPerfil.Right - 24), pnlSocioTop.Height - 24);

            foreach (Control c in tlpSocioDetalles.Controls)
            {
                if (c is Label l)
                {
                    l.AutoSize = false;
                    l.Dock = DockStyle.Fill;
                    l.TextAlign = (l == label2 || l == label3 || l == label4 || l == lblTipoMembresia)
                        ? ContentAlignment.MiddleRight
                        : ContentAlignment.MiddleLeft;
                }
            }

            CompatibilidadUI.SanitizarControlesRecursivo(this);
        }
    }
}