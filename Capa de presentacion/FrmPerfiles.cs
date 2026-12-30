using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmPerfiles : FrmBaseCRUD
    {
        private readonly PerfilesRepositorio perfilesRepo = new PerfilesRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private DataView _dvPerfiles;
        private FrmRoles _frmRolesCache;

        private string _dniViejoEdicion = string.Empty;
        private bool _preguntandoReactivacion = false;
        private string _ultimoDniConsultado = string.Empty;
        private bool _cambiarPassPropio = false;
        private bool _mostrarPasswordPlano = false;
        private bool _modoSoloMiPerfil = false;
        private Action _alCerrarMiPerfil = null;

        public FrmPerfiles()
        {
            InitializeComponent();

            AsegurarCacheRoles();

            txtDni.Mask = string.Empty;
            txtDni.MaxLength = 20;
            PrefijosTelefonicos.CargarCombo(cmbPrefijoPais);

            PuedeEspecial = false;

            ConfigurarValidacionModal();
            ConfigurarEventosSeguridadPassword();

            this.BackColorChanged += (s, e) =>
            {
                _validador.ReaplicarColoresTema();
                ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
            };
        }

        private void ConfigurarValidacionModal()
        {
            // Documento internacional LATAM (5 a 20 caracteres alfanuméricos o guion), obligatorio y único
            _validador.RegistrarDni(
                txtDni,
                esDuplicado: dni =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return perfilesRepo.VerificarEstadoDni(dni) != -1;

                    return perfilesRepo.DniExisteEnOtroPerfil(dni, _dniViejoEdicion);
                },
                mensajeDuplicado: "⚠️ Ya existe un perfil registrado con este documento."
            );

            txtDni.TextChanged += (s, e) => _ultimoDniConsultado = string.Empty;

            txtDni.Leave += (s, e) =>
            {
                string dniTexto = txtDni.Text.Trim().ToUpperInvariant();
                if (modoActual == ModoOperacion.Registrando && !btnGuardarModal.Focused && dniTexto.Length >= 5)
                {
                    VerificarYOfrecerReactivacion(dniTexto);
                }
            };

            _validador.RegistrarTexto(txtNombre, "El nombre", minLength: 2, obligatorio: true, capitalizar: true);
            _validador.RegistrarTexto(txtApellido, "El apellido", minLength: 2, obligatorio: true, capitalizar: true);

            _validador.RegistrarTelefono(
                txtTelefono,
                obligatorio: true,
                esDuplicado: telCompleto =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return perfilesRepo.TelefonoExiste(telCompleto);

                    return perfilesRepo.TelefonoExisteEnOtroPerfil(telCompleto, _dniViejoEdicion);
                },
                mensajeDuplicado: "⚠️ Este teléfono/celular ya pertenece a otro perfil.",
                cmbPrefijo: cmbPrefijoPais
            );

            _validador.RegistrarCombo(cmbPerfil, "un rol", obligatorio: true);
            _validador.RegistrarTexto(txtDomicilio, "El domicilio", minLength: 4, obligatorio: true);

            _validador.RegistrarEmail(
                txtEmail,
                obligatorio: true,
                esDuplicado: email =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return perfilesRepo.EmailExiste(email);

                    return perfilesRepo.EmailExisteEnOtroPerfil(email, _dniViejoEdicion);
                },
                mensajeDuplicado: "⚠️ Este correo electrónico ya pertenece a otro perfil."
            );

            _validador.RegistrarCampoPersonalizado(
                txtContraseñaActual,
                validadorPersonalizado: () =>
                {
                    if (!EsPerfilPropioEnEdicion() || !_cambiarPassPropio)
                        return true;

                    return !string.IsNullOrWhiteSpace(txtContraseñaActual.Text);
                },
                mensajeInvalido: "Debe ingresar su contraseña actual.",
                ocultarEstadoValido: true
            );

            _validador.RegistrarCampoPersonalizado(
                txtContraseña,
                validadorPersonalizado: () =>
                {
                    bool esCreacion = (modoActual == ModoOperacion.Registrando);
                    bool esCambioPropio = EsPerfilPropioEnEdicion() && _cambiarPassPropio;

                    if (!esCreacion && !esCambioPropio)
                        return true;

                    if (!CumplePoliticaSeguridadPassword(txtContraseña.Text, out _))
                        return false;

                    if (esCambioPropio && !string.IsNullOrEmpty(txtContraseñaActual.Text) &&
                        txtContraseña.Text == txtContraseñaActual.Text)
                        return false;

                    return true;
                },
                mensajeInvalido: "La contraseña debe tener al menos 6 caracteres (letras y números) y ser distinta a la actual."
            );

            _validador.RegistrarCampoPersonalizado(
                txtConfirmarContraseña,
                validadorPersonalizado: () =>
                {
                    bool requiereValidacion = (modoActual == ModoOperacion.Registrando) ||
                                              (EsPerfilPropioEnEdicion() && _cambiarPassPropio);

                    if (!requiereValidacion)
                        return true;

                    bool passOk = CumplePoliticaSeguridadPassword(txtContraseña.Text, out _);
                    bool distintaActual = !(EsPerfilPropioEnEdicion() && _cambiarPassPropio &&
                                           !string.IsNullOrEmpty(txtContraseñaActual.Text) &&
                                           txtContraseña.Text == txtContraseñaActual.Text);

                    return passOk &&
                           distintaActual &&
                           !string.IsNullOrEmpty(txtConfirmarContraseña.Text) &&
                           txtConfirmarContraseña.Text == txtContraseña.Text;
                },
                mensajeInvalido: "Debe coincidir con una contraseña válida y distinta a la actual."
            );

            _validador.RegistrarFoto(picFoto, obligatorio: true);

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private void ConfigurarEventosSeguridadPassword()
        {
            txtContraseñaActual.TextChanged += (s, e) =>
            {
                ActualizarIndicadoresVisualesPassword();
                RevalidarCamposPassword();
            };

            txtContraseñaActual.Leave += (s, e) =>
            {
                ActualizarIndicadoresVisualesPassword();
                RevalidarCamposPassword();
            };

            txtContraseña.TextChanged += (s, e) =>
            {
                ActualizarIndicadoresVisualesPassword();
                RevalidarCamposPassword();
            };

            txtConfirmarContraseña.TextChanged += (s, e) =>
            {
                ActualizarIndicadoresVisualesPassword();
                RevalidarCamposPassword();
            };
        }

        public override void InicializarFormulario()
        {
            if (_modoSoloMiPerfil)
            {
                _modoSoloMiPerfil = false;
                Action callback = _alCerrarMiPerfil;
                _alCerrarMiPerfil = null;
                callback?.Invoke();
                return;
            }

            CargarCombos();
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: false, nombreEntidadPlural: "perfiles");
            label10.Visible = false;

            btnAdministrarExtra.Visible = true;
            btnAdministrarExtra.Text = "⚙️ Gestión de Roles";
            btnAdministrarExtra.Click -= BtnAdministrarRoles_Click;
            btnAdministrarExtra.Click += BtnAdministrarRoles_Click;

            base.InicializarFormulario();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        private void CargarTelefonoEnControles(string telefonoGuardado)
        {
            var (codigo, numeroLocal) = PrefijosTelefonicos.SepararTelefono(telefonoGuardado);
            PrefijosTelefonicos.SeleccionarCodigo(cmbPrefijoPais, codigo);
            txtTelefono.Text = numeroLocal;
        }

        private string ObtenerTelefonoCompleto()
        {
            return PrefijosTelefonicos.FormatearCompleto(cmbPrefijoPais, txtTelefono.Text);
        }

        public void AbrirMiPerfil(Action alCerrar = null)
        {
            try
            {
                _modoSoloMiPerfil = true;
                _alCerrarMiPerfil = alCerrar;

                CargarCombos();
                DataTable dt = perfilesRepo.ObtenerTodos();
                string dniSesionSeguro = (SesionUsuario.Dni ?? string.Empty).Replace("'", "''");
                DataRow[] filas = dt?.Select($"dni = '{dniSesionSeguro}'");

                if (filas == null || filas.Length == 0)
                {
                    _modoSoloMiPerfil = false;
                    _alCerrarMiPerfil = null;
                    MessageBox.Show("⚠️ No se encontraron los datos de su perfil activo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    alCerrar?.Invoke();
                    return;
                }

                DataRow row = filas[0];
                string dni = row["dni"]?.ToString() ?? string.Empty;

                txtDni.Text = dni;
                txtNombre.Text = row["nombre"]?.ToString() ?? "";
                txtApellido.Text = row["apellido"]?.ToString() ?? "";
                CargarTelefonoEnControles(row["telefono"]?.ToString() ?? "");

                if (DateTime.TryParse(row["fecha_nac"]?.ToString(), out DateTime fechaNac))
                    dtpFechNacPerfil.Value = fechaNac;

                txtDomicilio.Text = row["domicilio"]?.ToString() ?? "";
                txtEmail.Text = row["email"]?.ToString() ?? "";
                txtContraseñaActual.Clear();
                txtContraseña.Clear();
                txtConfirmarContraseña.Clear();

                if (row["id_rol"] != DBNull.Value)
                    cmbPerfil.SelectedValue = Convert.ToInt32(row["id_rol"]);

                byte[] bytesFoto = perfilesRepo.ObtenerFotoPorDni(dni);
                CargarFotoDesdeBytes(bytesFoto);

                _dniViejoEdicion = dni;

                AbrirModal(ModoOperacion.Modificando, "👤 Mi Perfil");
                cmbPerfil.Enabled = false;
            }
            catch (Exception ex)
            {
                _modoSoloMiPerfil = false;
                _alCerrarMiPerfil = null;
                MessageBox.Show($"🚨 Error al abrir Mi Perfil:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                alCerrar?.Invoke();
            }
        }

        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            modoActual = modo;

            _cambiarPassPropio = false;
            _mostrarPasswordPlano = false;

            if (modo == ModoOperacion.Modificando)
                _validador.ConfigurarModo(ModoValidacionModal.Edicion);
            else
                _validador.ConfigurarModo(ModoValidacionModal.Creacion);

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);

            // La clase base invocará PrepararControlesModalAntesDeMedir()
            // antes de calcular las dimensiones del host.
            base.AbrirModal(modo, titulo);

            btnGuardarModal.Text = "💾 Guardar";
            pnlFormulario.Visible = true;
            txtDni.ReadOnly = (modo == ModoOperacion.Modificando);
            cmbPerfil.Enabled = !_modoSoloMiPerfil;

            _validador.ReaplicarColoresTema();
        }

        protected override void LimpiarFiltros()
        {
            txtBuscar.Clear();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        private void CargarCombos()
        {
            DataTable dtRoles = perfilesRepo.ObtenerRoles();
            cmbPerfil.DataSource = dtRoles;
            cmbPerfil.DisplayMember = "nombre";
            cmbPerfil.ValueMember = "id_rol";
            cmbPerfil.SelectedIndex = -1;
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = perfilesRepo.ObtenerTodos();
                if (dt == null) throw new Exception("Error al obtener perfiles de la base de datos.");

                _dvPerfiles = new DataView(dt);
                dgvGrilla.DataSource = _dvPerfiles;
                FiltrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar la grilla de perfiles:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void FiltrarDatos()
        {
            if (_dvPerfiles == null) return;

            string filtro = txtBuscar.Text.Trim().Replace("'", "''");
            string estadoSel = ObtenerEstadoFiltroActual();

            string filtroEstado = estadoSel == "Inactivos" ? "estado = False" : "estado = True";
            string filtroTexto = !string.IsNullOrEmpty(filtro) ? $"(dni LIKE '%{filtro}%' OR nombre LIKE '%{filtro}%' OR apellido LIKE '%{filtro}%' OR telefono LIKE '%{filtro}%')" : "";

            _dvPerfiles.RowFilter = string.IsNullOrEmpty(filtroTexto) ? filtroEstado : $"{filtroEstado} AND {filtroTexto}";
        }

        private void AsignarImagenSafe(Image nuevaImagen)
        {
            if (picFoto == null) return;
            Image anterior = picFoto.Image;
            picFoto.Image = nuevaImagen;
            anterior?.Dispose();
            _validador.RevalidarControl(picFoto);
        }

        private void CargarFotoDesdeBytes(byte[] bytesFoto)
        {
            if (bytesFoto != null && bytesFoto.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(bytesFoto))
                using (Image imgTemp = Image.FromStream(ms))
                {
                    AsignarImagenSafe(new Bitmap(imgTemp));
                }
            }
            else
            {
                AsignarImagenSafe(null);
            }
        }

        private void BtnCargarFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Image imgTemp = Image.FromFile(ofd.FileName))
                    {
                        AsignarImagenSafe(new Bitmap(imgTemp));
                    }
                }
            }
        }

        private byte[] ObtenerBytesFoto()
        {
            if (picFoto == null || picFoto.Image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            using (Bitmap copia = new Bitmap(picFoto.Image))
            {
                copia.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private bool EsPerfilPropioEnEdicion()
        {
            return modoActual == ModoOperacion.Modificando &&
                   (_modoSoloMiPerfil || (!string.IsNullOrEmpty(SesionUsuario.Dni) &&
                   string.Equals(_dniViejoEdicion, SesionUsuario.Dni, StringComparison.OrdinalIgnoreCase)));
        }

        private void ActualizarVisibilidadCaracteresPassword()
        {
            bool ocultar = !_mostrarPasswordPlano;
            txtContraseñaActual.UseSystemPasswordChar = ocultar;
            txtContraseña.UseSystemPasswordChar = ocultar;
            txtConfirmarContraseña.UseSystemPasswordChar = ocultar;
            btnVerPass.Text = _mostrarPasswordPlano ? "🙈" : "👁️";
        }

        private void ActualizarSeccionSeguridadPassword(bool recalcularTamano = true)
        {
            bool esCreacionNueva = (modoActual == ModoOperacion.Registrando);
            bool esPropio = EsPerfilPropioEnEdicion();

            const int colIzqX = 20;
            const int anchoColIzq = 250;
            const int anchoCampoConBoton = 212;
            const int btnVerX = 236;

            const int colFotoX = 300;

            lblFoto.Location = new Point(colFotoX, 255);
            picFoto.Location = new Point(colFotoX, 280);
            btnCargarFoto.Location = new Point(
                 colFotoX + picFoto.Width + 10,
                 280
             );

            btnCargarFoto.Size = new Size(115, 35);
            btnCargarFoto.BringToFront();

            btnCambiarMiPass.Visible = false;
            lblContraseñaActual.Visible = false;
            txtContraseñaActual.Visible = false;
            lblContraseña.Visible = false;
            txtContraseña.Visible = false;
            lblConfirmarContraseña.Visible = false;
            txtConfirmarContraseña.Visible = false;
            btnVerPass.Visible = false;
            lblInfoSeguridadPass.Visible = false;
            lblEstadoCoincidenciaPass.Visible = false;

            lblInfoSeguridadPass.BackColor = Color.Transparent;
            lblEstadoCoincidenciaPass.BackColor = Color.Transparent;

            txtContraseñaActual.Enabled = false;
            txtContraseña.Enabled = false;
            txtConfirmarContraseña.Enabled = false;

            if (esCreacionNueva)
            {
                lblContraseña.AutoSize = false;
                lblContraseña.Size = new Size(anchoColIzq, 22);
                lblContraseña.Text = "🔑 Contraseña (mín. 6 car.):";
                lblContraseña.Location = new Point(colIzqX, 252);
                lblContraseña.Visible = true;
                lblContraseña.BringToFront();

                txtContraseña.Location = new Point(colIzqX, 276);
                txtContraseña.Size = new Size(anchoCampoConBoton, 30);
                txtContraseña.Visible = true;
                txtContraseña.Enabled = true;
                txtContraseña.BringToFront();

                btnVerPass.Location = new Point(btnVerX, 276);
                btnVerPass.Size = new Size(34, 30);
                btnVerPass.Visible = true;
                btnVerPass.Enabled = true;
                btnVerPass.BringToFront();

                lblConfirmarContraseña.AutoSize = false;
                lblConfirmarContraseña.Size = new Size(anchoColIzq, 22);
                lblConfirmarContraseña.Text = "✅ Confirmar contraseña:";
                lblConfirmarContraseña.Location = new Point(colIzqX, 314);
                lblConfirmarContraseña.Visible = true;
                lblConfirmarContraseña.BringToFront();

                txtConfirmarContraseña.Location = new Point(colIzqX, 338);
                txtConfirmarContraseña.Size = new Size(anchoColIzq, 30);
                txtConfirmarContraseña.Visible = true;
                txtConfirmarContraseña.Enabled = true;
                txtConfirmarContraseña.BringToFront();

                lblEstadoCoincidenciaPass.AutoSize = false;
                lblEstadoCoincidenciaPass.Size = new Size(anchoColIzq, 34);
                lblEstadoCoincidenciaPass.Location = new Point(colIzqX, 372);
                lblEstadoCoincidenciaPass.Visible = true;
                lblEstadoCoincidenciaPass.BringToFront();
            }
            else if (esPropio)
            {
                btnCambiarMiPass.Location = new Point(colIzqX, 255);
                btnCambiarMiPass.Size = new Size(anchoColIzq, 34);
                btnCambiarMiPass.Visible = true;
                btnCambiarMiPass.Enabled = true;
                btnCambiarMiPass.BringToFront();
                btnCambiarMiPass.Text = _cambiarPassPropio
                    ? "🔒 Cancelar cambio"
                    : "🔑 Cambiar mi contraseña";
                btnCambiarMiPass.Tag = _cambiarPassPropio ? "Secundario" : "Primario";
                TemaManager.AplicarTemaAControl(btnCambiarMiPass);

                if (_cambiarPassPropio)
                {
                    lblContraseñaActual.AutoSize = false;
                    lblContraseñaActual.Size = new Size(anchoColIzq, 22);
                    lblContraseñaActual.Location = new Point(colIzqX, 296);
                    lblContraseñaActual.Visible = true;
                    lblContraseñaActual.BringToFront();

                    txtContraseñaActual.Location = new Point(colIzqX, 320);
                    txtContraseñaActual.Size = new Size(anchoCampoConBoton, 30);
                    txtContraseñaActual.Visible = true;
                    txtContraseñaActual.Enabled = true;
                    txtContraseñaActual.BringToFront();

                    btnVerPass.Location = new Point(btnVerX, 320);
                    btnVerPass.Size = new Size(34, 30);
                    btnVerPass.Visible = true;
                    btnVerPass.Enabled = true;
                    btnVerPass.BringToFront();

                    lblContraseña.AutoSize = false;
                    lblContraseña.Size = new Size(anchoColIzq, 22);
                    lblContraseña.Text = "🔑 Nueva contraseña:";
                    lblContraseña.Location = new Point(colIzqX, 358);
                    lblContraseña.Visible = true;
                    lblContraseña.BringToFront();

                    txtContraseña.Location = new Point(colIzqX, 382);
                    txtContraseña.Size = new Size(anchoColIzq, 30);
                    txtContraseña.Visible = true;
                    txtContraseña.Enabled = true;
                    txtContraseña.BringToFront();

                    lblConfirmarContraseña.AutoSize = false;
                    lblConfirmarContraseña.Size = new Size(anchoColIzq, 22);
                    lblConfirmarContraseña.Text = "✅ Confirmar nueva:";
                    lblConfirmarContraseña.Location = new Point(colIzqX, 420);
                    lblConfirmarContraseña.Visible = true;
                    lblConfirmarContraseña.BringToFront();

                    txtConfirmarContraseña.Location = new Point(colIzqX, 444);
                    txtConfirmarContraseña.Size = new Size(anchoColIzq, 30);
                    txtConfirmarContraseña.Visible = true;
                    txtConfirmarContraseña.Enabled = true;
                    txtConfirmarContraseña.BringToFront();

                    lblEstadoCoincidenciaPass.AutoSize = false;
                    lblEstadoCoincidenciaPass.Size = new Size(anchoColIzq, 34);
                    lblEstadoCoincidenciaPass.Location = new Point(colIzqX, 478);
                    lblEstadoCoincidenciaPass.Visible = true;
                    lblEstadoCoincidenciaPass.BringToFront();
                }
                else
                {
                    txtContraseñaActual.Clear();
                    txtContraseña.Clear();
                    txtConfirmarContraseña.Clear();

                    lblInfoSeguridadPass.AutoSize = false;
                    lblInfoSeguridadPass.Size = new Size(anchoColIzq, 72);
                    lblInfoSeguridadPass.Text = "🛡️ Su contraseña actual se mantendrá sin cambios.\nPresione el botón superior si desea actualizarla.";
                    lblInfoSeguridadPass.Location = new Point(colIzqX, 298);
                    lblInfoSeguridadPass.Visible = true;
                    lblInfoSeguridadPass.BringToFront();
                }
            }
            else
            {
                txtContraseñaActual.Clear();
                txtContraseña.Clear();
                txtConfirmarContraseña.Clear();

                lblInfoSeguridadPass.AutoSize = false;
                lblInfoSeguridadPass.Size = new Size(anchoColIzq, 85);
                lblInfoSeguridadPass.Text = "🔒 Seguridad de acceso:\nLa contraseña de otro perfil no se muestra ni se modifica desde edición.";
                lblInfoSeguridadPass.Location = new Point(colIzqX, 258);
                lblInfoSeguridadPass.Visible = true;
                lblInfoSeguridadPass.BringToFront();
            }

            ActualizarVisibilidadCaracteresPassword();
            ActualizarIndicadoresVisualesPassword();
            RevalidarCamposPassword();
            if (recalcularTamano)
                RecalcularAlturaModalDinamica();
        }

        private void RevalidarCamposPassword()
        {
            _validador.RevalidarControl(txtContraseñaActual);
            _validador.RevalidarControl(txtContraseña);
            _validador.RevalidarControl(txtConfirmarContraseña);
        }

        private void RecalcularAlturaModalDinamica()
        {
            if (pnlModalContenido == null || pnlFormulario == null)
                return;

            // Obtener el formulario principal que contiene este CRUD.
            Form ventanaBase = this.TopLevelControl as Form;

            if (ventanaBase == null)
                ventanaBase = this.ParentForm ?? this;

            int maxBottom = 0;

            foreach (Control ctrl in pnlModalContenido.Controls)
            {
                if (!ctrl.Visible)
                    continue;

                int bottom = ctrl.Bottom + ctrl.Margin.Bottom;

                if (bottom > maxBottom)
                    maxBottom = bottom;
            }

            int borde = pnlFormulario.BorderStyle != BorderStyle.None ? 2 : 0;

            int alturaDeseada =
                maxBottom +
                pnlModalContenido.Padding.Vertical +
                pnlModalHeader.Height +
                pnlModalFooter.Height +
                borde +
                12;

            int alturaMaximaPermitida = Math.Max(
                360,
                ventanaBase.ClientSize.Height - 48
            );

            int nuevaAltura = Math.Min(
                Math.Max(460, alturaDeseada),
                alturaMaximaPermitida
            );

            Form modalHost = pnlFormulario.FindForm();

            // Si el modal ya está abierto, modificar el host.
            if (modalHost != null &&
                modalHost != this &&
                modalHost.Visible)
            {
                modalHost.SuspendLayout();

                try
                {
                    modalHost.Size = new Size(
                        modalHost.Width,
                        nuevaAltura
                    );

                    if (modalHost.Owner != null)
                    {
                        Rectangle area = modalHost.Owner.Bounds;

                        modalHost.Location = new Point(
                            area.Left + (area.Width - modalHost.Width) / 2,
                            area.Top + (area.Height - modalHost.Height) / 2
                        );
                    }
                }
                finally
                {
                    modalHost.ResumeLayout(true);
                }
            }
            else
            {
                // Si todavía no está dentro del host, modificar el panel.
                pnlFormulario.Height = nuevaAltura;
            }

            pnlFormulario.PerformLayout();
            pnlModalContenido.PerformLayout();

            CorregirScrollYBotonFoto();
            ActualizarScrollModalContenido();
        }

        private bool CumplePoliticaSeguridadPassword(string pass, out string mensajeError)
        {
            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 6)
            {
                mensajeError = "La contraseña debe tener al menos 6 caracteres.";
                return false;
            }

            if (!pass.Any(char.IsLetter) || !pass.Any(char.IsDigit))
            {
                mensajeError = "Por seguridad, la contraseña debe incluir al menos una letra y un número.";
                return false;
            }

            mensajeError = string.Empty;
            return true;
        }

        private void ActualizarIndicadoresVisualesPassword()
        {
            Color colorOk = Color.FromArgb(22, 163, 74);
            Color colorError = Color.FromArgb(220, 38, 38);

            if (txtContraseñaActual.Visible)
            {
                txtContraseñaActual.ForeColor = TemaManager.TextoPrincipal;
            }

            bool passValida = false;
            string msgPolitica = string.Empty;

            if (txtContraseña.Visible)
            {
                passValida = CumplePoliticaSeguridadPassword(txtContraseña.Text, out msgPolitica);
                if (EsPerfilPropioEnEdicion() && !string.IsNullOrEmpty(txtContraseñaActual.Text) && txtContraseña.Text == txtContraseñaActual.Text)
                {
                    passValida = false;
                    msgPolitica = "La nueva contraseña debe ser diferente a la actual.";
                }

                txtContraseña.ForeColor = string.IsNullOrEmpty(txtContraseña.Text)
                    ? TemaManager.TextoPrincipal
                    : (passValida ? colorOk : colorError);
            }

            bool coincide = false;
            if (txtConfirmarContraseña.Visible)
            {
                coincide = passValida &&
                           !string.IsNullOrEmpty(txtConfirmarContraseña.Text) &&
                           txtConfirmarContraseña.Text == txtContraseña.Text;

                txtConfirmarContraseña.ForeColor = string.IsNullOrEmpty(txtConfirmarContraseña.Text)
                    ? TemaManager.TextoPrincipal
                    : (coincide ? colorOk : colorError);

                _validador.RevalidarControl(txtConfirmarContraseña);
                RevalidarCamposPassword();
            }

            if (lblEstadoCoincidenciaPass.Visible)
            {
                if (string.IsNullOrEmpty(txtContraseña.Text) && string.IsNullOrEmpty(txtConfirmarContraseña.Text))
                {
                    lblEstadoCoincidenciaPass.ForeColor = colorError;
                    lblEstadoCoincidenciaPass.Text = "⚠️ Obligatorio: mín. 6 caracteres (letras y números).";
                }
                else if (!passValida)
                {
                    lblEstadoCoincidenciaPass.ForeColor = colorError;
                    lblEstadoCoincidenciaPass.Text = $"❌ {msgPolitica}";
                }
                else if (!coincide)
                {
                    lblEstadoCoincidenciaPass.ForeColor = colorError;
                    lblEstadoCoincidenciaPass.Text = "❌ Las contraseñas no coinciden.";
                }
                else
                {
                    lblEstadoCoincidenciaPass.ForeColor = colorOk;
                    lblEstadoCoincidenciaPass.Text = "✅ Contraseñas válidas y coincidentes.";
                }
            }
        }

        protected override void LimpiarFormularioModal()
        {
            txtDni.Clear(); txtNombre.Clear(); txtApellido.Clear(); txtTelefono.Clear();
            PrefijosTelefonicos.SeleccionarCodigo(cmbPrefijoPais, "+54");
            dtpFechNacPerfil.Value = DateTime.Now; txtDomicilio.Clear(); txtEmail.Text = "@";
            txtContraseñaActual.Clear(); txtContraseña.Clear(); txtConfirmarContraseña.Clear();
            if (cmbPerfil.Items.Count > 0) cmbPerfil.SelectedIndex = -1;
            cmbPerfil.Enabled = true;
            AsignarImagenSafe(null);

            _dniViejoEdicion = string.Empty;
            _ultimoDniConsultado = string.Empty;
            _cambiarPassPropio = false;
            _mostrarPasswordPlano = false;
            txtDni.ReadOnly = (modoActual == ModoOperacion.Modificando);
            label10.Visible = false;
        }

        protected override bool CargarDatosDeFilaSeleccionada()
        {
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                bool estaActivo = drv["estado"] == DBNull.Value || Convert.ToBoolean(drv["estado"]);
                if (!estaActivo)
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar un perfil desactivado.\n\nPara editar sus datos, primero debe activarlo.",
                        "Perfil Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                string dni = drv["dni"]?.ToString() ?? string.Empty;
                txtDni.Text = dni;
                txtNombre.Text = drv["nombre"]?.ToString() ?? "";
                txtApellido.Text = drv["apellido"]?.ToString() ?? "";
                CargarTelefonoEnControles(drv["telefono"]?.ToString() ?? "");

                if (DateTime.TryParse(drv["fecha_nac"]?.ToString(), out DateTime fechaNac))
                    dtpFechNacPerfil.Value = fechaNac;

                txtDomicilio.Text = drv["domicilio"]?.ToString() ?? "";
                txtEmail.Text = drv["email"]?.ToString() ?? "";
                txtContraseñaActual.Clear();
                txtContraseña.Clear();
                txtConfirmarContraseña.Clear();

                if (drv["id_rol"] != DBNull.Value) cmbPerfil.SelectedValue = Convert.ToInt32(drv["id_rol"]);

                byte[] bytesFoto = perfilesRepo.ObtenerFotoPorDni(dni);
                CargarFotoDesdeBytes(bytesFoto);

                _dniViejoEdicion = dni;
                return true;
            }
            MessageBox.Show("⚠️ Seleccione un perfil de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool VerificarYOfrecerReactivacion(string dni)
        {
            if (_preguntandoReactivacion) return false;
            if (string.Equals(_ultimoDniConsultado, dni, StringComparison.OrdinalIgnoreCase)) return false;

            if (perfilesRepo.VerificarEstadoDni(dni) == 0)
            {
                _preguntandoReactivacion = true;
                _ultimoDniConsultado = dni;
                try
                {
                    if (MessageBox.Show(
                        $"ℹ️ El perfil con documento '{dni}' se encuentra desactivado.\n\n¿Desea reactivarlo?",
                        "Perfil Inactivo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (perfilesRepo.ActivarPerfil(dni))
                        {
                            FinalizarAccionModal("✨ Perfil activado correctamente.");
                            return true;
                        }
                    }
                }
                finally
                {
                    _preguntandoReactivacion = false;
                }
            }

            return false;
        }

        protected override bool ValidarCamposModal()
        {
            string dniTexto = txtDni.Text.Trim().ToUpperInvariant();
            if (modoActual == ModoOperacion.Registrando && dniTexto.Length >= 5)
            {
                if (VerificarYOfrecerReactivacion(dniTexto))
                    return false;
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (modoActual == ModoOperacion.Registrando)
            {
                if (!CumplePoliticaSeguridadPassword(txtContraseña.Text, out string msgPolitica))
                {
                    MessageBox.Show($"⚠️ {msgPolitica}", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseña.Focus();
                    return false;
                }

                if (string.IsNullOrEmpty(txtConfirmarContraseña.Text))
                {
                    MessageBox.Show("⚠️ Debe confirmar la contraseña.", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarContraseña.Focus();
                    return false;
                }

                if (txtContraseña.Text != txtConfirmarContraseña.Text)
                {
                    MessageBox.Show("⚠️ La confirmación de contraseña no coincide.", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarContraseña.Focus();
                    return false;
                }
            }

            if (EsPerfilPropioEnEdicion() && _cambiarPassPropio)
            {
                if (string.IsNullOrWhiteSpace(txtContraseñaActual.Text))
                {
                    MessageBox.Show("⚠️ Debe ingresar su contraseña actual para autorizar el cambio.", "Verificación de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseñaActual.Focus();
                    return false;
                }

                string dniConsulta = _modoSoloMiPerfil ? SesionUsuario.Dni : _dniViejoEdicion;
                if (!perfilesRepo.VerificarPasswordActual(dniConsulta, txtContraseñaActual.Text))
                {
                    MessageBox.Show("🚫 La contraseña actual ingresada es incorrecta.", "Verificación Fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContraseñaActual.Clear();
                    txtContraseñaActual.Focus();
                    return false;
                }

                if (!CumplePoliticaSeguridadPassword(txtContraseña.Text, out string msgPolitica))
                {
                    MessageBox.Show($"⚠️ {msgPolitica}", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseña.Focus();
                    return false;
                }

                if (txtContraseña.Text == txtContraseñaActual.Text)
                {
                    MessageBox.Show("⚠️ La nueva contraseña debe ser diferente a su contraseña actual.", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContraseña.Focus();
                    return false;
                }

                if (txtContraseña.Text != txtConfirmarContraseña.Text)
                {
                    MessageBox.Show("⚠️ La confirmación no coincide con la nueva contraseña.", "Seguridad de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarContraseña.Focus();
                    return false;
                }
            }

            return true;
        }

        protected override void GuardarNueva()
        {
            string dni = txtDni.Text.Trim().ToUpperInvariant();
            int idRol = Convert.ToInt32(cmbPerfil.SelectedValue);
            string passwordAlta = txtContraseña.Text;
            string nombre = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtNombre.Text.Trim().ToLower());
            string apellido = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApellido.Text.Trim().ToLower());

            bool ok = perfilesRepo.GuardarPerfil(dni, nombre, apellido,
                ObtenerTelefonoCompleto(), dtpFechNacPerfil.Value, txtDomicilio.Text.Trim(), txtEmail.Text.Trim(), passwordAlta, idRol, ObtenerBytesFoto(), false);

            if (ok) FinalizarAccionModal("✨ Perfil registrado con éxito.");
        }

        protected override void GuardarEdicion()
        {
            string dniNuevo = txtDni.Text.Trim().ToUpperInvariant();
            int idRol = Convert.ToInt32(cmbPerfil.SelectedValue);
            string nombre = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtNombre.Text.Trim().ToLower());
            string apellido = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtApellido.Text.Trim().ToLower());

            bool esPropio = (_modoSoloMiPerfil || (!string.IsNullOrEmpty(SesionUsuario.Dni) && string.Equals(_dniViejoEdicion, SesionUsuario.Dni, StringComparison.OrdinalIgnoreCase)));
            bool actualizaPass = esPropio && _cambiarPassPropio && !string.IsNullOrWhiteSpace(txtContraseña.Text);
            string passwordEnviar = actualizaPass ? txtContraseña.Text : string.Empty;

            try
            {
                bool ok = perfilesRepo.EditarPerfil(_dniViejoEdicion, dniNuevo, nombre, apellido,
                    ObtenerTelefonoCompleto(), dtpFechNacPerfil.Value, txtDomicilio.Text.Trim(), txtEmail.Text.Trim(), passwordEnviar, idRol, ObtenerBytesFoto(), actualizaPass);

                if (ok)
                {
                    if (actualizaPass)
                    {
                        MessageBox.Show("🔐 Su contraseña ha sido actualizada correctamente.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (_modoSoloMiPerfil)
                    {
                        MessageBox.Show("✨ Sus datos de perfil fueron actualizados correctamente.", "Mi Perfil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    FinalizarAccionModal("✨ Perfil actualizado con éxito.");
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Último administrador"))
                    MessageBox.Show("⚠️ No puedes cambiar el rol de este perfil porque es el último administrador activo del sistema.", "Error de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show($"🚨 Error al actualizar el perfil:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                string dni = dgvGrilla.SelectedRows[0].Cells["colDni"].Value?.ToString() ?? string.Empty;

                if (string.Equals(dni, SesionUsuario.Dni, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("🚫 No puedes desactivar tu propio usuario mientras tienes una sesión activa.", "Acción Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"❓ ¿Desea desactivar al perfil con documento {dni}?", "⚠️ Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (perfilesRepo.DesactivarPerfil(dni))
                        {
                            MessageBox.Show("✨ Perfil desactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarGrilla();
                        }
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        MessageBox.Show("🚨 No se puede desactivar el perfil porque tiene registros relacionados.", "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("Último administrador"))
                            MessageBox.Show("⚠️ No puedes desactivar este perfil porque es el último administrador activo en el sistema.", "Error de Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Por favor seleccione un perfil de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                DataRowView drv = dgvGrilla.SelectedRows[0].DataBoundItem as DataRowView;
                string dni = drv != null
                    ? (drv["dni"]?.ToString() ?? string.Empty)
                    : (dgvGrilla.SelectedRows[0].Cells["colDni"].Value?.ToString() ?? string.Empty);

                string nombreCompleto = drv != null
                    ? $"{drv["nombre"]} {drv["apellido"]}".Trim()
                    : string.Empty;

                string descripcion = string.IsNullOrWhiteSpace(nombreCompleto)
                    ? $"con documento {dni}"
                    : $"'{nombreCompleto}' (Doc: {dni})";

                if (MessageBox.Show($"❓ ¿Desea activar al perfil {descripcion}?", "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (perfilesRepo.ActivarPerfil(dni))
                        {
                            MessageBox.Show("✨ Perfil activado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarGrilla();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"🚨 Error al activar el perfil:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Por favor seleccione un perfil de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void FinalizarAccionModal(string mensaje)
        {
            base.FinalizarAccionModal(mensaje);
            if (_modoSoloMiPerfil) return;

            if (pnlOverlay != null)
            {
                pnlOverlay.Padding = new Padding(0);
                pnlOverlay.Visible = false;
            }
            if (pnlFormulario != null) pnlFormulario.Visible = false;
            if (btnNuevo != null) btnNuevo.Visible = true;
            if (btnEditar != null) btnEditar.Visible = true;
            if (btnDesactivar != null) btnDesactivar.Visible = true;
            CargarCombos();
        }

        private void BtnCambiarMiPass_Click(object sender, EventArgs e)
        {
            if (!EsPerfilPropioEnEdicion()) return;

            _cambiarPassPropio = !_cambiarPassPropio;
            ActualizarSeccionSeguridadPassword();

            if (_cambiarPassPropio)
                txtContraseñaActual.Focus();
        }

        private void BtnVerPass_Click(object sender, EventArgs e)
        {
            _mostrarPasswordPlano = !_mostrarPasswordPlano;
            ActualizarVisibilidadCaracteresPassword();
        }

        private void TxtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void TxtTelefono_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtDni_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtDni);
        private void TxtTelefono_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtTelefono);
        private void TxtNombre_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloLetras_KeyPress(sender, e);
        private void TxtApellido_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloLetras_KeyPress(sender, e);
        private void TxtDni_Click(object sender, EventArgs e) => label10.Visible = true;
        private void TxtDni_Leave(object sender, EventArgs e) => label10.Visible = false;
        private void BtnAdministrarRoles_Click(object sender, EventArgs e) => AbrirModalRoles();

        private void AbrirModalRoles()
        {
            AsegurarCacheRoles();

            int pad = (this.ClientSize.Width < 1180 || this.ClientSize.Height < 680) ? 16 : 60;

            pnlFormulario.Visible = false;
            pnlOverlay.Padding = new Padding(pad);
            pnlOverlay.Visible = true;
            pnlOverlay.BringToFront();

            _frmRolesCache.ConfigurarBotonVolver(true);
            _frmRolesCache.Show();
            _frmRolesCache.BringToFront();
            _frmRolesCache.InicializarFormulario();
        }

        private void FrmPerfiles_Disposed(object sender, EventArgs e)
        {
            try
            {
                AsignarImagenSafe(null);
                var controlesOverlay = pnlOverlay.Controls.Cast<Control>().ToArray();
                foreach (Control subCtrl in controlesOverlay)
                {
                    if (subCtrl is Form subForm)
                    {
                        subForm.Close();
                        subForm.Dispose();
                    }
                }
            }
            catch { }
        }

        private void AsegurarCacheRoles()
        {
            if (_frmRolesCache != null && !_frmRolesCache.IsDisposed) return;

            _frmRolesCache = new FrmRoles
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            _frmRolesCache.ConfigurarBotonVolver(true, VolverDesdeRoles_Click);
            pnlOverlay.Controls.Add(_frmRolesCache);
        }

        private void VolverDesdeRoles_Click(object sender, EventArgs e)
        {
            if (_frmRolesCache != null && !_frmRolesCache.IsDisposed)
                _frmRolesCache.Hide();

            pnlOverlay.Padding = new Padding(0);
            pnlOverlay.Visible = false;
            pnlFormulario.Visible = false;

            EvaluarEstadoBotones();
            CargarCombos();
        }

        private void CorregirScrollYBotonFoto()
        {
            if (pnlModalContenido == null || pnlFormulario == null)
                return;

            const int colFotoX = 300;

            lblFoto.Location = new Point(colFotoX, 255);

            picFoto.Location = new Point(colFotoX, 280);

            btnCargarFoto.Location = new Point(
                colFotoX + picFoto.Width + 10,
                280
            );

            btnCargarFoto.Size = new Size(115, 35);
            btnCargarFoto.BringToFront();

            pnlModalContenido.PerformLayout();
        }

        protected override void PrepararControlesModalAntesDeMedir()
        {
            ActualizarSeccionSeguridadPassword(recalcularTamano: false);
        }

        private void ActualizarScrollModalContenido()
        {
            if (pnlModalContenido == null)
                return;

            int maxRight = 0;
            int maxBottom = 0;

            foreach (Control ctrl in pnlModalContenido.Controls)
            {
                if (!ctrl.Visible)
                    continue;

                maxRight = Math.Max(
                    maxRight,
                    ctrl.Right + ctrl.Margin.Right
                );

                maxBottom = Math.Max(
                    maxBottom,
                    ctrl.Bottom + ctrl.Margin.Bottom
                );
            }

            int anchoDisponible =
                pnlModalContenido.ClientSize.Width -
                pnlModalContenido.Padding.Horizontal;

            int altoDisponible =
                pnlModalContenido.ClientSize.Height -
                pnlModalContenido.Padding.Vertical;

            pnlModalContenido.AutoScrollPosition = Point.Empty;

            pnlModalContenido.AutoScroll =
                maxRight > anchoDisponible ||
                maxBottom > altoDisponible;
        }

        protected override Size ObtenerTamanoMinimoModal()
        {
            return new Size(820, 300);
        }

        public void AjustarPanelContenidoAlAnchoDelModal()
        {
            if (pnlFormulario == null || pnlModalContenido == null)
                return;

            pnlFormulario.PerformLayout();

            pnlFormulario.SuspendLayout();

            try
            {
                // Desacoplar el panel del Dock automático.
                pnlModalContenido.Dock = DockStyle.None;

                // Permitir que acompañe los cambios de tamaño del modal.
                pnlModalContenido.Anchor =
                    AnchorStyles.Top |
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                int ancho = pnlFormulario.ClientSize.Width;

                int alto = pnlFormulario.ClientSize.Height
                           - pnlModalHeader.Height
                           - pnlModalFooter.Height;

                pnlModalContenido.Location = new Point(
                    0,
                    pnlModalHeader.Height
                );

                pnlModalContenido.Size = new Size(
                    ancho,
                    Math.Max(0, alto)
                );
            }
            finally
            {
                pnlFormulario.ResumeLayout(true);
            }

            pnlModalContenido.PerformLayout();
        }
    }
}