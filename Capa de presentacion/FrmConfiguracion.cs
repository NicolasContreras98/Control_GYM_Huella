using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Control_Gym.Capa_de_datos;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmConfiguracion : Form
    {
        private bool _cargando = true;
        private bool _botVerificado = false;
        private bool _cambiandoMetodoVerificacion = false;
        private bool _eventosConectados = false;
        private bool _logoCargado = false;
        private Image _logoInicial;

        private static Dictionary<string, string> _cacheConfigExtra;
        private static readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        private static readonly Color ColorVerdeEstado = Color.FromArgb(52, 211, 153);

        private readonly List<(string Nombre, Color Color)> _coloresEnfasis = new List<(string, Color)>
        {
            ("Rojo", Color.FromArgb(239, 68, 68)),
            ("Naranja", Color.FromArgb(234, 88, 12)),
            ("Coral", Color.FromArgb(249, 115, 22)),
            ("Ámbar", Color.FromArgb(245, 158, 11)),
            ("Oro Viejo", Color.FromArgb(202, 138, 4)),
            ("Lima", Color.FromArgb(101, 163, 13)),
            ("Esmeralda", Color.FromArgb(16, 185, 129)),
            ("Turquesa", Color.FromArgb(20, 184, 166)),
            ("Cian", Color.FromArgb(8, 145, 178)),
            ("Azul Eléctrico", Color.FromArgb(13, 110, 253)),
            ("Azul Marino", Color.FromArgb(30, 58, 138)),
            ("Índigo", Color.FromArgb(79, 70, 229)),
            ("Violeta", Color.FromArgb(124, 58, 237)),
            ("Amatista", Color.FromArgb(147, 51, 234)),
            ("Fucsia", Color.FromArgb(219, 39, 119)),
            ("Rubí", Color.FromArgb(190, 18, 60)),
            ("Carmesí", Color.FromArgb(220, 38, 38)),
            ("Gris Pizarra", Color.FromArgb(71, 85, 105))
        };

        public FrmConfiguracion()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            ActivarDobleBufferEnContenedores(this);

            _logoInicial = pbLogoPreview.Image != null ? (Image)pbLogoPreview.Image.Clone() : null;
            InicializarFormulario();
        }

        private static void ActivarDobleBufferEnContenedores(Control raiz)
        {
            PropertyInfo prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (Control ctrl in raiz.Controls)
            {
                if (ctrl is Panel || ctrl is TableLayoutPanel)
                {
                    prop?.SetValue(ctrl, true, null);
                }
                if (ctrl.HasChildren)
                {
                    ActivarDobleBufferEnContenedores(ctrl);
                }
            }
        }

        public void InicializarFormulario()
        {
            this.SuspendLayout();
            _cargando = true;

            try
            {
                if (cbEnfasis.Items.Count == 0)
                {
                    cbEnfasis.BeginUpdate();
                    foreach (var item in _coloresEnfasis) cbEnfasis.Items.Add(item.Nombre);
                    cbEnfasis.EndUpdate();
                }

                if (!_eventosConectados)
                {
                    ConectarEventosGenerales();
                    ConectarEventosLogo();
                    ConectarEventosTelegram();
                    InicializarEventosFrecuenciaTelegram();
                    _eventosConectados = true;
                }

                CargarConfiguracionGuardada();
            }
            finally
            {
                _cargando = false;
                AplicarTemaLocal();
                AjustarAnchosCombosMitad();
                AcomodarControlesLogo();
                AjustarAnchoComboFrecuencia();
                CentrarTodosLosModales();
                this.ResumeLayout(true);
            }
        }

        #region Persistencia Auxiliar

        private static string ObtenerRutaConfigExtra()
        {
            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Control_Gym");
            if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);
            return Path.Combine(carpeta, "ajustes_extra.ini");
        }

        private static Dictionary<string, string> LeerConfigExtra()
        {
            if (_cacheConfigExtra != null)
                return _cacheConfigExtra;

            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string ruta = ObtenerRutaConfigExtra();
            if (File.Exists(ruta))
            {
                foreach (string linea in File.ReadAllLines(ruta))
                {
                    int sep = linea.IndexOf('=');
                    if (sep > 0)
                        dict[linea.Substring(0, sep).Trim()] = linea.Substring(sep + 1).Trim();
                }
            }

            _cacheConfigExtra = dict;
            return _cacheConfigExtra;
        }

        private static string ObtenerExtra(string clave, string valorPorDefecto)
        {
            var dict = LeerConfigExtra();
            return dict.TryGetValue(clave, out string val) && !string.IsNullOrEmpty(val) ? val : valorPorDefecto;
        }

        private static void GuardarExtra(string clave, string valor)
        {
            var dict = LeerConfigExtra();
            dict[clave] = valor ?? "";
            var lineas = new List<string>(dict.Count);
            foreach (var kv in dict) lineas.Add($"{kv.Key}={kv.Value}");
            File.WriteAllLines(ObtenerRutaConfigExtra(), lineas);
        }

        private static void GuardarSettingSiExiste(string nombrePropiedad, object valor)
        {
            try
            {
                var prop = Properties.Settings.Default.GetType().GetProperty(nombrePropiedad);
                if (prop != null && prop.CanWrite)
                    prop.SetValue(Properties.Settings.Default, valor);
            }
            catch { }
        }

        private static T LeerSettingSiExiste<T>(string nombrePropiedad, T porDefecto)
        {
            try
            {
                var prop = Properties.Settings.Default.GetType().GetProperty(nombrePropiedad);
                if (prop != null && prop.CanRead && prop.GetValue(Properties.Settings.Default) is T tipado)
                    return tipado;
            }
            catch { }
            return porDefecto;
        }

        private string LeerAjuste(string clave, string porDefecto) =>
            LeerSettingSiExiste(clave, ObtenerExtra(clave, porDefecto));

        private void GuardarAjuste(string clave, object valor, bool guardarSettings = true)
        {
            GuardarExtra(clave, valor?.ToString() ?? "");
            GuardarSettingSiExiste(clave, valor);
            if (guardarSettings) Properties.Settings.Default.Save();
        }

        private bool TryObtenerCredencialesTelegram(out string token, out string chatId)
        {
            token = Properties.Settings.Default.TelegramBotToken?.Trim() ?? "";
            chatId = Properties.Settings.Default.TelegramChatId?.Trim() ?? "";
            return !string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(chatId);
        }

        #endregion

        #region Carga y Guardado de Configuración General

        private static void SeleccionarItemCombo(ComboBox cb, string valor, int indiceDefecto)
        {
            int idx = cb.Items.IndexOf(valor);
            int objetivo = idx >= 0 ? idx : indiceDefecto;
            if (cb.SelectedIndex != objetivo)
                cb.SelectedIndex = objetivo;
        }

        private void CargarConfiguracionGuardada()
        {
            var cfg = Properties.Settings.Default;

            if (rbModoOscuro.Checked != cfg.ModoOscuro) rbModoOscuro.Checked = cfg.ModoOscuro;
            if (rbModoClaro.Checked != !cfg.ModoOscuro) rbModoClaro.Checked = !cfg.ModoOscuro;

            int idxColor = BuscarIndiceColorEnfasis(cfg.ColorEnfasis);
            if (cbEnfasis.SelectedIndex != idxColor) cbEnfasis.SelectedIndex = idxColor;

            SeleccionarItemCombo(cbFuente, string.IsNullOrWhiteSpace(cfg.FuenteBase) ? "Segoe UI" : cfg.FuenteBase, 0);
            SeleccionarItemCombo(cbTamanio, string.IsNullOrWhiteSpace(cfg.TamanioFuente) ? "Normal" : cfg.TamanioFuente, 2);

            string modoArranque = LeerAjuste("IniciarEn", LeerAjuste("ModoArranque", "Pantalla Completa"));
            SeleccionarItemCombo(cbIniciarEn, modoArranque, 0);

            string nombreGym = LeerAjuste("NombreGimnasio", "CONTROL GYM");
            if (txtNombreGimnasio.Text != nombreGym) txtNombreGimnasio.Text = nombreGym;

            chkActivarSonidos.Checked = bool.Parse(LeerAjuste("ActivarSonidos", "true"));
            chkActivarVoz.Checked = bool.Parse(LeerAjuste("ActivarVoz", "true"));

            if (!_logoCargado)
                CargarLogoPreview();

            string metodoVerif = LeerAjuste("MetodoVerificacion", "Teclado");
            bool esHuella = metodoVerif.IndexOf("huella", StringComparison.OrdinalIgnoreCase) >= 0;
            if (rbHuella.Checked != esHuella) rbHuella.Checked = esHuella;
            if (rbTeclado.Checked != !esHuella) rbTeclado.Checked = !esHuella;
            ActualizarEstilosBotonesSelector();

            SeleccionarItemCombo(cbLimiteAcceso, LeerAjuste("LimiteAccesoDiario", "1 vez al día"), 0);

            txtBotToken.Text = cfg.TelegramBotToken ?? "";
            txtChatId.Text = cfg.TelegramChatId ?? "";
            chkBackupAutoTg.Checked = bool.Parse(ObtenerExtra("TelegramBackupAuto", "true"));
            CargarFrecuenciaTelegram();
            ActualizarEstadoBackupEnTarjeta();
        }

        private int BuscarIndiceColorEnfasis(string colorHexGuardado)
        {
            int idxNaranja = _coloresEnfasis.FindIndex(c => c.Nombre == "Naranja");
            int indiceDefecto = idxNaranja >= 0 ? idxNaranja : 0;

            if (string.IsNullOrWhiteSpace(colorHexGuardado)) return indiceDefecto;
            try
            {
                Color cGuardado = ColorTranslator.FromHtml(colorHexGuardado);
                for (int i = 0; i < _coloresEnfasis.Count; i++)
                {
                    if (_coloresEnfasis[i].Color.ToArgb() == cGuardado.ToArgb())
                        return i;
                }
            }
            catch { }
            return indiceDefecto;
        }

        private void ConectarEventosGenerales()
        {
            rbModoClaro.CheckedChanged += (s, e) => CambiarModoOscuro(false, rbModoClaro.Checked);
            rbModoOscuro.CheckedChanged += (s, e) => CambiarModoOscuro(true, rbModoOscuro.Checked);

            cbEnfasis.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando || cbEnfasis.SelectedIndex < 0) return;
                Properties.Settings.Default.ColorEnfasis = TemaManager.ColorAString(_coloresEnfasis[cbEnfasis.SelectedIndex].Color);
                Properties.Settings.Default.Save();
                ActualizarTemaEnTiempoReal();
            };

            cbFuente.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando || cbFuente.SelectedItem == null) return;
                Properties.Settings.Default.FuenteBase = cbFuente.SelectedItem.ToString();
                Properties.Settings.Default.Save();
                ActualizarTemaEnTiempoReal();
            };

            cbTamanio.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando || cbTamanio.SelectedItem == null) return;
                Properties.Settings.Default.TamanioFuente = cbTamanio.SelectedItem.ToString();
                Properties.Settings.Default.Save();
                ActualizarTemaEnTiempoReal();
            };

            cbIniciarEn.SelectedIndexChanged += (s, e) =>
            {
                if (!_cargando && cbIniciarEn.SelectedItem != null)
                {
                    string modo = cbIniciarEn.SelectedItem.ToString();
                    GuardarAjuste("ModoArranque", modo, false);
                    GuardarAjuste("IniciarEn", modo, true);
                }
            };

            txtNombreGimnasio.Leave += (s, e) =>
            {
                if (!_cargando)
                    GuardarAjuste("NombreGimnasio", txtNombreGimnasio.Text.Trim());
            };

            chkActivarSonidos.CheckedChanged += (s, e) =>
            {
                if (!_cargando)
                    GuardarAjuste("ActivarSonidos", chkActivarSonidos.Checked);
            };

            chkActivarVoz.CheckedChanged += (s, e) =>
            {
                if (!_cargando)
                    GuardarAjuste("ActivarVoz", chkActivarVoz.Checked);
            };

            rbTeclado.CheckedChanged += (s, e) => ManejarCambioMetodoVerificacion("Teclado", rbTeclado, rbHuella);
            rbHuella.CheckedChanged += (s, e) => ManejarCambioMetodoVerificacion("Lector de huellas", rbHuella, rbTeclado);

            cbLimiteAcceso.SelectedIndexChanged += (s, e) =>
            {
                if (!_cargando && cbLimiteAcceso.SelectedItem != null)
                    GuardarAjuste("LimiteAccesoDiario", cbLimiteAcceso.SelectedItem.ToString());
            };

            this.Resize += (s, e) =>
            {
                if (!this.Visible || _cargando) return;
                AjustarAnchosCombosMitad();
                CentrarTodosLosModales();
            };
        }

        private void CambiarModoOscuro(bool oscuro, bool activo)
        {
            ActualizarEstilosBotonesSelector();
            if (_cargando || !activo) return;
            Properties.Settings.Default.ModoOscuro = oscuro;
            Properties.Settings.Default.Save();
            ActualizarTemaEnTiempoReal();
        }

        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show(
                "¿Deseas restablecer la apariencia y preferencias a sus valores predeterminados?\n\n(La configuración de licencia y respaldo de Telegram se conservarán).",
                "🔄 Restablecer Valores",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            _cargando = true;
            try
            {
                var cfg = Properties.Settings.Default;
                cfg.ModoOscuro = true;
                cfg.ColorEnfasis = TemaManager.ColorAString(Color.FromArgb(234, 88, 12));
                cfg.FuenteBase = "Segoe UI";
                cfg.TamanioFuente = "Normal";
                cfg.IniciarEn = "Pantalla Completa";
                cfg.MetodoVerificacion = "Teclado";
                cfg.Save();

                GuardarAjuste("ModoArranque", "Pantalla Completa", false);
                GuardarAjuste("IniciarEn", "Pantalla Completa", false);
                GuardarAjuste("NombreGimnasio", "CONTROL GYM", false);
                GuardarAjuste("ActivarSonidos", true, false);
                GuardarAjuste("ActivarVoz", true, false);
                GuardarAjuste("MetodoVerificacion", "Teclado", false);
                GuardarAjuste("LimiteAccesoDiario", "1 vez al día", true);

                CargarConfiguracionGuardada();

                int idxNaranja = _coloresEnfasis.FindIndex(c => c.Nombre == "Naranja");
                if (idxNaranja >= 0) cbEnfasis.SelectedIndex = idxNaranja;
            }
            finally
            {
                _cargando = false;
            }

            ActualizarTemaEnTiempoReal();
            MessageBox.Show("✅ Valores predeterminados restablecidos correctamente.", "Ajustes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Tema, Botones Selector, Combos y Responsividad

        public void ActualizarTemaEnTiempoReal()
        {
            TemaManager.ActualizarTodoElSistema();
            AplicarTemaLocal();
            AjustarAnchosCombosMitad();
            AcomodarControlesLogo();
            AjustarAnchoComboFrecuencia();
            CentrarModalTelegram();
        }

        private void AjustarAnchosCombosMitad()
        {
            int anchoApariencia = Math.Max(180, (tlpApariencia.ClientSize.Width / 2) - 16);
            if (cbEnfasis.Width != anchoApariencia) cbEnfasis.Width = anchoApariencia;
            if (cbFuente.Width != anchoApariencia) cbFuente.Width = anchoApariencia;
            if (cbTamanio.Width != anchoApariencia) cbTamanio.Width = anchoApariencia;
            if (cbIniciarEn.Width != anchoApariencia) cbIniciarEn.Width = anchoApariencia;

            int anchoSeguridad = Math.Max(180, (tlpSeguridad.ClientSize.Width / 2) - 16);
            if (cbLimiteAcceso.Width != anchoSeguridad) cbLimiteAcceso.Width = anchoSeguridad;
        }

        public void AplicarTemaLocal()
        {
            ActualizarEstilosBotonesSelector();

            bool oscuro = rbModoOscuro.Checked;
            Color fondoOverlay = Color.FromArgb(150, 0, 0, 0);
            Color fondoModal = oscuro ? Color.FromArgb(30, 32, 36) : Color.White;
            Color fondoCaja = oscuro ? Color.FromArgb(38, 41, 46) : Color.FromArgb(248, 250, 252);
            Color textoPrincipal = oscuro ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);

            pnlOverlayTelegram.BackColor = fondoOverlay;
            pnlModalTelegram.BackColor = fondoModal;
            pnlModalTelegram.ForeColor = textoPrincipal;
            pnlBotConfigurado.BackColor = fondoCaja;

            lblBotConfiguradoTitulo.ForeColor = ColorVerdeEstado;
            lblBotConfiguradoDetalle.ForeColor = ColorVerdeEstado;
            ActualizarColorEstadoBackup();

            pnlModalTutorialTg.BackColor = fondoModal;
            pnlModalTutorialTg.ForeColor = textoPrincipal;

            pnlOverlayLicencia.BackColor = fondoOverlay;
            pnlModalLicencia.BackColor = fondoModal;
            pnlModalLicencia.ForeColor = textoPrincipal;

            pnlOverlayRecorte.BackColor = fondoOverlay;
            pnlModalRecorte.BackColor = fondoModal;
            pnlModalRecorte.ForeColor = textoPrincipal;

            if (cbEnfasis.SelectedIndex >= 0)
                visorRecorte.ColorAcento = _coloresEnfasis[cbEnfasis.SelectedIndex].Color;
        }

        private void ActualizarColorEstadoBackup()
        {
            bool configurado = TryObtenerCredencialesTelegram(out _, out _);
            lblEstadoBackup.ForeColor = configurado ? ColorVerdeEstado : Color.FromArgb(251, 191, 36);
        }

        private void ActualizarEstilosBotonesSelector()
        {
            EstilizarBotonSelector(rbModoClaro);
            EstilizarBotonSelector(rbModoOscuro);
            EstilizarBotonSelector(rbTeclado);
            EstilizarBotonSelector(rbHuella);
        }

        private void EstilizarBotonSelector(RadioButton rb)
        {
            if (rb == null) return;

            rb.FlatStyle = FlatStyle.Flat;
            rb.Font = TemaManager.ObtenerFuenteEscalada(rb, 0f, FontStyle.Bold);
            rb.Cursor = Cursors.Hand;

            if (rb.Checked)
            {
                rb.BackColor = TemaManager.Acento;
                rb.ForeColor = Color.White;
                rb.FlatAppearance.CheckedBackColor = TemaManager.Acento;
                rb.FlatAppearance.MouseOverBackColor = TemaManager.AcentoHover;
                rb.FlatAppearance.BorderColor = TemaManager.Acento;
                rb.FlatAppearance.BorderSize = 1;
            }
            else
            {
                rb.BackColor = TemaManager.FondoElemento;
                rb.ForeColor = TemaManager.TextoPrincipal;
                rb.FlatAppearance.CheckedBackColor = TemaManager.Acento;
                rb.FlatAppearance.MouseOverBackColor = TemaManager.FondoSecundario;
                rb.FlatAppearance.BorderColor = TemaManager.EsModoOscuro
                    ? Color.FromArgb(70, 75, 82)
                    : Color.FromArgb(203, 213, 225);
                rb.FlatAppearance.BorderSize = 1;
            }
        }

        private void ComboBoxColor_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            var item = _coloresEnfasis[e.Index];

            Rectangle rectColor = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 5, 20, e.Bounds.Height - 10);
            using (Brush b = new SolidBrush(item.Color))
                e.Graphics.FillRectangle(b, rectColor);
            e.Graphics.DrawRectangle(Pens.Gray, rectColor);

            using (Brush textBrush = new SolidBrush(e.ForeColor))
                e.Graphics.DrawString(item.Nombre, e.Font, textBrush, e.Bounds.X + 36, e.Bounds.Y + 4);

            e.DrawFocusRectangle();
        }

        private void CentrarTodosLosModales()
        {
            if (pnlOverlayTelegram.Visible) CentrarModalTelegram();
            if (pnlOverlayLicencia.Visible) CentrarPanelEnPadre(pnlModalLicencia, pnlOverlayLicencia);
            if (pnlOverlayRecorte.Visible) CentrarPanelEnPadre(pnlModalRecorte, pnlOverlayRecorte);
        }

        private void CentrarModalTelegram()
        {
            pnlModalTelegram.PerformLayout();
            pnlModalTutorialTg.PerformLayout();
            CentrarPanelEnPadre(pnlModalTelegram, pnlOverlayTelegram);
            CentrarPanelEnPadre(pnlModalTutorialTg, pnlOverlayTelegram);
        }

        private void CentrarPanelEnPadre(Control panel, Control contenedor)
        {
            if (panel == null || contenedor == null) return;
            panel.Location = new Point(
                Math.Max(12, (contenedor.ClientSize.Width - panel.Width) / 2),
                Math.Max(12, (contenedor.ClientSize.Height - panel.Height) / 2));
        }

        #endregion

        #region Gestión y Recorte de Logo

        private string ObtenerNombreGimnasioActual() =>
            string.IsNullOrWhiteSpace(txtNombreGimnasio?.Text)
                ? ConfigGimnasio.Nombre
                : txtNombreGimnasio.Text.Trim();

        private void AcomodarControlesLogo()
        {
            if (pbLogoPreview == null || pbLogoPreview.IsDisposed) return;

            pbLogoPreview.BackColor = pnlLogoControles.BackColor;
            pbLogoPreview.Size = new Size(104, 40);
            int altoContenedor = pnlLogoControles.ClientSize.Height > 0 ? pnlLogoControles.ClientSize.Height : 76;
            pbLogoPreview.Location = new Point(8, Math.Max(4, (altoContenedor - pbLogoPreview.Height) / 2));

            btnSeleccionarLogo.AutoSize = true;
            btnSeleccionarLogo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSeleccionarLogo.MinimumSize = new Size(145, 38);

            btnQuitarLogo.AutoSize = true;
            btnQuitarLogo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnQuitarLogo.MinimumSize = new Size(90, 38);

            int centroY = pbLogoPreview.Top + (pbLogoPreview.Height / 2);
            btnSeleccionarLogo.Location = new Point(pbLogoPreview.Right + 12, centroY - (btnSeleccionarLogo.Height / 2));
            btnQuitarLogo.Location = new Point(btnSeleccionarLogo.Right + 10, centroY - (btnQuitarLogo.Height / 2));
        }

        private void CargarLogoPreview()
        {
            if (pbLogoPreview == null || pbLogoPreview.IsDisposed) return;

            Image anterior = pbLogoPreview.Image;
            pbLogoPreview.BackColor = pnlLogoControles.BackColor;
            pbLogoPreview.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogoPreview.Image = ConfigGimnasio.ObtenerLogo();
            _logoCargado = true;

            AcomodarControlesLogo();

            if (anterior != null && !ReferenceEquals(anterior, pbLogoPreview.Image))
                anterior.Dispose();
        }

        private void ConectarEventosLogo()
        {
            btnSeleccionarLogo.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Seleccionar Logo del Gimnasio";
                    ofd.Filter = "Imágenes (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                    if (ofd.ShowDialog() != DialogResult.OK) return;

                    using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                    using (var imgOriginal = Image.FromStream(fs))
                    {
                        visorRecorte?.CargarImagen(new Bitmap(imgOriginal));
                    }

                    pnlModalTutorialTg.Visible = false;
                    pnlOverlayRecorte.Visible = true;
                    pnlOverlayRecorte.BringToFront();
                    CentrarPanelEnPadre(pnlModalRecorte, pnlOverlayRecorte);
                }
            };

            btnAplicarRecorte.Click += (s, e) =>
            {
                if (visorRecorte == null)
                {
                    pnlOverlayRecorte.Visible = false;
                    return;
                }

                try
                {
                    using (Bitmap imgRecortada = visorRecorte.ObtenerImagenRecortada())
                    {
                        if (imgRecortada == null) return;

                        string carpeta = Path.Combine(Application.StartupPath, "Personalizacion");
                        Directory.CreateDirectory(carpeta);
                        string rutaTemporalRecorte = Path.Combine(carpeta, "_recorte_temp.png");

                        imgRecortada.Save(rutaTemporalRecorte, ImageFormat.Png);
                        ConfigGimnasio.GuardarDatos(ObtenerNombreGimnasioActual(), rutaTemporalRecorte, quitarLogo: false);

                        try { if (File.Exists(rutaTemporalRecorte)) File.Delete(rutaTemporalRecorte); }
                        catch { }
                    }

                    CargarLogoPreview();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"🚨 No se pudo aplicar el recorte del logo:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    pnlOverlayRecorte.Visible = false;
                }
            };

            btnCancelarRecorte.Click += (s, e) => pnlOverlayRecorte.Visible = false;

            btnQuitarLogo.Click += (s, e) =>
            {
                ConfigGimnasio.GuardarDatos(ObtenerNombreGimnasioActual(), null, quitarLogo: true);
                CargarLogoPreview();
            };
        }

        #endregion

        #region Respaldo en la Nube vía Telegram

        private void ConectarEventosTelegram()
        {
            btnConfigurarTelegram.Click += btnConfigurarTelegram_Click;
            btnTutorialTelegram.Click += (s, e) => { pnlModalTelegram.Visible = false; pnlModalTutorialTg.Visible = true; CentrarModalTelegram(); };
            btnVolverTutorialTg.Click += (s, e) => { pnlModalTutorialTg.Visible = false; pnlModalTelegram.Visible = true; CentrarModalTelegram(); };
            btnProbarTelegram.Click += btnProbarTelegram_Click;
            btnGuardarTelegram.Click += btnGuardarTelegram_Click;
            btnReconfigurarTelegram.Click += (s, e) => { _botVerificado = false; ActualizarVistaModalTelegram(false); };
            btnBorrarTelegram.Click += btnBorrarTelegram_Click;
            btnCerrarTelegram.Click += (s, e) => pnlOverlayTelegram.Visible = false;
            btnBackupAhora.Click += btnBackupAhora_Click;
        }

        private void btnConfigurarTelegram_Click(object sender, EventArgs e)
        {
            bool yaConfigurado = TryObtenerCredencialesTelegram(out string token, out string chatId);
            txtBotToken.Text = token;
            txtChatId.Text = chatId;
            chkBackupAutoTg.Checked = bool.Parse(ObtenerExtra("TelegramBackupAuto", "true"));
            CargarFrecuenciaTelegram();

            _botVerificado = yaConfigurado;
            pnlModalTutorialTg.Visible = false;
            pnlModalTelegram.Visible = true;
            ActualizarVistaModalTelegram(yaConfigurado);

            pnlOverlayTelegram.Visible = true;
            pnlOverlayTelegram.BringToFront();
            CentrarModalTelegram();
        }

        private async void btnProbarTelegram_Click(object sender, EventArgs e)
        {
            string token = txtBotToken.Text.Trim();
            string chatId = txtChatId.Text.Trim();

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
            {
                MessageBox.Show("⚠️ Ingresa el Token del Bot y el Chat ID antes de probar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnProbarTelegram.Enabled = false;
            string textoOriginal = btnProbarTelegram.Text;
            btnProbarTelegram.Text = "⏳ Enviando mensaje de prueba...";

            try
            {
                bool ok = await EnviarMensajeTelegramAsync(token, chatId,
                    "✅ *Control_Gym conectado correctamente.*\nEste chat recibirá las copias de seguridad de la base de datos.");

                _botVerificado = ok;
                if (ok)
                {
                    btnGuardarTelegram_Click(btnGuardarTelegram, EventArgs.Empty);
                    MessageBox.Show(
                        "✅ ¡Mensaje de prueba enviado con éxito!\n\nLa configuración del bot se guardó automáticamente.",
                        "Verificación y Guardado Exitosos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "❌ No se pudo enviar el mensaje.\nVerifica que el Token y el Chat ID sean correctos y que hayas presionado /start en tu bot.",
                        "Error de Conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnProbarTelegram.Text = textoOriginal;
                btnProbarTelegram.Enabled = true;
            }
        }

        private void btnGuardarTelegram_Click(object sender, EventArgs e)
        {
            string token = txtBotToken.Text.Trim();
            string chatId = txtChatId.Text.Trim();

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
            {
                MessageBox.Show("⚠️ Debes completar el Token y el Chat ID para guardar.", "Datos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_botVerificado)
            {
                var resp = MessageBox.Show(
                    "Aún no verificaste el bot con el mensaje de prueba.\n¿Deseas guardar de todas formas?",
                    "Bot sin verificar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (resp != DialogResult.Yes) return;
            }

            Properties.Settings.Default.TelegramBotToken = token;
            Properties.Settings.Default.TelegramChatId = chatId;
            Properties.Settings.Default.Save();

            GuardarExtra("TelegramBackupAuto", chkBackupAutoTg.Checked.ToString());
            GuardarExtra("TelegramFrecuencia", cbFrecuenciaTelegram.SelectedItem?.ToString() ?? "1 vez al día");

            ActualizarEstadoBackupEnTarjeta();
            ActualizarVistaModalTelegram(true);
        }

        private void btnBorrarTelegram_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show(
                "¿Seguro que deseas desvincular y borrar los datos del bot de Telegram?",
                "🗑️ Borrar Configuración de Bot",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r != DialogResult.Yes) return;

            Properties.Settings.Default.TelegramBotToken = "";
            Properties.Settings.Default.TelegramChatId = "";
            Properties.Settings.Default.UltimoBackupTelegram = "";
            Properties.Settings.Default.Save();

            GuardarExtra("TelegramBackupAuto", "false");
            txtBotToken.Text = "";
            txtChatId.Text = "";
            chkBackupAutoTg.Checked = false;
            _botVerificado = false;

            ActualizarEstadoBackupEnTarjeta();
            ActualizarVistaModalTelegram(false);
        }

        private async void btnBackupAhora_Click(object sender, EventArgs e)
        {
            if (!TryObtenerCredencialesTelegram(out string token, out string chatId))
            {
                MessageBox.Show("⚠️ Primero configura tu bot de Telegram antes de realizar un respaldo.", "Bot no configurado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnBackupAhora.Enabled = false;
            string textoOrig = btnBackupAhora.Text;
            btnBackupAhora.Text = "⏳ Respaldando...";

            try
            {
                string fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                bool enviado = await EnviarMensajeTelegramAsync(token, chatId,
                    $"📦 *Respaldo Manual — Control_Gym*\n📅 Fecha: {fecha}");

                if (enviado)
                {
                    Properties.Settings.Default.UltimoBackupTelegram = fecha;
                    Properties.Settings.Default.Save();
                    ActualizarEstadoBackupEnTarjeta();
                    MessageBox.Show("✅ Respaldo enviado correctamente a Telegram.", "Respaldo Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("❌ No se pudo enviar el respaldo a Telegram. Revisa tu conexión a internet.", "Error de Envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnBackupAhora.Text = textoOrig;
                btnBackupAhora.Enabled = true;
            }
        }

        private void InicializarEventosFrecuenciaTelegram()
        {
            chkBackupAutoTg.CheckedChanged += (s, e) =>
            {
                cbFrecuenciaTelegram.Enabled = true;
                GuardarPreferenciaFrecuenciaSiConfigurado();
            };

            cbFrecuenciaTelegram.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando) return;
                if (!chkBackupAutoTg.Checked) chkBackupAutoTg.Checked = true;
                GuardarPreferenciaFrecuenciaSiConfigurado();
            };
        }

        private void CargarFrecuenciaTelegram()
        {
            SeleccionarItemCombo(cbFrecuenciaTelegram, ObtenerExtra("TelegramFrecuencia", "1 vez al día"), 0);
            cbFrecuenciaTelegram.Enabled = true;
            AjustarAnchoComboFrecuencia();
        }

        private void GuardarPreferenciaFrecuenciaSiConfigurado()
        {
            if (_cargando || cbFrecuenciaTelegram.SelectedItem == null || !TryObtenerCredencialesTelegram(out _, out _))
                return;

            GuardarExtra("TelegramBackupAuto", chkBackupAutoTg.Checked.ToString());
            GuardarExtra("TelegramFrecuencia", cbFrecuenciaTelegram.SelectedItem.ToString());
            ActualizarEstadoBackupEnTarjeta();

            if (pnlBotConfigurado.Visible)
                ActualizarVistaModalTelegram(true);
        }

        private void AjustarAnchoComboFrecuencia()
        {
            int anchoTexto = TextRenderer.MeasureText("1 vez a la semana", cbFrecuenciaTelegram.Font).Width;
            int anchoObjetivo = anchoTexto + 42;
            if (cbFrecuenciaTelegram.Width != anchoObjetivo)
                cbFrecuenciaTelegram.Width = anchoObjetivo;
        }

        private void ActualizarVistaModalTelegram(bool configurado)
        {
            lblBotToken.Visible = !configurado;
            txtBotToken.Visible = !configurado;
            lblChatId.Visible = !configurado;
            txtChatId.Visible = !configurado;
            btnProbarTelegram.Visible = !configurado;
            btnGuardarTelegram.Visible = !configurado;

            pnlBotConfigurado.Visible = configurado;
            btnReconfigurarTelegram.Visible = configurado;
            btnBorrarTelegram.Visible = configurado;

            lblBotConfiguradoTitulo.ForeColor = ColorVerdeEstado;
            lblBotConfiguradoDetalle.ForeColor = ColorVerdeEstado;

            if (configurado)
            {
                string chatId = Properties.Settings.Default.TelegramChatId?.Trim() ?? "";
                string ultimo = Properties.Settings.Default.UltimoBackupTelegram;
                string textoUltimo = string.IsNullOrWhiteSpace(ultimo) ? "Aún no se realizó ningún envío" : ultimo;
                string freqElegida = cbFrecuenciaTelegram.SelectedItem?.ToString() ?? ObtenerExtra("TelegramFrecuencia", "1 vez al día");
                string textoFreq = chkBackupAutoTg.Checked ? $"Activado ({freqElegida})" : "Desactivado";

                lblBotConfiguradoDetalle.Text =
                    $"• Chat ID: {chatId}\r\n" +
                    $"• Frecuencia automática: {textoFreq}\r\n" +
                    $"• Último respaldo: {textoUltimo}";
            }

            pnlModalTelegram.PerformLayout();
            CentrarModalTelegram();
        }

        private void ActualizarEstadoBackupEnTarjeta()
        {
            if (!TryObtenerCredencialesTelegram(out _, out _))
            {
                lblEstadoBackup.ForeColor = Color.FromArgb(251, 191, 36);
                lblEstadoBackup.Text = "Estado: Sin configurar";
                btnBackupAhora.Enabled = false;
                return;
            }

            btnBackupAhora.Enabled = true;
            lblEstadoBackup.ForeColor = ColorVerdeEstado;

            string ultimo = Properties.Settings.Default.UltimoBackupTelegram;
            bool autoActivo = bool.Parse(ObtenerExtra("TelegramBackupAuto", "true"));
            string freq = autoActivo ? $"Auto: {ObtenerExtra("TelegramFrecuencia", "1 vez al día")}" : "Manual";

            lblEstadoBackup.Text = string.IsNullOrWhiteSpace(ultimo)
                ? $"Estado: Bot activo ({freq}) — Sin envíos aún"
                : $"Estado: Bot activo ({freq}) — Último: {ultimo}";
        }

        private async Task<bool> EnviarMensajeTelegramAsync(string token, string chatId, string mensaje)
        {
            try
            {
                string url = $"https://api.telegram.org/bot{token}/sendMessage";
                var payload = new Dictionary<string, string>
                {
                    { "chat_id", chatId },
                    { "text", mensaje },
                    { "parse_mode", "Markdown" }
                };

                using (var content = new FormUrlEncodedContent(payload))
                {
                    var response = await _httpClient.PostAsync(url, content);
                    return response.IsSuccessStatusCode;
                }
            }
            catch { return false; }
        }

        public static bool DebeEjecutarBackupAutomatico()
        {
            if (!bool.Parse(ObtenerExtra("TelegramBackupAuto", "true")))
                return false;

            string ultimoStr = Properties.Settings.Default.UltimoBackupTelegram;
            if (string.IsNullOrWhiteSpace(ultimoStr) || !DateTime.TryParse(ultimoStr, out DateTime fechaUltimo))
                return true;

            string frecuencia = ObtenerExtra("TelegramFrecuencia", "1 vez al día");
            DateTime ahora = DateTime.Now;

            switch (frecuencia)
            {
                case "1 vez a la semana": return (ahora - fechaUltimo).TotalDays >= 7;
                case "1 vez al mes": return fechaUltimo.AddMonths(1) <= ahora;
                default: return (ahora - fechaUltimo).TotalDays >= 1;
            }
        }

        #endregion

        #region Modal de Licencia

        private string _dniTitularLicencia;

        private void btnVerEstadoLicencia_Click(object sender, EventArgs e)
        {
            txtHwidModal.Text = LicenciaManager.ObtenerHardwareIdEquipo();
            CargarDatosLicenciaEnModal();

            pnlOverlayLicencia.Visible = true;
            pnlOverlayLicencia.BringToFront();
            CentrarPanelEnPadre(pnlModalLicencia, pnlOverlayLicencia);
        }

        private void CargarDatosLicenciaEnModal()
        {
            var repo = new LoginRepositorio();
            string dniConsulta = SesionUsuario.Dni;
            DataRow filaLicencia = !string.IsNullOrWhiteSpace(dniConsulta)
                ? repo.ObtenerLicencia(dniConsulta)
                : null;

            if (filaLicencia == null)
            {
                DataRow adminInicial = repo.ObtenerAdministradorInicial();
                if (adminInicial != null && adminInicial["dni"] != DBNull.Value)
                {
                    dniConsulta = adminInicial["dni"].ToString();
                    filaLicencia = repo.ObtenerLicencia(dniConsulta);
                }
            }

            _dniTitularLicencia = dniConsulta;

            if (filaLicencia == null)
            {
                MostrarLicenciaInvalida("Sin licencia registrada en la base de datos");
                return;
            }

            string claveGuardada = filaLicencia["ClaveLicencia"]?.ToString()?.Trim() ?? string.Empty;
            string planBD = filaLicencia["PlanNombre"]?.ToString();
            DateTime? fechaExpBD = filaLicencia["FechaExpiracion"] != DBNull.Value
                ? Convert.ToDateTime(filaLicencia["FechaExpiracion"])
                : (DateTime?)null;
            DateTime? ultimaCaja = filaLicencia["UltimaCaja"] != DBNull.Value
                ? Convert.ToDateTime(filaLicencia["UltimaCaja"])
                : (DateTime?)null;

            DatosLicencia datos = LicenciaManager.ValidarClaveLicencia(
                claveGuardada,
                ultimaActividadRegistradaBD: ultimaCaja,
                fechaExpiracionBD: fechaExpBD,
                planBD: planBD);

            if (datos != null && datos.EsValida)
            {
                int diasRestantes = Math.Max(0, (datos.FechaExpiracion.Date - DateTime.Today).Days);

                lblEstadoLicModal.Text = "✅ Estado: Licencia Activa";
                lblEstadoLicModal.ForeColor = ColorVerdeEstado;
                lblPlanModal.Text = $"📦 Plan: {datos.Plan}";
                lblVencimientoModal.Text = $"📅 Vencimiento: {datos.FechaExpiracion:dd/MM/yyyy}";
                lblDiasRestantesModal.Text = $"⏳ Días restantes: {diasRestantes} {(diasRestantes == 1 ? "día" : "días")}";
                lblDiasRestantesModal.ForeColor = diasRestantes <= 5
                    ? Color.FromArgb(251, 191, 36)
                    : TemaManager.TextoPrincipal;
            }
            else
            {
                string motivo = datos?.MensajeError ?? "Licencia vencida o inválida para este equipo";
                MostrarLicenciaInvalida(motivo);
            }
        }

        private void MostrarLicenciaInvalida(string motivo)
        {
            lblEstadoLicModal.Text = $"❌ Estado: {motivo}";
            lblEstadoLicModal.ForeColor = Color.FromArgb(239, 68, 68);
            lblPlanModal.Text = "📦 Plan: --";
            lblVencimientoModal.Text = "📅 Vencimiento: --/--/----";
            lblDiasRestantesModal.Text = "⏳ Días restantes: 0 días";
            lblDiasRestantesModal.ForeColor = Color.FromArgb(239, 68, 68);
        }

        private void btnCopiarHwidModal_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHwidModal.Text))
            {
                Clipboard.SetText(txtHwidModal.Text);
                MessageBox.Show("📋 ID del equipo copiado al portapapeles.", "Licencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnActivarLicenciaModal_Click(object sender, EventArgs e)
        {
            string clave = txtNuevaClaveModal.Text.Trim();
            if (string.IsNullOrWhiteSpace(clave) || !clave.StartsWith("CGYM-", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("⚠️ Ingresa una clave de licencia válida con formato CGYM-...", "Clave Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatosLicencia datosLic = LicenciaManager.ValidarClaveLicencia(clave);
            if (datosLic == null || !datosLic.EsValida)
            {
                MessageBox.Show($"❌ {datosLic?.MensajeError ?? "La clave ingresada no es válida para este equipo."}", "Licencia Inválida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string dniDestino = !string.IsNullOrWhiteSpace(_dniTitularLicencia)
                ? _dniTitularLicencia
                : SesionUsuario.Dni;

            if (string.IsNullOrWhiteSpace(dniDestino))
            {
                MessageBox.Show("⚠️ No se pudo identificar el usuario activo para vincular la licencia.", "Sesión no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool renovada = new LoginRepositorio().RenovarClaveLicencia(dniDestino, clave, datosLic);
            if (!renovada)
            {
                MessageBox.Show("❌ No se pudo guardar la nueva licencia en la base de datos.", "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtNuevaClaveModal.Clear();
            CargarDatosLicenciaEnModal();

            MessageBox.Show(
                $"✅ Licencia renovada correctamente.\n\n• Plan: {datosLic.Plan}\n• Válida hasta: {datosLic.FechaExpiracion:dd/MM/yyyy}",
                "Licencia Activada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCerrarModalLic_Click(object sender, EventArgs e) => pnlOverlayLicencia.Visible = false;

        #endregion

        private void ManejarCambioMetodoVerificacion(string nuevoMetodo, RadioButton botonActivo, RadioButton botonAnterior)
        {
            ActualizarEstilosBotonesSelector();

            if (_cargando || _cambiandoMetodoVerificacion || !botonActivo.Checked) return;

            string valorActual = LeerAjuste("MetodoVerificacion", "Lector de huellas");
            if (string.Equals(valorActual, nuevoMetodo, StringComparison.OrdinalIgnoreCase)) return;

            var respuesta = MessageBox.Show(
                $"Cambiar el método de verificación por defecto a \"{nuevoMetodo}\" requiere reiniciar la aplicación para aplicarse correctamente.\n\n¿Deseas reiniciar ahora?",
                "🔄 Reinicio Requerido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
            {
                _cambiandoMetodoVerificacion = true;
                try
                {
                    botonAnterior.Checked = true;
                    botonActivo.Checked = false;
                    ActualizarEstilosBotonesSelector();
                }
                finally { _cambiandoMetodoVerificacion = false; }
                return;
            }

            GuardarAjuste("MetodoVerificacion", nuevoMetodo);
            Application.Restart();
        }
    }
}