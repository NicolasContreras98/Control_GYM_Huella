using Control_Gym.Capa_de_datos;
using Control_Gym.ClasesAuxiliares;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmLogin : Form
    {
        /* ===================================================== */
        /* 1) 🏗️ CAMPOS / CONSTRUCTOR Y EVENTOS HIJOS          */
        /* ===================================================== */

        private readonly LoginRepositorio accesoRepo = new LoginRepositorio();
        private Panel _cardSeleccionada = null;
        private bool _autenticando = false;

        // Variables de estado para recuperación de contraseña
        private string _codigoGenerado = "";
        private string _dniRecuperacion = string.Empty;
        private string _emailRecuperacion = "";
        private DateTime _expiracionCodigo = DateTime.MinValue;

        public FrmLogin()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);
            txtCodigoVerificacion.KeyPress += MetodosReutilizables.SoloNumeros_KeyPress;

            this.Text = ConfigGimnasio.Nombre;
            CargarLogo();

            TemaManager.CargarTema();
            AplicarTema();
            ConfigurarHoverLabels();
            ConfigurarScrollHorizontalCarrusel();
            CargarCarruselPerfiles();
        }

        private void CargarLogo()
        {
            ConfigGimnasio.CargarLogo(
                roundedPictureBox1,
                anchoMax: 120,
                altoMax: 45,
                centrarHorizontal: false,
                posX: 24,
                posY: 4,
                escucharCambios: true
            );
        }

        /* ===================================================== */
        /* 2) 🎨 DISEÑO Y TEMATIZACIÓN                           */
        /* ===================================================== */

        private void AplicarTema()
        {
            TemaManager.CargarTema();
            TemaManager.AplicarTemaGlobal(this);

            this.BackColor = TemaManager.FondoPrincipal;
            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            pnlCarruselContenedor.BackColor = TemaManager.FondoSecundario;
            flpCarruselPerfiles.BackColor = TemaManager.FondoSecundario;
            pnlDatosIngreso.BackColor = TemaManager.FondoSecundario;

            Color textoPrincipal = TemaManager.TextoPrincipal;
            Color textoSecundario = TemaManager.TextoSecundario;

            lblMinimizar.ForeColor = textoPrincipal;
            lblCerrar.ForeColor = textoSecundario;
            lblTituloCarrusel.ForeColor = textoPrincipal;
            label1.ForeColor = textoPrincipal;

            lblEmail.ForeColor = textoPrincipal;
            lblContraseña.ForeColor = textoPrincipal;
            txtEmail.ForeColor = textoPrincipal;
            txtContraseña.ForeColor = textoPrincipal;

            lblEmail.Font = TemaManager.ObtenerFuenteEscalada(lblEmail, 1f, FontStyle.Bold);
            lblContraseña.Font = TemaManager.ObtenerFuenteEscalada(lblContraseña, 1f, FontStyle.Bold);

            txtEmail.Font = TemaManager.ObtenerFuenteEscalada(txtEmail, 1f, FontStyle.Bold);
            txtEmail.BackColor = TemaManager.FondoElemento;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;

            txtContraseña.Font = TemaManager.ObtenerFuenteEscalada(txtContraseña, 1f, FontStyle.Bold);
            txtContraseña.BackColor = TemaManager.FondoElemento;
            txtContraseña.BorderStyle = BorderStyle.FixedSingle;

            lblOlvideContrasena.ForeColor = TemaManager.Acento;
            lblOlvideContrasena.Font = TemaManager.ObtenerFuenteEscalada(lblOlvideContrasena, 0f, FontStyle.Bold);

            btnIniciarSesion.BackColor = TemaManager.Acento;
            btnIniciarSesion.ForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
            btnIniciarSesion.FlatStyle = FlatStyle.Flat;
            btnIniciarSesion.FlatAppearance.BorderSize = 0;
            btnIniciarSesion.FlatAppearance.MouseOverBackColor = TemaManager.AcentoHover;
            btnIniciarSesion.Font = TemaManager.ObtenerFuenteEscalada(btnIniciarSesion, 2f, FontStyle.Bold);

            pnlOverlayRecuperar.BackColor = TemaManager.FondoPrincipal;
            pnlModalRecuperar.BackColor = TemaManager.FondoSecundario;
            lblTituloRecuperar.ForeColor = textoPrincipal;
            lblSubtituloRecuperar.ForeColor = textoSecundario;
            lblCerrarModalRec.ForeColor = textoSecundario;

            lblDatoRec.ForeColor = textoPrincipal;
            txtDatoRecuperacion.BackColor = TemaManager.FondoElemento;
            txtDatoRecuperacion.ForeColor = textoPrincipal;
            txtDatoRecuperacion.BorderStyle = BorderStyle.FixedSingle;
            txtDatoRecuperacion.Font = TemaManager.ObtenerFuenteEscalada(txtDatoRecuperacion, 0f);

            btnEnviarCodigo.BackColor = TemaManager.Acento;
            btnEnviarCodigo.ForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
            btnEnviarCodigo.FlatAppearance.MouseOverBackColor = TemaManager.AcentoHover;
            btnEnviarCodigo.Font = TemaManager.ObtenerFuenteEscalada(btnEnviarCodigo, 0.5f, FontStyle.Bold);

            lblCodigoRec.ForeColor = textoPrincipal;
            txtCodigoVerificacion.BackColor = TemaManager.FondoElemento;
            txtCodigoVerificacion.ForeColor = textoPrincipal;
            txtCodigoVerificacion.BorderStyle = BorderStyle.FixedSingle;

            lblNuevaPass.ForeColor = textoPrincipal;
            txtNuevaPass.BackColor = TemaManager.FondoElemento;
            txtNuevaPass.ForeColor = textoPrincipal;
            txtNuevaPass.BorderStyle = BorderStyle.FixedSingle;

            lblConfirmarPass.ForeColor = textoPrincipal;
            txtConfirmarPass.BackColor = TemaManager.FondoElemento;
            txtConfirmarPass.ForeColor = textoPrincipal;
            txtConfirmarPass.BorderStyle = BorderStyle.FixedSingle;

            CompatibilidadUI.SanitizarControlesRecursivo(this);
        }

        private void ConfigurarHoverLabels()
        {
            lblMinimizar.MouseEnter -= LblMinimizar_MouseEnter;
            lblMinimizar.MouseLeave -= LblMinimizar_MouseLeave;
            lblMinimizar.MouseEnter += LblMinimizar_MouseEnter;
            lblMinimizar.MouseLeave += LblMinimizar_MouseLeave;

            lblCerrar.MouseEnter -= LblCerrar_MouseEnter;
            lblCerrar.MouseLeave -= LblCerrar_MouseLeave;
            lblCerrar.MouseEnter += LblCerrar_MouseEnter;
            lblCerrar.MouseLeave += LblCerrar_MouseLeave;

            lblCerrarModalRec.MouseEnter -= LblCerrarModalRec_MouseEnter;
            lblCerrarModalRec.MouseLeave -= LblCerrarModalRec_MouseLeave;
            lblCerrarModalRec.MouseEnter += LblCerrarModalRec_MouseEnter;
            lblCerrarModalRec.MouseLeave += LblCerrarModalRec_MouseLeave;
        }

        private void LblMinimizar_MouseEnter(object sender, EventArgs e) =>
            lblMinimizar.BackColor = Color.FromArgb(40, Color.White);

        private void LblMinimizar_MouseLeave(object sender, EventArgs e) =>
            lblMinimizar.BackColor = Color.Transparent;

        private void LblCerrar_MouseEnter(object sender, EventArgs e)
        {
            lblCerrar.BackColor = Color.FromArgb(220, 53, 69);
            lblCerrar.ForeColor = Color.White;
        }

        private void LblCerrar_MouseLeave(object sender, EventArgs e)
        {
            lblCerrar.BackColor = Color.Transparent;
            lblCerrar.ForeColor = TemaManager.TextoSecundario;
        }

        private void LblCerrarModalRec_MouseEnter(object sender, EventArgs e)
        {
            lblCerrarModalRec.BackColor = Color.FromArgb(220, 53, 69);
            lblCerrarModalRec.ForeColor = Color.White;
        }

        private void LblCerrarModalRec_MouseLeave(object sender, EventArgs e)
        {
            lblCerrarModalRec.BackColor = Color.Transparent;
            lblCerrarModalRec.ForeColor = TemaManager.TextoSecundario;
        }   

        /* ===================================================== */
        /* 3) 🎠 CARRUSEL DE ACCESO RÁPIDO (ESTILO FACEBOOK)     */
        /* ===================================================== */

        private void ConfigurarScrollHorizontalCarrusel()
        {
            flpCarruselPerfiles.MouseWheel += (s, e) =>
            {
                if (flpCarruselPerfiles.HorizontalScroll.Visible)
                {
                    int nuevoValor = flpCarruselPerfiles.HorizontalScroll.Value - e.Delta;
                    nuevoValor = Math.Max(flpCarruselPerfiles.HorizontalScroll.Minimum,
                                 Math.Min(flpCarruselPerfiles.HorizontalScroll.Maximum, nuevoValor));
                    flpCarruselPerfiles.HorizontalScroll.Value = nuevoValor;
                    flpCarruselPerfiles.PerformLayout();
                }
            };
        }

        private void CargarCarruselPerfiles()
        {
            flpCarruselPerfiles.Controls.Clear();
            _cardSeleccionada = null;

            try
            {
                DataTable dtPerfiles = accesoRepo.ObtenerPerfilesActivosCarrusel();
                if (dtPerfiles == null || dtPerfiles.Rows.Count == 0)
                {
                    pnlCarruselContenedor.Visible = false;
                    return;
                }

                foreach (DataRow row in dtPerfiles.Rows)
                {
                    string dni = row["dni"]?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
                    string nombre = row["nombre"]?.ToString() ?? "";
                    string apellido = row["apellido"]?.ToString() ?? "";
                    string email = row["email"]?.ToString()?.Trim() ?? "";
                    string rol = row["perfil"]?.ToString() ?? "";
                    byte[] foto = row["foto"] != DBNull.Value ? (byte[])row["foto"] : null;

                    Panel card = CrearCardPerfil(dni, nombre, apellido, email, rol, foto);
                    flpCarruselPerfiles.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar los perfiles de acceso rápido:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CrearCardPerfil(string dni, string nombre, string apellido, string email, string rol, byte[] fotoBytes)
        {
            Panel card = new Panel
            {
                Width = 148,
                Height = 162,
                BackColor = TemaManager.FondoElemento,
                Margin = new Padding(6, 4, 6, 4),
                Cursor = Cursors.Hand
            };

            bool mouseEncima = false;

            Action actualizarEstilo = () =>
            {
                bool seleccionada = (_cardSeleccionada == card);

                if (seleccionada)
                    card.BackColor = TemaManager.MezclarColores(TemaManager.FondoElemento, TemaManager.Acento, 0.16f);
                else if (mouseEncima)
                    card.BackColor = TemaManager.MezclarColores(TemaManager.FondoElemento, TemaManager.Acento, 0.10f);
                else
                    card.BackColor = TemaManager.FondoElemento;

                card.Invalidate();
            };

            card.Tag = new Tuple<string, string, Action>(dni, email, actualizarEstilo);

            card.Paint += (s, e) =>
            {
                bool seleccionada = (_cardSeleccionada == card);
                Color colorBorde = seleccionada
                    ? TemaManager.Acento
                    : TemaManager.MezclarColores(TemaManager.FondoElemento, TemaManager.TextoSecundario, 0.25f);
                int grosor = seleccionada ? 2 : 1;

                using (Pen pen = new Pen(colorBorde, grosor))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            PictureBox picAvatar = new PictureBox
            {
                Width = 76,
                Height = 76,
                Location = new Point((card.Width - 76) / 2, 14),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = GenerarAvatarCircular(nombre, apellido, fotoBytes),
                Cursor = Cursors.Hand
            };

            Label lblNombre = new Label
            {
                Text = $"{nombre}\n{apellido}",
                Font = TemaManager.ObtenerFuenteEscalada(flpCarruselPerfiles, 0.5f, FontStyle.Bold),
                ForeColor = TemaManager.TextoPrincipal,
                BackColor = Color.Transparent,
                Location = new Point(6, 95),
                Size = new Size(card.Width - 12, 38),
                TextAlign = ContentAlignment.TopCenter,
                Cursor = Cursors.Hand
            };

            Label lblRol = new Label
            {
                Text = rol.ToUpper(),
                Font = TemaManager.ObtenerFuenteEscalada(flpCarruselPerfiles, -1.5f, FontStyle.Bold),
                ForeColor = TemaManager.Acento,
                BackColor = Color.Transparent,
                Location = new Point(6, 136),
                Size = new Size(card.Width - 12, 18),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            card.Controls.Add(picAvatar);
            card.Controls.Add(lblNombre);
            card.Controls.Add(lblRol);

            Action seleccionarCard = () =>
            {
                Panel anterior = _cardSeleccionada;
                _cardSeleccionada = card;

                if (anterior != null && anterior != card && anterior.Tag is Tuple<string, string, Action> datosAnterior)
                {
                    datosAnterior.Item3.Invoke();
                }

                actualizarEstilo();

                txtEmail.Text = email;
                txtContraseña.Clear();

                if (string.IsNullOrWhiteSpace(email))
                    txtEmail.Focus();
                else
                    txtContraseña.Focus();
            };

            EventHandler onEnter = (s, e) =>
            {
                if (!mouseEncima)
                {
                    mouseEncima = true;
                    actualizarEstilo();
                }
            };

            EventHandler onLeave = (s, e) =>
            {
                if (!card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                {
                    mouseEncima = false;
                    actualizarEstilo();
                }
            };

            foreach (Control ctrl in new Control[] { card, picAvatar, lblNombre, lblRol })
            {
                ctrl.Click += (s, e) => seleccionarCard();
                ctrl.MouseEnter += onEnter;
                ctrl.MouseLeave += onLeave;
            }

            return card;
        }

        private Bitmap GenerarAvatarCircular(string nombre, string apellido, byte[] fotoBytes)
        {
            int size = 76;
            Bitmap bmp = new Bitmap(size, size);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(1, 1, size - 3, size - 3);
                    g.SetClip(path);

                    if (fotoBytes != null && fotoBytes.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(fotoBytes))
                        using (Image imgOriginal = Image.FromStream(ms))
                        {
                            g.DrawImage(imgOriginal, 0, 0, size, size);
                        }
                    }
                    else
                    {
                        using (Brush brushFondo = new SolidBrush(TemaManager.Acento))
                        {
                            g.FillEllipse(brushFondo, 0, 0, size, size);
                        }

                        string iniciales = "";
                        if (!string.IsNullOrEmpty(nombre)) iniciales += nombre[0].ToString().ToUpper();
                        if (!string.IsNullOrEmpty(apellido)) iniciales += apellido[0].ToString().ToUpper();

                        float tamanoIniciales = Math.Max(14f, TemaManager.ObtenerFuente("Bold", 11f).Size);
                        string familiaFuente = TemaManager.ObtenerFamiliaFuente();

                        using (Font font = new Font(familiaFuente, tamanoIniciales, FontStyle.Bold))
                        using (Brush brushTexto = new SolidBrush(TemaManager.ColorTextoContraste(TemaManager.Acento)))
                        {
                            SizeF textSize = g.MeasureString(iniciales, font);
                            g.DrawString(
                                iniciales,
                                font,
                                brushTexto,
                                (size - textSize.Width) / 2,
                                (size - textSize.Height) / 2
                            );
                        }
                    }
                }
            }

            return bmp;
        }

        /* ===================================================== */
        /* 4) 🔑 RECUPERACIÓN DE CONTRASEÑA POR CORREO           */
        /* ===================================================== */

        private void lblOlvideContrasena_Click(object sender, EventArgs e)
        {
            _codigoGenerado = "";
            _dniRecuperacion = string.Empty;
            _emailRecuperacion = "";

            txtDatoRecuperacion.AutoCompleteMode = AutoCompleteMode.None;
            txtDatoRecuperacion.AutoCompleteSource = AutoCompleteSource.None;
            txtDatoRecuperacion.Clear();

            txtCodigoVerificacion.Clear();
            txtNuevaPass.Clear();
            txtConfirmarPass.Clear();

            lblDatoRec.Text = "📧 Correo Electrónico:";
            lblSubtituloRecuperar.Text = "Ingresa el correo registrado en tu perfil. ⚠️ El código de verificación suele llegar directo a la carpeta de Spam o Correo no deseado.";

            pnlPaso1.Visible = true;
            pnlPaso2.Visible = false;

            pnlOverlayRecuperar.Visible = true;
            pnlOverlayRecuperar.BringToFront();
            txtDatoRecuperacion.Focus();
        }

        private void lblCerrarModalRec_Click(object sender, EventArgs e)
        {
            pnlOverlayRecuperar.Visible = false;
            txtContraseña.Focus();
        }

        private async void btnEnviarCodigo_Click(object sender, EventArgs e)
        {
            string emailIngresado = txtDatoRecuperacion.Text.Trim();

            if (string.IsNullOrWhiteSpace(emailIngresado) || !emailIngresado.Contains("@") || !emailIngresado.Contains("."))
            {
                MessageBox.Show("⚠️ Por favor, ingrese una dirección de correo electrónico válida.", "Correo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDatoRecuperacion.Focus();
                return;
            }

            DataRow perfil = accesoRepo.BuscarPerfilParaRecuperacion(emailIngresado);
            if (perfil == null)
            {
                MessageBox.Show("❌ No se encontró ningún empleado activo registrado con ese correo electrónico.", "Correo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDatoRecuperacion.Focus();
                return;
            }

            string emailDestino = perfil["email"]?.ToString() ?? "";
            _dniRecuperacion = perfil["dni"]?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;
            _emailRecuperacion = emailDestino.Trim();
            string nombreCompleto = $"{perfil["nombre"]} {perfil["apellido"]}".Trim();

            Random rnd = new Random();
            _codigoGenerado = rnd.Next(100000, 999999).ToString();
            _expiracionCodigo = DateTime.Now.AddMinutes(10);

            try
            {
                btnEnviarCodigo.Enabled = false;
                btnEnviarCodigo.Text = "⏳ Enviando código...";
                Cursor = Cursors.WaitCursor;

                await ServicioCorreo.EnviarCodigoRecuperacionAsync(emailDestino, nombreCompleto, _codigoGenerado);

                string[] partes = emailDestino.Split('@');
                string usuarioEnmascarado = partes[0].Length > 3 ? partes[0].Substring(0, 3) + "***" : "***";

                lblInfoCorreoEnviado.Text = $"✅ Código enviado a {usuarioEnmascarado}@{partes[1]}\n⚠️ IMPORTANTE: Revisa tu carpeta de SPAM o Correo no deseado.";
                lblSubtituloRecuperar.Text = "Si no lo ves en Principal, abre la carpeta Spam, copia el código de 6 dígitos y define tu nueva contraseña.";

                pnlPaso1.Visible = false;
                pnlPaso2.Visible = true;
                txtCodigoVerificacion.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 No se pudo enviar el correo electrónico:\n{ex.Message}\n\nVerifique la conexión a internet y la configuración SMTP en ServicioCorreo.cs.", "Error de Envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEnviarCodigo.Enabled = true;
                btnEnviarCodigo.Text = "📨 Enviar Código al Correo";
                Cursor = Cursors.Default;
            }
        }

        private void btnRestablecerPass_Click(object sender, EventArgs e)
        {
            string codigoIngresado = txtCodigoVerificacion.Text.Trim();
            string nuevaPass = txtNuevaPass.Text.Trim();
            string confirmarPass = txtConfirmarPass.Text.Trim();

            if (DateTime.Now > _expiracionCodigo)
            {
                MessageBox.Show("⌛ El código de verificación ha expirado. Solicite uno nuevo.", "Código Expirado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                pnlPaso2.Visible = false;
                pnlPaso1.Visible = true;
                return;
            }

            if (codigoIngresado != _codigoGenerado)
            {
                MessageBox.Show("❌ El código ingresado no es correcto. Verifique su correo e intente nuevamente.", "Código Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtCodigoVerificacion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(nuevaPass) || nuevaPass.Length < 4)
            {
                MessageBox.Show("⚠️ La nueva contraseña debe tener al menos 4 caracteres.", "Contraseña Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNuevaPass.Focus();
                return;
            }

            if (nuevaPass != confirmarPass)
            {
                MessageBox.Show("⚠️ Las contraseñas ingresadas no coinciden.", "Error de Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarPass.Focus();
                return;
            }

            if (accesoRepo.ActualizarContrasena(_dniRecuperacion, nuevaPass))
            {
                MessageBox.Show("✨ ¡Contraseña restablecida con éxito! Ya puedes iniciar sesión con tu nueva clave.", "Contraseña Actualizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlOverlayRecuperar.Visible = false;
                txtEmail.Text = _emailRecuperacion;
                txtContraseña.Clear();
                txtContraseña.Focus();
            }
            else
            {
                MessageBox.Show("🚨 Ocurrió un error al guardar la nueva contraseña en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /* ===================================================== */
        /* 5) 🔐 LÓGICA DE LOGIN Y VALIDACIÓN                    */
        /* ===================================================== */

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            if (_autenticando) return;

            string emailIngresado = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(emailIngresado) || string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("⚠️ Debe completar el correo electrónico y la contraseña.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                if (string.IsNullOrWhiteSpace(emailIngresado)) txtEmail.Focus();
                else txtContraseña.Focus();
                return;
            }

            if (!emailIngresado.Contains("@") || !emailIngresado.Contains("."))
            {
                MessageBox.Show("⚠️ Ingrese un formato de correo electrónico válido.", "Correo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            _autenticando = true;
            btnIniciarSesion.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                DataTable dtUsuario = accesoRepo.Login(emailIngresado, txtContraseña.Text.Trim());

                if (dtUsuario == null || dtUsuario.Rows.Count == 0)
                {
                    MessageBox.Show("❌ Correo o contraseña incorrectos.", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    LimpiarCampos();
                    return;
                }

                DataRow filaUsuario = dtUsuario.Rows[0];
                string dniBD = filaUsuario["dni"]?.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;

                string nombre = filaUsuario["nombre"].ToString();
                string apellido = filaUsuario["apellido"].ToString();
                string nombreCompleto = $"{nombre} {apellido}".Trim();

                int idRol = Convert.ToInt32(filaUsuario["id_rol"]);
                string perfil = filaUsuario["perfil"].ToString();

                if (!VerificarLicenciaEmpleado(dniBD, perfil))
                {
                    LimpiarCampos();
                    return;
                }

                DataTable dtPermisos = accesoRepo.ObtenerPermisosDeRol(idRol);

                SesionUsuario.Dni = dniBD;
                SesionUsuario.Nombre = nombreCompleto;
                SesionUsuario.Rol = perfil;
                SesionUsuario.IdRol = idRol;
                SesionUsuario.CargarPermisos(dtPermisos);

                ProcesarIngresoSistema();
            }
            catch (Exception ex)
            {
                if (!this.Visible) this.Show();
                MessageBox.Show($"🚨 Error crítico al iniciar sesión:\n{ex.Message}", "Error Inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _autenticando = false;
                btnIniciarSesion.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private bool VerificarLicenciaEmpleado(string dni, string perfil)
        {
            if (!perfil.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                return true;

            DataRow licencia = accesoRepo.ObtenerLicencia(dni);
            if (licencia == null)
            {
                MessageBox.Show("⚠️ Este usuario administrador no tiene una licencia registrada.", "Licencia no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string clave = licencia["ClaveLicencia"]?.ToString() ?? "";
            string planBD = licencia["PlanNombre"]?.ToString() ?? "";
            DateTime? fechaExpBD = licencia["FechaExpiracion"] != DBNull.Value ? Convert.ToDateTime(licencia["FechaExpiracion"]) : (DateTime?)null;
            DateTime? ultimaCaja = licencia["UltimaCaja"] != DBNull.Value ? Convert.ToDateTime(licencia["UltimaCaja"]) : (DateTime?)null;

            DatosLicencia validacion = LicenciaManager.ValidarClaveLicencia(clave, ultimaCaja, fechaExpBD, planBD);
            if (!validacion.EsValida)
            {
                DialogResult resp = MessageBox.Show(
                    $"🔒 {validacion.MensajeError}\n\n" +
                    $"🖥️ ID de este Equipo: {LicenciaManager.ObtenerHardwareIdEquipo()}\n" +
                    "(Este ID se copiará al portapapeles si presionas SÍ para que puedas enviarlo o pegar tu nueva clave).\n\n" +
                    "¿Ya tienes tu nueva clave de renovación (CGYM-...) para ingresarla ahora?",
                    "Licencia Vencida o Requerida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resp == DialogResult.Yes)
                {
                    Clipboard.SetText(LicenciaManager.ObtenerHardwareIdEquipo());
                    string claveNueva = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Tu ID de Equipo ({LicenciaManager.ObtenerHardwareIdEquipo()}) fue copiado al portapapeles.\n\nPega aquí la nueva Clave de Licencia enviada por Control Software Tucumán:",
                        "Activar / Renovar Licencia — Control Gym",
                        "");

                    if (!string.IsNullOrWhiteSpace(claveNueva))
                    {
                        DatosLicencia nuevaVal = LicenciaManager.ValidarClaveLicencia(claveNueva.Trim(), ultimaCaja);
                        if (nuevaVal.EsValida && accesoRepo.RenovarClaveLicencia(dni, claveNueva.Trim(), nuevaVal))
                        {
                            MessageBox.Show($"✨ ¡Licencia activada con éxito hasta el {nuevaVal.FechaExpiracion:dd/MM/yyyy}!", "Licencia Activa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        MessageBox.Show($"❌ La clave ingresada no es válida: {nuevaVal.MensajeError}", "Error de Activación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                return false;
            }

            return true;
        }

        private void ProcesarIngresoSistema()
        {
            CajaRepositorio cajaD = new CajaRepositorio();
            DataTable dtCaja = cajaD.VerificarCajaAbierta();

            bool cajaLista = false;

            if (dtCaja != null && dtCaja.Rows.Count > 0)
            {
                SesionUsuario.IdSesionCaja = Convert.ToInt32(dtCaja.Rows[0]["id_sesion"]);
                cajaLista = true;
            }
            else
            {
                this.Hide();
                using (FrmAbrirCaja frmAbrir = new FrmAbrirCaja())
                {
                    if (frmAbrir.ShowDialog() == DialogResult.OK)
                    {
                        cajaLista = true;
                    }
                }
            }

            if (cajaLista)
            {
                this.Hide();
                FrmContenedor formContenedor = new FrmContenedor();
                formContenedor.Show();
            }
            else
            {
                this.Show();
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            txtEmail.Clear();
            txtContraseña.Clear();
            if (_cardSeleccionada != null)
            {
                Panel anterior = _cardSeleccionada;
                _cardSeleccionada = null;
                anterior.BackColor = TemaManager.FondoElemento;
                anterior.Invalidate();
            }
            txtEmail.Focus();
        }

        /* ===================================================== */
        /* 6) ⚡ EVENTOS SECUNDARIOS                             */
        /* ===================================================== */

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtContraseña.Focus();
            }
            if (e.KeyChar == ' ') e.Handled = true;
        }

        private void txtContraseñaEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnIniciarSesion_Click(sender, e);
            }
            if (e.KeyChar == ' ') e.Handled = true;
        }

        private void iconcerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("❓ ¿Está seguro de que desea salir del programa?", "Confirmación de salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ConfirmarYCerrarCajaRestante())
                {
                    Application.Exit();
                }
            }
        }

        private bool ConfirmarYCerrarCajaRestante()
        {
            try
            {
                CajaRepositorio cajaD = new CajaRepositorio();
                DataTable dtCaja = cajaD.VerificarCajaAbierta();

                if (dtCaja != null && dtCaja.Rows.Count > 0)
                {
                    int idCajaAbierta = Convert.ToInt32(dtCaja.Rows[0]["id_sesion"]);

                    MessageBox.Show("💡 Se detectó una sesión de caja abierta. Debe realizar el Cierre de Caja antes de salir.", "⚠ Aviso de Caja", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    int montoTeorico = 0;
                    try
                    {
                        TurnoActualRepositorio oTurnoD = new TurnoActualRepositorio();
                        DataTable dtTotales = oTurnoD.ObtenerTotalesFinancieros(idCajaAbierta);

                        int montoInicial = Convert.ToInt32(dtCaja.Rows[0]["monto_inicial"]);
                        int totalVentas = 0;
                        int totalCuotas = 0;

                        if (dtTotales != null && dtTotales.Rows.Count > 0)
                        {
                            totalCuotas = Convert.ToInt32(dtTotales.Rows[0]["TotalCuotas"]);
                            totalVentas = Convert.ToInt32(dtTotales.Rows[0]["TotalVentas"]);
                        }

                        montoTeorico = montoInicial + totalVentas + totalCuotas;
                    }
                    catch (Exception ex)
                    {
                        montoTeorico = 0;
                        MessageBox.Show($"🚨 Error al calcular los totales financieros de caja: {ex.Message}", "❌ Error de Cálculo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    FrmCerrarCaja frmCierre = new FrmCerrarCaja(idCajaAbierta, montoTeorico);
                    if (frmCierre.ShowDialog() != DialogResult.OK)
                    {
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al verificar el estado de la caja: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void iconminimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        public void PrepararParaNuevoIngreso()
        {
            _autenticando = false;
            btnIniciarSesion.Enabled = true;
            Cursor = Cursors.Default;

            pnlOverlayRecuperar.Visible = false;
            LimpiarCampos();

            AplicarTema();
            ConfigurarHoverLabels();
            CargarCarruselPerfiles();
        }
    }
}