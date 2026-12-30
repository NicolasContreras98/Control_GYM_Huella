using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmRoles : FrmBaseCRUD
    {
        private readonly RolesRepositorio _rolesRepo = new RolesRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private DataTable _dtPermisosConfig;
        private DataView _dvRoles;
        private int _idRolActual = 0;
        private bool _esReactivacion = false;
        private bool _preguntandoReactivacion = false;

        // 🌟 Variable de control para evitar bucles infinitos al autocheckear celdas
        private bool _actualizandoCeldas = false;

        public FrmRoles()
        {
            InitializeComponent();
            ConfigurarGrillaPermisosEstructura();

            dgvPermisos.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvPermisos.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvPermisos.IsCurrentCellDirty)
                    dgvPermisos.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };

            // 🌟 Eventos de Interacción Visual y Lógica
            dgvPermisos.CellClick += DgvPermisos_CellClick;
            dgvPermisos.CellBeginEdit += DgvPermisos_CellBeginEdit;
            dgvPermisos.CellFormatting += DgvPermisos_CellFormatting;
            dgvPermisos.CellPainting += DgvPermisos_CellPainting; // 🌟 Dibuja la "X" roja en bloqueados
            dgvPermisos.CellValueChanged += DgvPermisos_CellValueChanged; // 🌟 Magia del auto-check

            dgvPermisos.CellMouseEnter += DgvPermisos_CellMouseEnter;
            dgvPermisos.CellMouseLeave += (s, e) => dgvPermisos.Cursor = Cursors.Default;

            PuedeEspecial = false;

            ConfigurarValidacionModal();
            this.BackColorChanged += (s, e) =>
            {
                _validador.ReaplicarColoresTema();
                ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
            };
        }

        private void ConfigurarValidacionModal()
        {
            // Nombre del rol: obligatorio, mínimo 2 caracteres y único en el sistema
            _validador.RegistrarTexto(
                txtNombreRol,
                "El nombre del rol",
                minLength: 2,
                obligatorio: true,
                esDuplicado: nombre =>
                {
                    if (modoActual == ModoOperacion.Registrando && !_esReactivacion)
                    {
                        DataTable dtInfo = _rolesRepo.VerificarEstadoRol(nombre);
                        return dtInfo != null && dtInfo.Rows.Count > 0;
                    }

                    return _rolesRepo.ExisteRol(nombre, _idRolActual);
                },
                mensajeDuplicado: "⚠️ Ya existe un rol registrado con este nombre."
            );

            // Al salir de Nombre en alta, detecta si pertenece a un rol INACTIVO para ofrecer reactivación
            txtNombreRol.Leave += (s, e) =>
            {
                if (modoActual == ModoOperacion.Registrando && !_esReactivacion &&
                    !btnGuardarModal.Focused && !string.IsNullOrWhiteSpace(txtNombreRol.Text))
                {
                    VerificarYOfrecerReactivacion(txtNombreRol.Text.Trim());
                }
            };

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        public override void InicializarFormulario()
        {
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: false, nombreEntidadPlural: "roles");
            base.InicializarFormulario();

            if (btnVolver != null)
            {
                ConfigurarBotonVolver(true);
                ReordenarLayoutFiltros();
                tlpSidebarFiltros?.PerformLayout();
            }
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = _rolesRepo.ObtenerRoles();
                if (dt != null)
                {
                    _dvRoles = new DataView(dt);
                    dgvGrilla.DataSource = _dvRoles;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void FiltrarDatos()
        {
            if (_dvRoles == null) return;

            string filtroTexto = txtBuscar.Text.Trim().Replace("'", "''");
            string estadoSel = ObtenerEstadoFiltroActual();

            string filtroEstado = estadoSel == "Inactivos" ? "estado = 'INACTIVO'" : "estado = 'ACTIVO'";
            _dvRoles.RowFilter = string.IsNullOrEmpty(filtroTexto) ? filtroEstado : $"{filtroEstado} AND (nombre LIKE '%{filtroTexto}%')";
        }

        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            base.AbrirModal(modo, titulo);

            txtNombreRol.ReadOnly = (_idRolActual == 1);

            if (modo == ModoOperacion.Modificando || _esReactivacion)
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
                        "⚠️ No se puede editar un rol desactivado.\n\nPara modificar sus permisos, primero debe activarlo.",
                        "Rol Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                _idRolActual = Convert.ToInt32(drv["id_rol"]);
                txtNombreRol.Text = drv["nombre"].ToString();
                CargarPermisosDeBD(_idRolActual);
                return true;
            }
            return false;
        }

        protected override void LimpiarFormularioModal()
        {
            _idRolActual = 0;
            _esReactivacion = false;
            txtNombreRol.Clear();
            CargarPermisosPredeterminados();
        }

        private bool VerificarYOfrecerReactivacion(string nombreRol)
        {
            if (_preguntandoReactivacion) return false;

            DataTable dtInfo = _rolesRepo.VerificarEstadoRol(nombreRol);
            if (dtInfo != null && dtInfo.Rows.Count > 0)
            {
                bool estado = Convert.ToBoolean(dtInfo.Rows[0]["estado"]);
                if (!estado)
                {
                    _preguntandoReactivacion = true;
                    try
                    {
                        if (MessageBox.Show(
                            "ℹ️ Este rol existe pero está INACTIVO.\n\n¿Desea REACTIVARLO y actualizar sus permisos?",
                            "Rol Inactivo",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            ReactivarRolEnModal(Convert.ToInt32(dtInfo.Rows[0]["id_rol"]), nombreRol);
                        }
                    }
                    finally
                    {
                        _preguntandoReactivacion = false;
                    }
                    return true;
                }
            }

            return false;
        }

        protected override bool ValidarCamposModal()
        {
            string nombreRol = txtNombreRol.Text.Trim();

            if (modoActual == ModoOperacion.Registrando && !_esReactivacion && !string.IsNullOrWhiteSpace(nombreRol))
            {
                if (VerificarYOfrecerReactivacion(nombreRol))
                    return false;
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            BloquearPermisosRestringidos();
            return true;
        }

        protected override void GuardarNueva()
        {
            bool exito = _esReactivacion
                ? _rolesRepo.ReactivarRolYPermisos(_idRolActual, txtNombreRol.Text.Trim(), _dtPermisosConfig)
                : _rolesRepo.GuardarRolYPermisos(txtNombreRol.Text.Trim(), _dtPermisosConfig);

            if (exito) FinalizarAccionModal(_esReactivacion ? "✨ Rol reactivado con éxito." : "✨ Rol registrado con éxito.");
            _esReactivacion = false;
        }

        protected override void GuardarEdicion()
        {
            if (_rolesRepo.EditarRolYPermisos(_idRolActual, txtNombreRol.Text.Trim(), _dtPermisosConfig))
                FinalizarAccionModal("✨ Rol actualizado correctamente.");
        }

        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["id_rol"].Value);
            string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value.ToString();

            if (id == 1)
            {
                MessageBox.Show("🚫 Por seguridad, no se puede desactivar el rol principal del sistema.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"❓ ¿Desea desactivar el rol '{nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (_rolesRepo.DesactivarRol(id)) { CargarGrilla(); }
            }
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["id_rol"].Value);
            string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value.ToString();

            if (MessageBox.Show($"❓ ¿Desea ACTIVAR el rol '{nombre}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_rolesRepo.ActivarRol(id)) { CargarGrilla(); }
            }
        }

        /* ===================================================== */
        /* 🛡️ REGLAS DE NEGOCIO Y COMPORTAMIENTO UX              */
        /* ===================================================== */

        private void ReactivarRolEnModal(int idRol, string nombreRol)
        {
            _idRolActual = idRol;
            txtNombreRol.Text = nombreRol;
            CargarPermisosDeBD(idRol);
            modoActual = ModoOperacion.Registrando;
            _esReactivacion = true;
            btnGuardarModal.Text = "💾 Reactivar";
            lblTituloModal.Text = "✏️ Reactivar Rol";

            _validador.ConfigurarModo(ModoValidacionModal.Edicion);
            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        // 🌟 Antes de ir a Base de Datos, limpia la matriz de posibles errores
        private void BloquearPermisosRestringidos()
        {
            foreach (DataRow row in _dtPermisosConfig.Rows)
            {
                string modulo = row["Nombre Módulo"].ToString();
                if (_idRolActual == 1 && modulo == "Administración")
                    row["Ver / Acceso"] = true;

                bool tieneAcceso = row["Ver / Acceso"] != DBNull.Value && Convert.ToBoolean(row["Ver / Acceso"]);

                if (!tieneAcceso)
                {
                    row["Crear"] = false;
                    row["Editar"] = false;
                    row["Eliminar"] = false;
                    row["Especial"] = false;
                    row["Filtros"] = false;
                    continue;
                }

                if (modulo == "Socios")
                {
                    row["Especial"] = false;
                    row["Filtros"] = true;
                }
                else if (modulo == "Membresías")
                {
                    row["Filtros"] = true;
                }
                else if (modulo == "Asistencia")
                {
                    row["Crear"] = false;
                    row["Editar"] = false;
                    row["Eliminar"] = false;
                    row["Especial"] = false;
                    row["Filtros"] = true;
                }
                else if (modulo == "Caja" || modulo == "Administración" || modulo == "Configuración" || modulo == "Ventas")
                {
                    row["Crear"] = false;
                    row["Editar"] = false;
                    row["Eliminar"] = false;
                    row["Especial"] = false;
                    row["Filtros"] = false;
                }
            }
        }

        // 🌟 Diccionario en vivo que sabe qué casillas están tachadas
        private bool EsRestringido(string modulo, string colName)
        {
            if (_idRolActual == 1 && modulo == "Administración" && colName == "Ver / Acceso")
                return true;

            if (modulo == "Socios" && colName == "Especial")
                return true;

            if (modulo == "Asistencia" && (colName == "Crear" || colName == "Editar" || colName == "Eliminar" || colName == "Especial"))
                return true;

            if ((modulo == "Ventas" || modulo == "Caja" || modulo == "Administración" || modulo == "Configuración") &&
                (colName == "Crear" || colName == "Editar" || colName == "Eliminar" || colName == "Especial" || colName == "Filtros"))
                return true;

            return false;
        }

        // 🌟 LA MAGIA DEL AUTO-CHECK
        private void DgvPermisos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                if (_actualizandoCeldas) return;
                _actualizandoCeldas = true;

                try
                {
                    string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
                    string colName = dgvPermisos.Columns[e.ColumnIndex].Name;
                    bool isChecked = Convert.ToBoolean(dgvPermisos.Rows[e.RowIndex].Cells[colName].Value);
                    bool admiteFiltros = (modulo == "Socios" || modulo == "Membresías" || modulo == "Asistencia");

                    if (colName == "Ver / Acceso")
                    {
                        dgvPermisos.Rows[e.RowIndex].Cells["Filtros"].Value = admiteFiltros && isChecked;
                        if (!isChecked)
                        {
                            dgvPermisos.Rows[e.RowIndex].Cells["Crear"].Value = false;
                            dgvPermisos.Rows[e.RowIndex].Cells["Editar"].Value = false;
                            dgvPermisos.Rows[e.RowIndex].Cells["Eliminar"].Value = false;
                            dgvPermisos.Rows[e.RowIndex].Cells["Especial"].Value = false;
                        }
                    }
                    else if (isChecked && (colName == "Crear" || colName == "Editar" || colName == "Eliminar" || colName == "Especial"))
                    {
                        dgvPermisos.Rows[e.RowIndex].Cells["Ver / Acceso"].Value = true;
                        dgvPermisos.Rows[e.RowIndex].Cells["Filtros"].Value = admiteFiltros;
                    }
                }
                finally
                {
                    _actualizandoCeldas = false;
                }
            }
        }

        private bool EsAutoControlado(string modulo, string colName)
        {
            return false;
        }

        private void DgvPermisos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
            string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
            string colName = dgvPermisos.Columns[e.ColumnIndex].Name;

            if (EsRestringido(modulo, colName) || EsAutoControlado(modulo, colName))
            {
                e.CellStyle.BackColor = TemaManager.FondoSecundario;
                e.CellStyle.ForeColor = TemaManager.TextoSecundario;
                e.CellStyle.SelectionBackColor = TemaManager.FondoSecundario;
                e.CellStyle.SelectionForeColor = TemaManager.TextoSecundario;
            }
        }

        // 🌟 Dibuja una 'X' roja sobre los checkboxes restringidos para mejor UX
        private void DgvPermisos_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
                string colName = dgvPermisos.Columns[e.ColumnIndex].Name;

                if (EsRestringido(modulo, colName))
                {
                    using (SolidBrush brushFondo = new SolidBrush(TemaManager.FondoSecundario))
                    {
                        e.Graphics.FillRectangle(brushFondo, e.CellBounds);
                    }

                    using (Pen penBorde = new Pen(dgvPermisos.GridColor))
                    {
                        e.Graphics.DrawRectangle(penBorde, e.CellBounds);
                    }

                    using (Pen p = new Pen(Color.FromArgb(220, 50, 50), 2.5f))
                    {
                        int centerX = e.CellBounds.X + (e.CellBounds.Width / 2);
                        int centerY = e.CellBounds.Y + (e.CellBounds.Height / 2);
                        e.Graphics.DrawLine(p, centerX - 6, centerY - 6, centerX + 6, centerY + 6);
                        e.Graphics.DrawLine(p, centerX - 6, centerY + 6, centerX + 6, centerY - 6);
                    }

                    e.Handled = true;
                }
            }
        }

        private void DgvPermisos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
                string colName = dgvPermisos.Columns[e.ColumnIndex].Name;

                if (EsRestringido(modulo, colName) || EsAutoControlado(modulo, colName)) return;

                dgvPermisos.BeginEdit(true);
            }
        }

        private void DgvPermisos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;
            string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
            string colName = dgvPermisos.Columns[e.ColumnIndex].Name;

            if (EsRestringido(modulo, colName) || EsAutoControlado(modulo, colName)) e.Cancel = true;
        }

        private void DgvPermisos_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex > 0)
            {
                string modulo = dgvPermisos.Rows[e.RowIndex].Cells["Nombre Módulo"].Value?.ToString();
                string colName = dgvPermisos.Columns[e.ColumnIndex].Name;

                dgvPermisos.Cursor = (EsRestringido(modulo, colName) || EsAutoControlado(modulo, colName)) ? Cursors.No : Cursors.Hand;
            }
            else
            {
                dgvPermisos.Cursor = Cursors.Default;
            }
        }

        private void ConfigurarGrillaPermisosEstructura()
        {
            _dtPermisosConfig = new DataTable();
            _dtPermisosConfig.Columns.Add("Nombre Módulo", typeof(string));

            _dtPermisosConfig.Columns.Add("Ver / Acceso", typeof(bool)).DefaultValue = false;
            _dtPermisosConfig.Columns.Add("Crear", typeof(bool)).DefaultValue = false;
            _dtPermisosConfig.Columns.Add("Editar", typeof(bool)).DefaultValue = false;
            _dtPermisosConfig.Columns.Add("Eliminar", typeof(bool)).DefaultValue = false;
            _dtPermisosConfig.Columns.Add("Especial", typeof(bool)).DefaultValue = false;
            _dtPermisosConfig.Columns.Add("Filtros", typeof(bool)).DefaultValue = false;

            dgvPermisos.DataSource = _dtPermisosConfig;
            dgvPermisos.Columns["Nombre Módulo"].ReadOnly = true;
            dgvPermisos.Columns["Ver / Acceso"].Name = "Ver / Acceso";
            dgvPermisos.Columns["Ver / Acceso"].HeaderText = "Ver/Filtros";
            dgvPermisos.Columns["Crear"].Name = "Crear";
            dgvPermisos.Columns["Editar"].Name = "Editar";
            dgvPermisos.Columns["Eliminar"].Name = "Eliminar";
            dgvPermisos.Columns["Eliminar"].HeaderText = "Desactivar";
            dgvPermisos.Columns["Especial"].Name = "Especial";
            dgvPermisos.Columns["Filtros"].Name = "Filtros";
            dgvPermisos.Columns["Filtros"].Visible = false;

            for (int i = 1; i < dgvPermisos.Columns.Count; i++)
            {
                dgvPermisos.Columns[i].ReadOnly = false;
            }
        }

        private void CargarPermisosPredeterminados()
        {
            _actualizandoCeldas = true;
            _dtPermisosConfig.Rows.Clear();
            _dtPermisosConfig.Rows.Add("Socios", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Membresías", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Asistencia", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Ventas", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Caja", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Administración", false, false, false, false, false, false);
            _dtPermisosConfig.Rows.Add("Configuración", false, false, false, false, false, false);
            _actualizandoCeldas = false;
        }

        private void CargarPermisosDeBD(int idRol)
        {
            CargarPermisosPredeterminados();

            _actualizandoCeldas = true;
            try
            {
                DataTable dtPermisosBD = _rolesRepo.ObtenerPermisosPorRol(idRol);

                foreach (DataRow filaBD in dtPermisosBD.Rows)
                {
                    string modulo = filaBD["nombre_modulo"].ToString();
                    foreach (DataRow filaUI in _dtPermisosConfig.Rows)
                    {
                        if (filaUI["Nombre Módulo"].ToString() == modulo)
                        {
                            bool puedeVer = filaBD["puede_ver"] != DBNull.Value && Convert.ToBoolean(filaBD["puede_ver"]);
                            bool admiteFiltros = (modulo == "Socios" || modulo == "Membresías" || modulo == "Asistencia");

                            filaUI["Ver / Acceso"] = puedeVer;
                            filaUI["Filtros"] = admiteFiltros && puedeVer;

                            filaUI["Crear"] = (modulo != "Asistencia") &&
                                               (filaBD["puede_crear"] != DBNull.Value && Convert.ToBoolean(filaBD["puede_crear"]));

                            filaUI["Editar"] = (modulo != "Asistencia") &&
                                               (filaBD["puede_editar"] != DBNull.Value && Convert.ToBoolean(filaBD["puede_editar"]));

                            filaUI["Eliminar"] = (modulo != "Asistencia") &&
                                                 (filaBD["puede_desactivar"] != DBNull.Value && Convert.ToBoolean(filaBD["puede_desactivar"]));

                            filaUI["Especial"] = (modulo == "Membresías") &&
                                                 (filaBD["puede_especial"] != DBNull.Value && Convert.ToBoolean(filaBD["puede_especial"]));
                            break;
                        }
                    }
                }
            }
            finally
            {
                _actualizandoCeldas = false;
            }
        }
    }
}