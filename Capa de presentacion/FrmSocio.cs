using Control_Gym.Capa_de_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static Control_Gym.Capa_de_datos.SocioRepositorio;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmSocio : FrmBaseCRUD
    {
        private readonly SocioRepositorio _socioRepositorio = new SocioRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private readonly FrmContenedor _formContenedor;
        private DataView _dvSocios;
        private string _metodo = Properties.Settings.Default.MetodoVerificacion;
        private bool _preguntandoReactivacion = false;
        private bool _reactivandoDesdeModal = false;

        public FrmSocio(FrmContenedor formContenedor = null)
        {
            InitializeComponent();

            txtDni.Mask = string.Empty;
            txtDni.MaxLength = 20;
            txtDni.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtTelefono.Mask = string.Empty;
            txtTelefono.MaxLength = 20;
            txtTelefono.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            txtNombre.MaxLength = 30;
            txtApellido.MaxLength = 30;
            txtDomicilio.MaxLength = 100;
            txtEmail.MaxLength = 50;
            PrefijosTelefonicos.CargarCombo(cmbPrefijoPais);

            _formContenedor = formContenedor;

            ConfigurarValidacionModal();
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
                        return _socioRepositorio.VerificarEstadoDni(dni) == 1;

                    int idSocioActual = int.TryParse(txtIdSocio.Text, out int id) ? id : 0;
                    return _socioRepositorio.DniExisteEnOtroSocio(dni, idSocioActual);
                },
                mensajeDuplicado: "⚠️ Este documento ya pertenece a otro socio."
            );

            txtDni.Leave += (s, e) =>
            {
                string dniTexto = txtDni.Text.Trim().ToUpperInvariant();
                if (modoActual == ModoOperacion.Registrando && !btnGuardarModal.Focused && dniTexto.Length >= 5)
                {
                    VerificarYOfrecerReactivacion(dniTexto);
                }
            };

            _validador.RegistrarTexto(txtNombre, "El nombre", minLength: 2, obligatorio: true);
            _validador.RegistrarTexto(txtApellido, "El apellido", minLength: 2, obligatorio: true);

            _validador.RegistrarTelefono(
                txtTelefono,
                obligatorio: false,
                esDuplicado: telCompleto =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return _socioRepositorio.TelefonoExiste(telCompleto);

                    int idSocioActual = int.TryParse(txtIdSocio.Text, out int id) ? id : 0;
                    return _socioRepositorio.TelefonoExisteEnOtroSocio(telCompleto, idSocioActual);
                },
                mensajeDuplicado: "⚠️ Este teléfono/celular ya pertenece a otro socio.",
                cmbPrefijo: cmbPrefijoPais
            );

            _validador.RegistrarTexto(txtDomicilio, "El domicilio", minLength: 4, obligatorio: false);

            _validador.RegistrarEmail(
                txtEmail,
                obligatorio: false,
                esDuplicado: email =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return _socioRepositorio.EmailExiste(email);

                    int idSocioActual = int.TryParse(txtIdSocio.Text, out int id) ? id : 0;
                    return _socioRepositorio.EmailExisteEnOtroSocio(email, idSocioActual);
                },
                mensajeDuplicado: "⚠️ Este correo electrónico ya pertenece a otro socio."
            );

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private void txtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void txtDni_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtDni);
        private void txtTelefono_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtTelefono);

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

        public override void InicializarFormulario()
        {
            _metodo = Properties.Settings.Default.MetodoVerificacion;
            ConfigurarAccesoSegunRol();
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: true, nombreEntidadPlural: "socios");

            AgregarCriterioFecha("Fecha de Creación");
            AgregarCriterioFecha("Fecha de Nacimiento");

            base.InicializarFormulario();

            MostrarOcultarElementos();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Mes);
        }

        private void ConfigurarAccesoSegunRol()
        {
            PuedeVer = SesionUsuario.TienePermiso("Socios", "Ver");
            PuedeNuevo = SesionUsuario.TienePermiso("Socios", "Crear");
            PuedeEditar = SesionUsuario.TienePermiso("Socios", "Editar");
            PuedeDesactivar = SesionUsuario.TienePermiso("Socios", "Desactivar");
            PuedeEspecial = false;

            btnNuevo.Visible = PuedeNuevo;
            AplicarPermisoFiltros(SesionUsuario.TienePermiso("Socios", "Filtro"));
        }

        protected override void CargarGrilla()
        {
            if (!PuedeVer) return;

            try
            {
                DataTable dt = _socioRepositorio.CargarDatos();
                if (dt != null)
                {
                    _dvSocios = dt.DefaultView;
                    dgvGrilla.DataSource = _dvSocios;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar los datos:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscaparLikeRowFilter(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;

            return texto
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        protected override void FiltrarDatos()
        {
            if (_dvSocios == null) return;

            string busqueda = EscaparLikeRowFilter(txtBuscar.Text.Trim());
            string estadoSel = ObtenerEstadoFiltroActual();
            string criterioFech = ObtenerCriterioFechaActual();

            List<string> filtros = new List<string>();

            if (!string.IsNullOrEmpty(busqueda))
            {
                filtros.Add($"(dni_socio LIKE '%{busqueda}%' OR nombre LIKE '%{busqueda}%' OR apellido LIKE '%{busqueda}%' OR telefono LIKE '%{busqueda}%')");
            }

            filtros.Add(estadoSel == "Inactivos" ? "estado = 'INACTIVO'" : "estado = 'ACTIVO'");

            string columnaFecha = criterioFech == "Fecha de Nacimiento" ? "fecha_nac" : "fecha_creacion";
            string filtroFechaSQL = ConstruirFiltroFechaSQL(columnaFecha);

            if (!string.IsNullOrEmpty(filtroFechaSQL))
            {
                filtros.Add(filtroFechaSQL);
                _dvSocios.Sort = $"{columnaFecha} DESC";
            }

            _dvSocios.RowFilter = string.Join(" AND ", filtros);
        }

        private void AsignarImagenSafe(Image nuevaImagen)
        {
            if (picFoto == null) return;
            Image anterior = picFoto.Image;
            picFoto.Image = nuevaImagen;
            anterior?.Dispose();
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

        protected override void LimpiarFormularioModal()
        {
            txtIdSocio.Clear(); txtDni.Clear(); txtNombre.Clear(); txtApellido.Clear(); txtTelefono.Clear();
            PrefijosTelefonicos.SeleccionarCodigo(cmbPrefijoPais, "+54");
            dtpFechaNacimiento.Value = DateTime.Today; txtDomicilio.Clear(); txtEmail.Text = "@";
            AsignarImagenSafe(null);

            ResetearArrayDeHuellas();
            Program.idSocioSeleccionado = -1;
            Program.isRegistering = (modoActual == ModoOperacion.Registrando);
            Program.isModifiying = false;
            Program.isIdentifying = false;
            txtDni.ReadOnly = false;

            MostrarOcultarElementos();

            _reactivandoDesdeModal = false;
        }

        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            base.AbrirModal(modo, titulo);
            txtDni.ReadOnly = false;

            if (modo == ModoOperacion.Modificando)
                _validador.ConfigurarModo(ModoValidacionModal.Edicion);
            else
                _validador.ConfigurarModo(ModoValidacionModal.Creacion);

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        protected override bool CargarDatosDeFilaSeleccionada()
        {
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                string estadoFila = drv["estado"]?.ToString() ?? string.Empty;

                if (string.Equals(estadoFila, "INACTIVO", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar un socio desactivado.\n\nPara editar sus datos, primero debe activarlo.",
                        "Socio Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                txtIdSocio.Text = drv["id_socio"]?.ToString() ?? "";
                txtDni.Text = drv["dni_socio"]?.ToString() ?? "";
                txtNombre.Text = drv["nombre"]?.ToString() ?? "";
                txtApellido.Text = drv["apellido"]?.ToString() ?? "";
                CargarTelefonoEnControles(drv["telefono"]?.ToString() ?? "");

                if (DateTime.TryParse(drv["fecha_nac"]?.ToString(), out DateTime fechaNac) &&
                    fechaNac >= dtpFechaNacimiento.MinDate && fechaNac <= dtpFechaNacimiento.MaxDate)
                {
                    dtpFechaNacimiento.Value = fechaNac;
                }
                else
                {
                    dtpFechaNacimiento.Value = DateTime.Today;
                }

                txtDomicilio.Text = drv["domicilio"]?.ToString() ?? "";
                txtEmail.Text = drv["email"]?.ToString() ?? "";

                if (drv["foto"] != DBNull.Value && drv["foto"] is byte[] bytesFoto)
                    CargarFotoDesdeBytes(bytesFoto);
                else
                    AsignarImagenSafe(null);

                if (int.TryParse(txtIdSocio.Text, out int idSocioSel))
                {
                    Program.idSocioSeleccionado = idSocioSel;
                    if (_metodo == "Lector de huellas")
                    {
                        bool tieneHuella = _socioRepositorio.VerificarSiYaTieneHuella(Program.idSocioSeleccionado);
                        btnBorrarHuella.Visible = tieneHuella;
                        btnRegistrarHuella.Visible = !tieneHuella;
                    }
                }
                return true;
            }

            MessageBox.Show("⚠️ Seleccione un socio de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Devuelve true solo si el usuario aceptó reactivar y se cargó el socio inactivo en el modal
        private bool VerificarYOfrecerReactivacion(string dniTexto)
        {
            if (_preguntandoReactivacion) return false;

            if (_socioRepositorio.VerificarEstadoDni(dniTexto) == 0)
            {
                _preguntandoReactivacion = true;
                try
                {
                    if (MessageBox.Show(
                        "ℹ️ Este documento pertenece a un socio dado de baja previamente.\n\n¿Desea REACTIVARLO y actualizar sus datos?",
                        "Socio Inactivo Detectado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        ReactivarSocioEnModal(dniTexto);
                        return true;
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

                if (_socioRepositorio.VerificarEstadoDni(dniTexto) == 0)
                {
                    MessageBox.Show(
                        "⚠️ Ya existe un socio inactivo con este documento.\n\nDebe reactivarlo o ingresar un documento diferente.",
                        "Documento Existente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtDni.Focus();
                    return false;
                }
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ReactivarSocioEnModal(string dni)
        {
            DataTable dtFuente = _dvSocios != null ? _dvSocios.Table : _socioRepositorio.CargarDatos();
            if (dtFuente == null) return;

            string dniSeguro = (dni ?? string.Empty).Replace("'", "''");
            DataRow[] rows = dtFuente.Select($"dni_socio = '{dniSeguro}'");
            if (rows.Length > 0)
            {
                DataRow row = rows[0];
                txtIdSocio.Text = row["id_socio"].ToString();
                txtDni.Text = row["dni_socio"].ToString();
                txtNombre.Text = row["nombre"].ToString();
                txtApellido.Text = row["apellido"].ToString();
                CargarTelefonoEnControles(row["telefono"]?.ToString() ?? "");
                txtDomicilio.Text = row["domicilio"]?.ToString() ?? "";
                txtEmail.Text = row["email"]?.ToString() ?? "";

                if (DateTime.TryParse(row["fecha_nac"]?.ToString(), out DateTime fechaNac) &&
                    fechaNac >= dtpFechaNacimiento.MinDate && fechaNac <= dtpFechaNacimiento.MaxDate)
                {
                    dtpFechaNacimiento.Value = fechaNac;
                }
                else
                {
                    dtpFechaNacimiento.Value = DateTime.Today;
                }

                if (row["foto"] != DBNull.Value && row["foto"] is byte[] bytesFoto)
                    CargarFotoDesdeBytes(bytesFoto);
                else
                    AsignarImagenSafe(null);

                modoActual = ModoOperacion.Modificando;
                _reactivandoDesdeModal = true;
                lblTituloModal.Text = "✏️ Reactivar y Editar Socio";
                btnGuardarModal.Text = "💾 Guardar Cambios";
                txtDni.ReadOnly = false;

                Program.idSocioSeleccionado = Convert.ToInt32(txtIdSocio.Text);
                MostrarOcultarElementos();

                if (_metodo == "Lector de huellas")
                {
                    bool tieneHuella = _socioRepositorio.VerificarSiYaTieneHuella(Program.idSocioSeleccionado);
                    btnBorrarHuella.Visible = tieneHuella;
                    btnRegistrarHuella.Visible = !tieneHuella;
                }

                _validador.ConfigurarModo(ModoValidacionModal.Edicion);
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

        private string ObtenerEmailLimpio()
        {
            string email = txtEmail.Text.Trim();
            return email == "@" ? string.Empty : email;
        }

        protected override void GuardarNueva()
        {
            string dni = txtDni.Text.Trim().ToUpperInvariant();
            byte[] huella = (_metodo == "Huella" || _metodo == "Lector de huellas") ? Program.HuellaTemplate : null;

            _socioRepositorio.GuardarSocio(
                dni,
                txtNombre.Text.Trim(),
                txtApellido.Text.Trim(),
                true,
                dtpFechaNacimiento.Value,
                ObtenerTelefonoCompleto(),
                txtDomicilio.Text.Trim(),
                ObtenerEmailLimpio(),
                huella,
                ObtenerBytesFoto());

            FinalizarAccionModal(null);

            if (_formContenedor != null)
            {
                _formContenedor.SeleccionarBotonMembresias();
                _formContenedor.AbrirFormMembresias(dni);
            }
        }

        protected override void GuardarEdicion()
        {
            int idSocio = Convert.ToInt32(txtIdSocio.Text);
            string dni = txtDni.Text.Trim().ToUpperInvariant();
            string nombreCompleto = $"{txtNombre.Text.Trim()} {txtApellido.Text.Trim()}";

            if (_reactivandoDesdeModal)
            {
                InfoMembresiaSocio mem = _socioRepositorio.ObtenerUltimaMembresiaSocio(idSocio);

                // Caso 4: Tiene membresía vigente -> requiere caja abierta y reactiva membresía + cuota
                if (mem != null && mem.EstaVigentePorFecha)
                {
                    if (SesionUsuario.IdSesionCaja <= 0)
                    {
                        MessageBox.Show(
                            "🔐 Este socio tiene una membresía vigente cuya cuota asociada debe reactivarse en Caja, pero no hay una sesión de caja abierta.\n\nAbra una sesión de caja primero.",
                            "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (MessageBox.Show(
                        $"⚠️ El socio {nombreCompleto} tenía una membresía '{mem.TipoMembresia}' activa (vigente hasta el {mem.FechaFin:dd/MM/yyyy}).\n\n" +
                        "Al reactivarlo, se reactivarán también su membresía y su cuota asociada.\n\n¿Desea continuar?",
                        "Confirmar Reactivación con Membresía Vigente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    {
                        return;
                    }

                    bool okDatos = _socioRepositorio.ModificarSocio(
                        idSocio, dni, txtNombre.Text.Trim(), txtApellido.Text.Trim(), true,
                        dtpFechaNacimiento.Value, ObtenerTelefonoCompleto(), txtDomicilio.Text.Trim(),
                        ObtenerEmailLimpio(), ObtenerBytesFoto());

                    if (okDatos)
                    {
                        _socioRepositorio.ActivarSocio(idSocio, reactivarMembresiaVigente: true, idSesionCaja: SesionUsuario.IdSesionCaja, dniEmpleado: SesionUsuario.Dni);
                        FinalizarAccionModal(null);
                    }
                    return;
                }

                // Caso 3: Tiene membresía vencida -> activa al socio y advierte que debe renovar
                bool ok = _socioRepositorio.ModificarSocio(
                    idSocio, dni, txtNombre.Text.Trim(), txtApellido.Text.Trim(), true,
                    dtpFechaNacimiento.Value, ObtenerTelefonoCompleto(), txtDomicilio.Text.Trim(),
                    ObtenerEmailLimpio(), ObtenerBytesFoto());

                if (ok)
                {
                    FinalizarAccionModal(null);
                    if (mem != null && !mem.EstaVigentePorFecha)
                    {
                        MessageBox.Show(
                            $"ℹ️ El socio {nombreCompleto} fue reactivado, pero su membresía '{mem.TipoMembresia}' está VENCIDA (venció el {mem.FechaFin:dd/MM/yyyy}).\n\nRecuerde renovarla desde el módulo de Membresías.",
                            "Renovación Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                return;
            }

            // Edición normal de un socio ya activo
            bool exito = _socioRepositorio.ModificarSocio(
                idSocio,
                dni,
                txtNombre.Text.Trim(),
                txtApellido.Text.Trim(),
                true,
                dtpFechaNacimiento.Value,
                ObtenerTelefonoCompleto(),
                txtDomicilio.Text.Trim(),
                ObtenerEmailLimpio(),
                ObtenerBytesFoto());

            if (exito) FinalizarAccionModal(null);
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0 || !(dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv))
            {
                MessageBox.Show("⚠️ Por favor seleccione un socio de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSocio = Convert.ToInt32(drv["id_socio"]);
            string nombreSocio = $"{drv["nombre"]} {drv["apellido"]}";

            InfoMembresiaSocio mem = _socioRepositorio.ObtenerUltimaMembresiaSocio(idSocio);

            // Caso 4: El socio tenía una membresía aún vigente que fue desactivada
            if (mem != null && mem.EstaVigentePorFecha)
            {
                if (SesionUsuario.IdSesionCaja <= 0)
                {
                    MessageBox.Show(
                        "🔐 Este socio tiene una membresía vigente cuya cuota asociada debe reactivarse en Caja, pero no hay una sesión de caja abierta.\n\nAbra una sesión de caja primero.",
                        "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show(
                    $"⚠️ El socio {nombreSocio} tenía una membresía '{mem.TipoMembresia}' activa (vigente hasta el {mem.FechaFin:dd/MM/yyyy}).\n\n" +
                    "Al activarlo, se reactivarán también su membresía y su cuota asociada.\n\n¿Desea continuar?",
                    "Confirmar Activación con Membresía Vigente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _socioRepositorio.ActivarSocio(idSocio, reactivarMembresiaVigente: true, idSesionCaja: SesionUsuario.IdSesionCaja, dniEmpleado: SesionUsuario.Dni);
                    CargarGrilla();
                }
                return;
            }

            // Caso 3: El socio tenía una membresía vencida
            if (mem != null && !mem.EstaVigentePorFecha)
            {
                if (MessageBox.Show(
                    $"ℹ️ El socio {nombreSocio} tiene su membresía '{mem.TipoMembresia}' VENCIDA (venció el {mem.FechaFin:dd/MM/yyyy}).\n\n" +
                    "Se activará el socio, pero deberá renovar su membresía para que pueda ingresar.\n\n¿Desea activar al socio?",
                    "Activar Socio con Membresía Vencida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _socioRepositorio.ActivarSocio(idSocio, reactivarMembresiaVigente: false);
                    CargarGrilla();
                    MessageBox.Show("⚠️ Recuerde renovar la membresía de este socio desde el módulo de Membresías.", "Renovación Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            // Socio sin membresías previas
            if (MessageBox.Show($"⚠️ ¿Confirma que desea ACTIVAR al socio: {nombreSocio}?", "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _socioRepositorio.ActivarSocio(idSocio, reactivarMembresiaVigente: false);
                CargarGrilla();
            }
        }

        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0 || !(dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv))
            {
                MessageBox.Show("⚠️ Por favor seleccione un socio de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idSocio = Convert.ToInt32(drv["id_socio"]);
            string nombreSocio = $"{drv["nombre"]} {drv["apellido"]}";

            // Caso 2: Socio con membresía activa -> advierte que se desactivará todo (sin opción de conservarla)
            if (_socioRepositorio.TieneMembresiaActiva(idSocio))
            {
                if (MessageBox.Show(
                    $"⚠️ ATENCIÓN: El socio {nombreSocio} posee una membresía actualmente activa.\n\n" +
                    "Si decide desactivarlo, se desactivarán también su membresía vigente y su cuota asociada (conservando el historial anterior).\n\n" +
                    "¿Desea desactivar al socio y su membresía?",
                    "Membresía Activa Detectada", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _socioRepositorio.DesactivarSocio(idSocio, desactivarFinanzas: true, dniEmpleado: SesionUsuario.Dni);
                    CargarGrilla();
                }
                return;
            }

            // Caso 1: Socio con membresía inactiva o sin membresía -> se desactiva sin más
            if (MessageBox.Show($"⚠️ ¿Confirma que desea DESACTIVAR al socio: {nombreSocio}?", "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _socioRepositorio.DesactivarSocio(idSocio, desactivarFinanzas: false, dniEmpleado: SesionUsuario.Dni);
                CargarGrilla();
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

        private void MostrarOcultarElementos()
        {
            _metodo = Properties.Settings.Default.MetodoVerificacion;
            if (string.IsNullOrEmpty(_metodo)) _metodo = "Lector de huellas";

            bool usaHuella = !string.Equals(_metodo, "Teclado", StringComparison.OrdinalIgnoreCase)
                             && !string.Equals(_metodo, "Teclado numérico", StringComparison.OrdinalIgnoreCase);

            btnRegistrarHuella.Visible = usaHuella && modoActual == ModoOperacion.Registrando;
            btnBorrarHuella.Visible = usaHuella && modoActual == ModoOperacion.Modificando;
            btnCancelarRegHuella.Visible = false;
            picHuella.Visible = usaHuella;
            lblHuella.Visible = usaHuella;
            lblResultadoHuella.Visible = usaHuella;
        }

        private void ResetearArrayDeHuellas()
        {
            Program.RegisterCount = 0;
            Program.REGISTER_FINGER_COUNT = 3;
            if (Program.RegTmps != null)
            {
                Program.RegTmps = new byte[Program.REGISTER_FINGER_COUNT][];
                for (int i = 0; i < Program.REGISTER_FINGER_COUNT; i++) Program.RegTmps[i] = new byte[2048];
            }
            Program.CapTmp = new byte[2048];
            Program.HuellaTemplate = null;
        }

        private void BtnRegistrarHuella_Click(object sender, EventArgs e)
        {
            try
            {
                Program.isRegistering = (Program.idSocioSeleccionado == -1);
                Program.isModifiying = !Program.isRegistering;
                btnGuardarModal.Enabled = false;
                btnCancelarModal.Enabled = false;
                btnRegistrarHuella.Enabled = false;
                btnCancelarRegHuella.Visible = true;
                btnBorrarHuella.Visible = false;
                lblResultadoHuella.Text = $"Presione el mismo dedo {Program.REGISTER_FINGER_COUNT} veces";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al intentar registrar la huella:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelarRegHuella_Click(object sender, EventArgs e)
        {
            lblResultadoHuella.Text = "";
            btnRegistrarHuella.Visible = true;
            btnRegistrarHuella.Enabled = true;
            btnCancelarRegHuella.Visible = false;
            btnGuardarModal.Enabled = true;
            btnCancelarModal.Enabled = true;
            AsignarImagenSafe(null);
            ResetearArrayDeHuellas();
            Program.isRegistering = false;
            Program.isModifiying = false;
        }

        private void BtnBorrarHuella_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea borrar la huella?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Program.idSocioSeleccionado > 0 && _socioRepositorio.ResetearHuella(Program.idSocioSeleccionado))
                {
                    btnRegistrarHuella.Visible = true;
                    btnBorrarHuella.Visible = false;
                    MessageBox.Show("✨ La huella ha sido borrada exitosamente. Regístrela nuevamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnRegistrarHuella_Click(null, EventArgs.Empty);
                }
            }
        }

        private void FormatearNombres_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && !string.IsNullOrWhiteSpace(txt.Text))
                txt.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt.Text.Trim().ToLower());
        }
    }
}