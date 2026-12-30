using Control_Gym.Capa_de_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmMembresias : FrmBaseCRUD
    {
        private const int MAX_EDICIONES_MEMBRESIA_MES = 3;
        private const int MAX_EDICIONES_EMPLEADO_MES = 10;
        private const int MAX_DIAS_CORRECCION_FECHA = 3;
        private readonly MembresiaRepositorio membresiaRepo = new MembresiaRepositorio();
        private readonly SocioRepositorio socioRepo = new SocioRepositorio();
        private readonly TipoMembresiaRepositorio tipoMembresiaRepo = new TipoMembresiaRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private int idSocioActual = -1;
        private int _codTipoOriginalEdicion = -1;
        private bool esRenovacion = false;
        private DataView _dvMembresias;
        private string _dniSocioTemp = string.Empty;
        private DateTime _fechaInicioMembresia = DateTime.Today;
        private DateTime _fechaInicioOriginalEdicion = DateTime.Today;
        private DateTime _fechaFinMembresia = DateTime.Today;
        private bool _actualizandoRango = false;
        private int _diasRestantesRenovacion = 0;
        private bool _viendoHistorialCambios = false;
        private DataView _dvHistorial;

        public FrmMembresias()
        {
            InitializeComponent();

            txtDniMembresia.Mask = string.Empty;
            txtDniMembresia.MaxLength = 20;
            txtDniMembresia.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            ConfigurarValidacionModal();
            this.BackColorChanged += (s, e) =>
            {
                _validador.ReaplicarColoresTema();
                ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
            };
        }

        private void ConfigurarValidacionModal()
        {
            _validador.RegistrarDni(
                txtDniMembresia,
                esDuplicado: dni =>
                {
                    if (modoActual != ModoOperacion.Registrando)
                        return false;

                    int estadoSocio = socioRepo.VerificarEstadoDni(dni);
                    if (estadoSocio != 1) // -1: no existe, 0: desactivado
                        return true;

                    int idSocio = socioRepo.TraerIdSocioPorDni(dni);
                    if (idSocio <= 0)
                        return true;

                    if (membresiaRepo.SocioTieneMembresiaActiva(idSocio))
                        return true;

                    if (membresiaRepo.SocioTieneMembresiaInactiva(idSocio, out _))
                        return true;

                    return false;
                },
                mensajeDuplicado: "⚠️ El socio no existe, está desactivado o ya posee una membresía registrada."
            );

            _validador.RegistrarCombo(cbTipoMembresia, "un tipo de membresía", obligatorio: true);
            _validador.RegistrarCombo(cbMedioPago, "un medio de pago", obligatorio: true);

            _validador.RegistrarCampoPersonalizado(
                lblDiaInicio,
                validadorPersonalizado: () =>
                {
                    if (modoActual == ModoOperacion.Modificando && !esRenovacion)
                    {
                        return Math.Abs((_fechaInicioMembresia.Date - _fechaInicioOriginalEdicion.Date).TotalDays) <= MAX_DIAS_CORRECCION_FECHA;
                    }
                    return true;
                },
                mensajeInvalido: $"La fecha de inicio solo puede corregirse con un margen máximo de ±{MAX_DIAS_CORRECCION_FECHA} días respecto a la fecha original.",
                ocultarEstadoValido: true,
                obtenerSnapshotValor: () => $"{_fechaInicioMembresia:yyyy-MM-dd}|{_fechaFinMembresia:yyyy-MM-dd}"
            );

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private void BtnFecha_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            if (btn.Name == "btnDiaInicioAnt") CambiarFecha(-1, 0);
            else if (btn.Name == "btnDiaInicioSig") CambiarFecha(1, 0);
            else if (btn.Name == "btnMesInicioAnt") CambiarFecha(0, -1);
            else if (btn.Name == "btnMesInicioSig") CambiarFecha(0, 1);
        }

        private void CambiarFecha(int dias, int meses)
        {
            _fechaInicioMembresia = _fechaInicioMembresia.AddDays(dias).AddMonths(meses);
            ActualizarTextosSelector();
        }

        private void ActualizarTextosSelector()
        {
            _actualizandoRango = true;
            CultureInfo cultura = new CultureInfo("es-ES");

            int diasNuevos = 30;

            if (cbTipoMembresia.SelectedItem is DataRowView filaSeleccionada &&
                filaSeleccionada.Row.Table.Columns.Contains("cantidad_dias") &&
                filaSeleccionada["cantidad_dias"] != DBNull.Value)
            {
                diasNuevos = Convert.ToInt32(filaSeleccionada["cantidad_dias"]);
            }
            else if (cbTipoMembresia.DataSource is DataTable dtTipos &&
                     cbTipoMembresia.SelectedValue != null &&
                     int.TryParse(cbTipoMembresia.SelectedValue.ToString(), out int codTipoSel))
            {
                DataRow fila = dtTipos.AsEnumerable()
                    .FirstOrDefault(r => Convert.ToInt32(r["cod_tipo_membresia"]) == codTipoSel);
                if (fila != null && fila.Table.Columns.Contains("cantidad_dias") && fila["cantidad_dias"] != DBNull.Value)
                {
                    diasNuevos = Convert.ToInt32(fila["cantidad_dias"]);
                }
            }

            int diasTotales = diasNuevos + (esRenovacion ? _diasRestantesRenovacion : 0);

            _fechaFinMembresia = _fechaInicioMembresia.AddDays(diasTotales > 0 ? diasTotales - 1 : 0);

            lblDiaInicio.Text = _fechaInicioMembresia.ToString("dd");
            lblMesInicio.Text = cultura.TextInfo.ToTitleCase(_fechaInicioMembresia.ToString("MMMM", cultura));
            lblDiaFin.Text = _fechaFinMembresia.ToString("dd");
            lblMesFin.Text = cultura.TextInfo.ToTitleCase(_fechaFinMembresia.ToString("MMMM", cultura));
            _actualizandoRango = false;

            _validador.RevalidarControl(lblDiaInicio);
        }

        private void CbTipoMembresia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_actualizandoRango) ActualizarTextosSelector();
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e) => FiltrarDatos();
        private void txtDniMembresia_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtDniMembresia);

        private void txtDniMembresia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void txtDniMembresia_Click(object sender, EventArgs e)
        {
            if (txtDniMembresia.ReadOnly)
                MessageBox.Show("ℹ️ No se puede modificar el documento en modo edición/renovación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void RegistrarNuevaMembresiaDesdeSocio(string dniSocio)
        {
            this._dniSocioTemp = (dniSocio ?? string.Empty).Trim().ToUpperInvariant();
            MessageBox.Show("✨ ¡Socio registrado exitosamente!\n\nPor favor, asigne una membresía inicial para completar el alta del socio.", "Paso 2: Asignar Membresía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnNuevo.PerformClick();
        }

        public void RenovarMembresiaDesdeSocio(string dniSocio)
        {
            string dniLimpio = (dniSocio ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(dniLimpio)) return;

            // Si estaba en historial, volvemos a la vista normal
            if (_viendoHistorialCambios)
                BtnHistorialCambios_Click(null, EventArgs.Empty);

            // Aseguramos datos actualizados y filtro Inactivos sin restricción de mes
            CargarGrilla();
            LimpiarFiltros();
            EstadoActivoSeleccionado = false;
            btnDesactivar.Text = "✅ Activar";
            btnDesactivar.Tag = "Activar";
            TemaManager.AplicarTemaAControl(btnDesactivar);
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);

            txtBuscar.Text = dniLimpio;
            FiltrarDatos();

            if (dgvGrilla.Rows.Count > 0)
            {
                dgvGrilla.ClearSelection();
                dgvGrilla.Rows[0].Selected = true;
                BtnRenovar_Click(null, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "⚠️ No se encontró la membresía vencida del socio en la grilla.\n\nFiltre por 'Inactivos' y búsquelo manualmente para renovarla.",
                    "Membresía no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public override void InicializarFormulario()
        {
            if (_viendoHistorialCambios)
            {
                _viendoHistorialCambios = false;
                lblTituloModulo.Text = "📅 MEMBRESÍAS";
                lblFiltroEstadoBase.Visible = true;
                tlpFiltroEstado.Visible = true;
                RestaurarColumnasMembresias();
            }

            CargarCombos();
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: true, nombreEntidadPlural: "membresías");

            AgregarCriterioFecha("Fecha de Inicio");
            AgregarCriterioFecha("Fecha de Vencimiento");

            ConfigurarAccesoSegunRol();

            btnEspecial.Text = "🔄 Renovar";
            btnEspecial.Click -= BtnRenovar_Click;
            btnEspecial.Click += BtnRenovar_Click;

            btnAdministrarExtra.Text = "📋 Historial de Cambios";
            btnAdministrarExtra.Visible = SesionUsuario.EsAdministrador;
            btnAdministrarExtra.Click -= BtnHistorialCambios_Click;
            btnAdministrarExtra.Click += BtnHistorialCambios_Click;

            base.InicializarFormulario();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Mes);
        }

        private void ConfigurarAccesoSegunRol()
        {
            PuedeVer = SesionUsuario.TienePermiso("Membresías", "Ver");
            PuedeNuevo = SesionUsuario.TienePermiso("Membresías", "Crear");
            PuedeEditar = SesionUsuario.TienePermiso("Membresías", "Editar");
            PuedeDesactivar = SesionUsuario.TienePermiso("Membresías", "Desactivar");
            PuedeEspecial = SesionUsuario.TienePermiso("Membresías", "Especial");

            btnNuevo.Visible = PuedeNuevo;

            AplicarPermisoFiltros(SesionUsuario.TienePermiso("Membresías", "Filtro"));
        }

        protected override void CargarGrilla()
        {
            if (!PuedeVer) return;

            try
            {
                if (dgvGrilla.AutoGenerateColumns)
                    RestaurarColumnasMembresias();

                DataTable tablaMembresias = membresiaRepo.ObtenerTodos();
                if (tablaMembresias != null)
                {
                    _dvMembresias = new DataView(tablaMembresias);
                    dgvGrilla.DataSource = _dvMembresias;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar la grilla:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void LimpiarFiltros()
        {
            base.LimpiarFiltros();
            if (cboFiltro.Items.Count > 0) cboFiltro.SelectedIndex = 0;
        }

        protected override void FiltrarDatos()
        {
            if (_viendoHistorialCambios)
            {
                if (_dvHistorial == null) return;

                string q = txtBuscar.Text.Trim().Replace("'", "''");
                List<string> filtrosHist = new List<string>();

                if (!string.IsNullOrEmpty(q))
                    filtrosHist.Add($"(dni_socio LIKE '%{q}%' OR socio LIKE '%{q}%' OR empleado LIKE '%{q}%' OR detalle LIKE '%{q}%')");

                string filtroFechaHist = ConstruirFiltroFechaSQL("fecha_edicion");
                if (!string.IsNullOrEmpty(filtroFechaHist))
                    filtrosHist.Add(filtroFechaHist);

                _dvHistorial.RowFilter = string.Join(" AND ", filtrosHist);
                return;
            }

            if (_dvMembresias == null) return;

            string busqueda = txtBuscar.Text.Trim().Replace("'", "''");
            string estadoSel = ObtenerEstadoFiltroActual();
            string criterioFech = ObtenerCriterioFechaActual();
            string tipoSel = cboFiltro.SelectedItem?.ToString() ?? "Todos";

            List<string> filtros = new List<string>();

            if (!string.IsNullOrEmpty(busqueda))
                filtros.Add($"(Convert(dni_socio, 'System.String') LIKE '%{busqueda}%' OR nombre_completo LIKE '%{busqueda}%')");

            if (tipoSel != "Todos")
                filtros.Add($"tipo_membresia = '{tipoSel.Replace("'", "''")}'");

            string filtroEstado = estadoSel == "Inactivos" ? "estado = false" : "estado = true";
            filtros.Add(filtroEstado);

            string columnaFecha = criterioFech == "Fecha de Vencimiento" ? "fecha_fin" : "fecha_inicio";
            string filtroFechaSQL = ConstruirFiltroFechaSQL(columnaFecha);

            if (!string.IsNullOrEmpty(filtroFechaSQL))
            {
                filtros.Add(filtroFechaSQL);
                _dvMembresias.Sort = $"{columnaFecha} DESC";
            }

            _dvMembresias.RowFilter = string.Join(" AND ", filtros);
        }

        private void CargarComboTiposModal(int? codTipoIncluirSiInactivo = null)
        {
            _actualizandoRango = true;
            try
            {
                DataTable dtActivos = tipoMembresiaRepo.ObtenerActivos();

                if (codTipoIncluirSiInactivo.HasValue && codTipoIncluirSiInactivo.Value > 0 && dtActivos != null)
                {
                    bool yaExiste = dtActivos.AsEnumerable()
                        .Any(r => Convert.ToInt32(r["cod_tipo_membresia"]) == codTipoIncluirSiInactivo.Value);

                    if (!yaExiste)
                    {
                        DataTable dtTodos = tipoMembresiaRepo.ObtenerTodos();
                        DataRow filaInactiva = dtTodos?.AsEnumerable()
                            .FirstOrDefault(r => Convert.ToInt32(r["cod_tipo_membresia"]) == codTipoIncluirSiInactivo.Value);

                        if (filaInactiva != null)
                            dtActivos.ImportRow(filaInactiva);
                    }
                }

                cbTipoMembresia.DataSource = dtActivos;
                cbTipoMembresia.DisplayMember = "nombre";
                cbTipoMembresia.ValueMember = "cod_tipo_membresia";

                if (cbTipoMembresia.Items.Count > 0)
                    cbTipoMembresia.SelectedIndex = 0;
            }
            finally
            {
                _actualizandoRango = false;
            }
        }

        private void CargarCombos()
        {
            CargarComboTiposModal();

            DataTable dtTipos = tipoMembresiaRepo.ObtenerTodos();
            cboFiltro.Items.Clear();
            cboFiltro.Items.Add("Todos");
            if (dtTipos != null)
            {
                foreach (DataRow row in dtTipos.Rows)
                    cboFiltro.Items.Add(row["nombre"].ToString());
            }
            cboFiltro.SelectedIndex = 0;
        }

        protected override void LimpiarFormularioModal()
        {
            txtCodMembresia.Clear();
            txtDniMembresia.Clear();
            CargarComboTiposModal();
            if (cbTipoMembresia.Items.Count > 0) cbTipoMembresia.SelectedIndex = 0;
            if (cbMedioPago.Items.Count > 0) cbMedioPago.SelectedIndex = 0;
            idSocioActual = -1;
            _codTipoOriginalEdicion = -1;
            esRenovacion = false;
            _diasRestantesRenovacion = 0;
        }

        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            // 🛡️ Bloqueo temprano antes de abrir modal en Edición Directa
            if (modo == ModoOperacion.Modificando && !esRenovacion && int.TryParse(txtCodMembresia.Text, out int codMem))
            {
                if (idSocioActual > 0 && !socioRepo.SocioEstaActivo(idSocioActual))
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar esta membresía porque el socio se encuentra DESACTIVADO.\n\nPrimero debe activar al socio desde el módulo de Socios.",
                        "Socio Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow datosOrig = membresiaRepo.ObtenerDatosMembresia(codMem);
                if (datosOrig != null)
                {
                    bool estaActiva = datosOrig["estado"] != DBNull.Value && Convert.ToBoolean(datosOrig["estado"]);
                    DateTime fechaFinOrig = Convert.ToDateTime(datosOrig["fecha_fin"]);

                    if (!estaActiva || fechaFinOrig.Date < DateTime.Today)
                    {
                        MessageBox.Show(
                            "⚠️ Esta membresía está VENCIDA o INACTIVA.\n\nNo se puede usar 'Editar' para reactivarla o extenderla; debe usar el botón '🔄 Renovar'.",
                            "Edición Bloqueada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (membresiaRepo.ContarEdicionesMes(codMem) >= MAX_EDICIONES_MEMBRESIA_MES)
                    {
                        MessageBox.Show($"🚫 LÍMITE ALCANZADO\n\nEsta membresía ya alcanzó el máximo de {MAX_EDICIONES_MEMBRESIA_MES} ediciones permitidas este mes.", "Bloqueo Anti-Fraude", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (membresiaRepo.ContarEdicionesEmpleadoMes(SesionUsuario.Dni) >= MAX_EDICIONES_EMPLEADO_MES)
                    {
                        MessageBox.Show($"🚫 LÍMITE DE USUARIO ALCANZADO\n\nYa realizaste el máximo de {MAX_EDICIONES_EMPLEADO_MES} ediciones de membresías permitidas en el mes.", "Bloqueo Anti-Fraude", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            base.AbrirModal(modo, titulo);
            if (modo == ModoOperacion.Registrando)
            {
                txtDniMembresia.ReadOnly = false;
                cbTipoMembresia.Enabled = true;
                cbMedioPago.Enabled = true;

                _fechaInicioMembresia = DateTime.Today;
                _fechaInicioOriginalEdicion = DateTime.Today;
                ActualizarTextosSelector();

                if (!string.IsNullOrEmpty(_dniSocioTemp))
                {
                    txtDniMembresia.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                    txtDniMembresia.Text = _dniSocioTemp;
                }

                _validador.ConfigurarModo(ModoValidacionModal.Creacion);
            }
            else
            {
                txtDniMembresia.ReadOnly = true;

                if (esRenovacion)
                {
                    cbTipoMembresia.Enabled = true;
                    cbMedioPago.Enabled = true;
                    btnGuardarModal.Text = "🔄 Renovar";
                    btnGuardarModal.Tag = "Renovar";
                    _validador.ConfigurarModo(ModoValidacionModal.Creacion);
                }
                else
                {
                    cbTipoMembresia.Enabled = true;
                    cbMedioPago.Enabled = true;
                    btnGuardarModal.Text = "💾 Guardar Edición";
                    btnGuardarModal.Tag = "Primario";
                    _validador.ConfigurarModo(ModoValidacionModal.Edicion);
                }
            }

            TemaManager.AplicarTemaGlobal(pnlModalFooter);
            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        protected override void OcultarModal()
        {
            base.OcultarModal();
            _dniSocioTemp = string.Empty;
        }

        protected override bool CargarDatosDeFilaSeleccionada()
        {
            esRenovacion = false;
            _diasRestantesRenovacion = 0;

            if (dgvGrilla.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dgvGrilla.SelectedRows[0];
                txtCodMembresia.Text = fila.Cells["cod_membresia"].Value?.ToString() ?? "";
                txtDniMembresia.Text = fila.Cells["dni_socio"].Value?.ToString() ?? "";
                idSocioActual = Convert.ToInt32(fila.Cells["id_socio"].Value);

                _codTipoOriginalEdicion = int.TryParse(fila.Cells["cod_tipo_membresia"].Value?.ToString(), out int codTipoFila)
                    ? codTipoFila
                    : -1;

                CargarComboTiposModal(_codTipoOriginalEdicion > 0 ? (int?)_codTipoOriginalEdicion : null);

                _actualizandoRango = true;
                try
                {
                    if (_codTipoOriginalEdicion > 0)
                        cbTipoMembresia.SelectedValue = _codTipoOriginalEdicion;
                    else
                        cbTipoMembresia.Text = fila.Cells["tipo_membresia"].Value?.ToString() ?? "";
                }
                finally
                {
                    _actualizandoRango = false;
                }

                if (cbMedioPago.Items.Count > 0 && cbMedioPago.SelectedIndex < 0)
                    cbMedioPago.SelectedIndex = 0;

                if (int.TryParse(txtCodMembresia.Text, out int codMem))
                {
                    DataRow datosMem = membresiaRepo.ObtenerDatosMembresia(codMem);
                    string medioPagoActual = datosMem?["medio_pago"]?.ToString()?.Trim() ?? string.Empty;
                    if (!string.IsNullOrEmpty(medioPagoActual))
                    {
                        for (int i = 0; i < cbMedioPago.Items.Count; i++)
                        {
                            string itemText = cbMedioPago.Items[i]?.ToString() ?? string.Empty;
                            if (string.Equals(itemText, medioPagoActual, StringComparison.OrdinalIgnoreCase) ||
                                itemText.EndsWith(medioPagoActual, StringComparison.OrdinalIgnoreCase))
                            {
                                cbMedioPago.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }

                if (DateTime.TryParse(fila.Cells["fecha_inicio"].Value?.ToString(), out DateTime fInicio))
                {
                    _fechaInicioMembresia = fInicio;
                    _fechaInicioOriginalEdicion = fInicio.Date;
                    ActualizarTextosSelector();
                }
                return true;
            }
            MessageBox.Show("⚠️ Seleccione un registro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        protected override bool ValidarCamposModal()
        {
            string dniLimpio = txtDniMembresia.Text.Trim().ToUpperInvariant();
            bool formatoDocValido = dniLimpio.Length >= 5 &&
                                    dniLimpio.Length <= 20 &&
                                    dniLimpio.Any(char.IsDigit) &&
                                    dniLimpio.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-');

            if (modoActual == ModoOperacion.Registrando && formatoDocValido)
            {
                int estadoSocio = socioRepo.VerificarEstadoDni(dniLimpio);

                if (estadoSocio == -1)
                {
                    _validador.RevalidarControl(txtDniMembresia);
                    txtDniMembresia.Focus();
                    MessageBox.Show("⚠️ El socio no existe en el sistema.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                if (estadoSocio == 0)
                {
                    _validador.RevalidarControl(txtDniMembresia);
                    txtDniMembresia.Focus();
                    MessageBox.Show(
                        "⚠️ Este socio se encuentra DESACTIVADO.\n\nPara asignarle o reactivar una membresía, primero debe activarlo desde el módulo de Socios.",
                        "Socio Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                idSocioActual = socioRepo.TraerIdSocioPorDni(dniLimpio);

                if (membresiaRepo.SocioTieneMembresiaActiva(idSocioActual))
                {
                    _validador.RevalidarControl(txtDniMembresia);
                    MessageBox.Show(
                        "⚠️ Este socio ya tiene una membresía activa.\n\nPara extender su plazo debe usar el botón '🔄 Renovar'.",
                        "Membresía Activa Detectada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                if (membresiaRepo.SocioTieneMembresiaInactiva(idSocioActual, out _))
                {
                    _validador.RevalidarControl(txtDniMembresia);
                    MessageBox.Show(
                        "⚠️ Este socio tiene una membresía vencida o inactiva.\n\nPara activarla nuevamente debe usar el botón '🔄 Renovar'.",
                        "Membresía Vencida Detectada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cbTipoMembresia.SelectedValue == null ||
                !int.TryParse(cbTipoMembresia.SelectedValue.ToString(), out int codTipoSeleccionado) ||
                codTipoSeleccionado <= 0)
            {
                MessageBox.Show("⚠️ No hay un tipo de membresía activo seleccionado.", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bool exigeTipoActivo = (modoActual == ModoOperacion.Registrando || esRenovacion || codTipoSeleccionado != _codTipoOriginalEdicion);
            if (exigeTipoActivo && !tipoMembresiaRepo.EstaActivo(codTipoSeleccionado))
            {
                MessageBox.Show("⚠️ El tipo de membresía seleccionado se encuentra desactivado.", "Tipo de Membresía Inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idSocioActual == -1)
            {
                MessageBox.Show("⚠️ El socio no existe.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (!esRenovacion && !socioRepo.SocioEstaActivo(idSocioActual))
            {
                MessageBox.Show(
                    "⚠️ El socio seleccionado se encuentra DESACTIVADO.\n\nPrimero debe activarlo desde el módulo de Socios.",
                    "Socio Desactivado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if ((modoActual == ModoOperacion.Registrando || esRenovacion) && SesionUsuario.IdSesionCaja <= 0)
            {
                MessageBox.Show("🔐 Abra una sesión de caja primero.", "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnRenovar_Click(object sender, EventArgs e)
        {
            if (CargarDatosDeFilaSeleccionada())
            {
                DataGridViewRow fila = dgvGrilla.SelectedRows[0];
                int diasRestantes = 0;

                bool estaActiva = true;
                if (fila.DataBoundItem is DataRowView drv && drv.Row.Table.Columns.Contains("estado") && drv["estado"] != DBNull.Value)
                {
                    estaActiva = Convert.ToBoolean(drv["estado"]);
                }

                if (!estaActiva && membresiaRepo.SocioTieneMembresiaActiva(idSocioActual))
                {
                    MessageBox.Show(
                        "🚫 Este socio ya posee otra membresía ACTIVA.\n\nPara renovar, seleccione directamente su membresía activa actual.",
                        "Membresía Activa Existente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (estaActiva && DateTime.TryParse(fila.Cells["fecha_fin"].Value?.ToString(), out DateTime fechaFin))
                {
                    if (fechaFin.Date > DateTime.Today)
                    {
                        diasRestantes = (fechaFin.Date - DateTime.Today).Days;
                        string tipoMembresia = fila.Cells["tipo_membresia"].Value?.ToString() ?? "Actual";

                        DialogResult respuesta = MessageBox.Show(
                            $"ℹ️ Este socio tiene una membresía '{tipoMembresia}' a la cual le quedan {diasRestantes} {(diasRestantes == 1 ? "día" : "días")}.\n\n" +
                            $"Si continúa, esos {diasRestantes} {(diasRestantes == 1 ? "día" : "días")} se sumarán a la nueva membresía.\n\n" +
                            "¿Desea renovar anticipadamente?",
                            "Renovación Anticipada",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (respuesta != DialogResult.Yes)
                            return;
                    }
                }

                esRenovacion = true;
                _diasRestantesRenovacion = diasRestantes;
                _fechaInicioMembresia = DateTime.Today;

                // En renovación solo se permiten planes actualmente activos
                CargarComboTiposModal();
                _actualizandoRango = true;
                try
                {
                    if (_codTipoOriginalEdicion > 0 && tipoMembresiaRepo.EstaActivo(_codTipoOriginalEdicion))
                        cbTipoMembresia.SelectedValue = _codTipoOriginalEdicion;
                }
                finally
                {
                    _actualizandoRango = false;
                }

                ActualizarTextosSelector();

                AbrirModal(ModoOperacion.Modificando, "🔄 Renovar Membresía");
            }
        }

        private void DgvGrilla_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MetodosReutilizables.FormatearColumnaDinero(dgvGrilla, e, "precio", null, false, "$");

            if (dgvGrilla.Columns[e.ColumnIndex].Name == "fecha_fin" && e.Value != null)
            {
                if (DateTime.TryParse(e.Value.ToString(), out DateTime fechaFin))
                {
                    TimeSpan diferencia = fechaFin - DateTime.Now;
                    e.CellStyle.Font = TemaManager.ObtenerFuenteEscalada(dgvGrilla, 0f, FontStyle.Bold);
                    if (diferencia.TotalDays < -1) e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);
                    else if (diferencia.TotalDays <= 5) e.CellStyle.ForeColor = Color.FromArgb(249, 115, 22);
                    else e.CellStyle.ForeColor = Color.FromArgb(34, 197, 94);
                }
            }
        }

        protected override void GuardarNueva()
        {
            int codTipo = Convert.ToInt32(cbTipoMembresia.SelectedValue);

            if (membresiaRepo.TieneTipoMembresia(idSocioActual, codTipo))
            {
                MessageBox.Show(
                    "⚠️ El socio ya tiene una membresía ACTIVA de este tipo.\n\nSi desea extender su plazo anticipadamente, debe usar el botón '🔄 Renovar'.",
                    "Membresía Existente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (membresiaRepo.Guardar(codTipo, idSocioActual, _fechaInicioMembresia, _fechaFinMembresia, SesionUsuario.IdSesionCaja, SesionUsuario.Dni, cbMedioPago.Text) > 0)
                FinalizarAccionModal("✨ Membresía registrada exitosamente.");
        }

        protected override void GuardarEdicion()
        {
            int codMembresia = Convert.ToInt32(txtCodMembresia.Text);
            int codTipo = Convert.ToInt32(cbTipoMembresia.SelectedValue);

            if (esRenovacion)
            {
                ActualizarTextosSelector();
                if (membresiaRepo.RenovarMembresia(codMembresia, codTipo, _fechaInicioMembresia, _fechaFinMembresia, SesionUsuario.IdSesionCaja, SesionUsuario.Dni, cbMedioPago.Text))
                    FinalizarAccionModal("✨ Membresía renovada y activada correctamente.");
                return;
            }

            // ==========================================
            // 🛡️ LÓGICA ANTI-FRAUDE EN EDICIÓN DIRECTA
            // ==========================================
            DataRow datosOriginales = membresiaRepo.ObtenerDatosMembresia(codMembresia);
            if (datosOriginales != null)
            {
                bool estaActiva = datosOriginales["estado"] != DBNull.Value && Convert.ToBoolean(datosOriginales["estado"]);
                DateTime fechaInicioOrig = Convert.ToDateTime(datosOriginales["fecha_inicio"]);
                DateTime fechaFinOrig = Convert.ToDateTime(datosOriginales["fecha_fin"]);

                if (!estaActiva || fechaFinOrig.Date < DateTime.Today.Date)
                {
                    MessageBox.Show(
                        "⚠️ Esta membresía está VENCIDA o INACTIVA.\n\nNo se puede utilizar 'Editar' para actualizar sus fechas; debe usar el botón '🔄 Renovar'.",
                        "Membresía Vencida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (Math.Abs((_fechaInicioMembresia.Date - fechaInicioOrig.Date).TotalDays) > MAX_DIAS_CORRECCION_FECHA)
                {
                    MessageBox.Show($"🚫 ALERTA DE SEGURIDAD\n\nPor normativas del sistema, la fecha de inicio solo puede corregirse con un margen máximo de ±{MAX_DIAS_CORRECCION_FECHA} días respecto a la fecha original.\n\nSi desea extender la vigencia, utilice '🔄 Renovar'.", "Límite de Días Excedido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int edicionesEsteMes = membresiaRepo.ContarEdicionesMes(codMembresia);
                if (edicionesEsteMes >= MAX_EDICIONES_MEMBRESIA_MES)
                {
                    MessageBox.Show($"🚫 LÍMITE ALCANZADO\n\nEsta membresía ya ha sido editada el máximo de {MAX_EDICIONES_MEMBRESIA_MES} veces permitidas este mes.\nPara evitar fraudes, no se admiten más modificaciones.", "Bloqueo de Edición", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string dniEmpleado = SesionUsuario.Dni;
                if (membresiaRepo.ContarEdicionesEmpleadoMes(dniEmpleado) >= MAX_EDICIONES_EMPLEADO_MES)
                {
                    MessageBox.Show($"🚫 LÍMITE DE USUARIO ALCANZADO\n\nHas alcanzado el máximo de {MAX_EDICIONES_EMPLEADO_MES} ediciones mensuales de membresías permitidas para tu usuario.", "Bloqueo de Edición", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int edicionesRestantes = MAX_EDICIONES_MEMBRESIA_MES - (edicionesEsteMes + 1);
                string avisoRestantes = edicionesRestantes > 0
                    ? $"\n\nLe quedan {edicionesRestantes} edición/es permitida/s este mes."
                    : "\n\nHa agotado las ediciones permitidas este mes para esta membresía.";

                membresiaRepo.Modificar(codMembresia, codTipo, _fechaInicioMembresia, _fechaFinMembresia, cbMedioPago.Text, dniEmpleado);
                FinalizarAccionModal($"✨ Membresía corregida con éxito.{avisoRestantes}");
            }
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Seleccione una membresía de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvGrilla.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["cod_membresia"].Value);
            int idSocio = Convert.ToInt32(fila.Cells["id_socio"].Value);
            string tipoMembresia = fila.Cells["tipo_membresia"].Value?.ToString() ?? "Actual";

            // Caso 3: Membresía vencida -> advertir que debe usar Renovar
            if (DateTime.TryParse(fila.Cells["fecha_fin"].Value?.ToString(), out DateTime fechaFin) &&
                fechaFin.Date < DateTime.Today)
            {
                MessageBox.Show(
                    $"⚠️ La membresía '{tipoMembresia}' está VENCIDA (venció el {fechaFin:dd/MM/yyyy}).\n\n" +
                    "Para activarla nuevamente debe usar el botón '🔄 Renovar' (y asegurarse de que el socio esté activo).",
                    "Membresía Vencida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Bloqueo unificado: no permitir activar una membresía vigente si el socio sigue desactivado
            if (!socioRepo.SocioEstaActivo(idSocio))
            {
                MessageBox.Show(
                    "⚠️ No se puede activar esta membresía porque el socio está DESACTIVADO.\n\n" +
                    "Para reactivar al socio junto con su membresía vigente y su cuota asociada, debe activarlo desde el módulo de Socios.",
                    "Socio Desactivado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (membresiaRepo.SocioTieneMembresiaActiva(idSocio))
            {
                MessageBox.Show(
                    "🚫 Este socio ya tiene otra membresía ACTIVA.\n\nNo puede tener dos membresías activas simultáneamente.",
                    "Membresía Activa Existente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (SesionUsuario.IdSesionCaja <= 0)
            {
                MessageBox.Show(
                    "🔐 Para reactivar esta membresía vigente y su cuota asociada en Caja debe haber una sesión de caja abierta.",
                    "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Caso 4: Socio activo + membresía vigente -> reactiva membresía y cuota asociada en la caja actual
            if (MessageBox.Show(
                $"⚠️ La membresía '{tipoMembresia}' aún está dentro de su período de vigencia (hasta el {fechaFin:dd/MM/yyyy}).\n\n" +
                "Al activarla, se reactivará también su cuota asociada en la caja actual.\n\n¿Desea continuar?",
                "Confirmar Reactivación de Membresía y Cuota", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                membresiaRepo.ReactivarMembresiaYCuota(id, SesionUsuario.IdSesionCaja, SesionUsuario.Dni);
                CargarGrilla();
            }
        }

        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Seleccione una membresía de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvGrilla.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["cod_membresia"].Value);
            string tipoMembresia = fila.Cells["tipo_membresia"].Value?.ToString() ?? "Actual";
            string dniEmpleado = SesionUsuario.Dni;

            // Caso 1: Membresía vencida (se archiva sin tocar finanzas históricas)
            bool estaVencida = DateTime.TryParse(fila.Cells["fecha_fin"].Value?.ToString(), out DateTime fechaFin) &&
                               fechaFin.Date < DateTime.Today;

            if (estaVencida)
            {
                if (MessageBox.Show(
                    $"ℹ️ La membresía '{tipoMembresia}' ya está vencida (venció el {fechaFin:dd/MM/yyyy}).\n\n" +
                    "¿Desea desactivarla? Su historial de cuotas se conservará intacto.",
                    "Desactivar Membresía Vencida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    membresiaRepo.Desactivar(id, anularFinanzas: false, dniEmpleado);
                    CargarGrilla();
                }
                return;
            }

            // Caso 2: Membresía activa -> advierte que desactivará su cuota asociada actual sin tocar el historial
            if (MessageBox.Show(
                $"⚠️ ATENCIÓN: Esta membresía '{tipoMembresia}' aún está ACTIVA (vigente hasta el {fechaFin:dd/MM/yyyy}).\n\n" +
                "Si procede con la desactivación, se desactivará también su cuota asociada actual (las cuotas y membresías anteriores no se modifican para conservar el historial).\n\n" +
                "¿Desea continuar?",
                "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                membresiaRepo.Desactivar(id, anularFinanzas: true, dniEmpleado);
                CargarGrilla();
            }
        }

        private void BtnHistorialCambios_Click(object sender, EventArgs e)
        {
            _viendoHistorialCambios = !_viendoHistorialCambios;

            if (_viendoHistorialCambios)
            {
                lblTituloModulo.Text = "📋 HISTORIAL DE CAMBIOS";
                btnAdministrarExtra.Text = "⬅️ Volver a Membresías";

                FiltroEstadoActivo = false;
                lblFiltroEstadoBase.Visible = false;
                tlpFiltroEstado.Visible = false;

                PuedeNuevo = false;
                PuedeEditar = false;
                PuedeDesactivar = false;
                PuedeEspecial = false;
                EvaluarEstadoBotones();
                ReordenarLayoutFiltros();

                CargarGrillaHistorial();
            }
            else
            {
                lblTituloModulo.Text = "📅 MEMBRESÍAS";
                btnAdministrarExtra.Text = "📋 Historial de Cambios";

                FiltroEstadoActivo = true;
                lblFiltroEstadoBase.Visible = true;
                tlpFiltroEstado.Visible = true;

                ConfigurarAccesoSegunRol();
                EvaluarEstadoBotones();
                ReordenarLayoutFiltros();

                RestaurarColumnasMembresias();
                CargarGrilla();
            }
        }

        private void CargarGrillaHistorial()
        {
            try
            {
                DataTable dt = membresiaRepo.ObtenerHistorialCambios();
                dgvGrilla.Columns.Clear();
                dgvGrilla.AutoGenerateColumns = true;

                _dvHistorial = new DataView(dt);
                dgvGrilla.DataSource = _dvHistorial;

                if (dgvGrilla.Columns["id_auditoria"] != null) dgvGrilla.Columns["id_auditoria"].Visible = false;
                if (dgvGrilla.Columns["fecha_edicion"] != null)
                {
                    dgvGrilla.Columns["fecha_edicion"].HeaderText = "Fecha y Hora";
                    dgvGrilla.Columns["fecha_edicion"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvGrilla.Columns["fecha_edicion"].FillWeight = 85;
                }
                if (dgvGrilla.Columns["empleado"] != null)
                {
                    dgvGrilla.Columns["empleado"].HeaderText = "Operador / Empleado";
                    dgvGrilla.Columns["empleado"].FillWeight = 95;
                }
                if (dgvGrilla.Columns["dni_socio"] != null)
                {
                    dgvGrilla.Columns["dni_socio"].HeaderText = "Doc. Socio";
                    dgvGrilla.Columns["dni_socio"].FillWeight = 70;
                }
                if (dgvGrilla.Columns["socio"] != null)
                {
                    dgvGrilla.Columns["socio"].HeaderText = "Socio";
                    dgvGrilla.Columns["socio"].FillWeight = 95;
                }
                if (dgvGrilla.Columns["detalle"] != null)
                {
                    dgvGrilla.Columns["detalle"].HeaderText = "Detalle del Movimiento";
                    dgvGrilla.Columns["detalle"].FillWeight = 220;
                }

                FiltrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar el historial de cambios:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestaurarColumnasMembresias()
        {
            dgvGrilla.Columns.Clear();
            dgvGrilla.AutoGenerateColumns = false;
            dgvGrilla.Columns.AddRange(new DataGridViewColumn[]
            {
                cod_membresia,
                cod_tipo_membresia,
                id_socio,
                dni_socio,
                nombre_completo,
                fecha_inicio,
                fecha_fin,
                tipo_membresia,
                cantidad_dias
            });
        }
    }
}