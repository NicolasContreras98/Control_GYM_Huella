using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmTipoProductos : FrmBaseCRUD
    {
        private readonly TipoProductoRepositorio tipoProductoRepo = new TipoProductoRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private DataView _dvTiposProducto;

        private int _idViejoEdicion = 0;
        private bool _preguntandoReactivacion = false;
        private string _ultimoNombreConsultado = string.Empty;

        /* ===================================================== */
        /* 1) CONSTRUCTOR                                        */
        /* ===================================================== */
        public FrmTipoProductos()
        {
            InitializeComponent();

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
            // Nombre: obligatorio, mínimo 2 caracteres y único en el sistema
            _validador.RegistrarTexto(
                txtNombre,
                "El nombre del tipo de producto",
                minLength: 2,
                obligatorio: true,
                esDuplicado: nombre => BuscarRegistroPorNombre(nombre) != null,
                mensajeDuplicado: "⚠️ Ya existe un tipo de producto registrado con este nombre."
            );

            txtNombre.TextChanged += (s, e) => _ultimoNombreConsultado = string.Empty;

            // Al salir de Nombre en alta, detecta si pertenece a un tipo INACTIVO para ofrecer reactivación directa
            txtNombre.Leave += (s, e) =>
            {
                if (modoActual == ModoOperacion.Registrando &&
                    !btnGuardarModal.Focused && !string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    VerificarYOfrecerReactivacion(txtNombre.Text.Trim());
                }
            };

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private DataRow BuscarRegistroPorNombre(string nombre)
        {
            DataTable tabla = _dvTiposProducto?.Table ?? tipoProductoRepo.ObtenerTodos();
            if (tabla == null) return null;

            string buscado = nombre.Trim();

            foreach (DataRow row in tabla.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                int codRow = row["cod_tipo_producto"] != DBNull.Value ? Convert.ToInt32(row["cod_tipo_producto"]) : 0;
                if (modoActual == ModoOperacion.Modificando && codRow == _idViejoEdicion)
                    continue;

                string nombreRow = row["nombre"]?.ToString().Trim() ?? string.Empty;
                if (string.Equals(nombreRow, buscado, StringComparison.OrdinalIgnoreCase))
                    return row;
            }

            return null;
        }

        private bool EsRegistroActivo(DataRow row)
        {
            if (row == null || !row.Table.Columns.Contains("estado") || row["estado"] == DBNull.Value)
                return true;

            return Convert.ToBoolean(row["estado"]);
        }

        /* ===================================================== */
        /* 2) INICIALIZACIÓN                                     */
        /* ===================================================== */
        public override void InicializarFormulario()
        {
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: false, nombreEntidadPlural: "tipos de producto");
            EstadoActivoSeleccionado = true;

            base.InicializarFormulario();
            ConfigurarBotonVolver(true);
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        protected override void LimpiarFiltros()
        {
            txtBuscar.Clear();
            EstadoActivoSeleccionado = true;
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = tipoProductoRepo.ObtenerTodos();
                if (dt != null)
                {
                    _dvTiposProducto = new DataView(dt);
                    dgvGrilla.DataSource = _dvTiposProducto;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar la grilla:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void FiltrarDatos()
        {
            if (_dvTiposProducto == null) return;

            string filtroNombre = txtBuscar.Text.Trim().Replace("'", "''");
            string estadoSel = ObtenerEstadoFiltroActual();

            string filtroEstado = estadoSel == "Inactivos" ? "estado = 0" : "estado = 1";
            string filtroTexto = !string.IsNullOrEmpty(filtroNombre) ? $"nombre LIKE '%{filtroNombre}%'" : "";

            _dvTiposProducto.RowFilter = string.IsNullOrEmpty(filtroTexto) ? filtroEstado : $"{filtroEstado} AND ({filtroTexto})";
        }

        /* ===================================================== */
        /* 3) GESTIÓN MODAL                                      */
        /* ===================================================== */
        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            base.AbrirModal(modo, titulo);

            if (modo == ModoOperacion.Modificando)
                _validador.ConfigurarModo(ModoValidacionModal.Edicion);
            else
                _validador.ConfigurarModo(ModoValidacionModal.Creacion);

            btnGuardarModal.Text = "💾 Guardar";
            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        protected override bool CargarDatosDeFilaSeleccionada()
        {
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                if (!EsRegistroActivo(drv.Row))
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar un tipo de producto desactivado.\n\nPara modificarlo, primero debe activarlo.",
                        "Tipo de Producto Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                txtCodTipoProducto.Text = drv["cod_tipo_producto"].ToString();
                txtNombre.Text = drv["nombre"].ToString();

                _idViejoEdicion = Convert.ToInt32(txtCodTipoProducto.Text);
                return true;
            }
            MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool VerificarYOfrecerReactivacion(string nombre)
        {
            if (_preguntandoReactivacion) return false;
            if (string.Equals(_ultimoNombreConsultado, nombre, StringComparison.OrdinalIgnoreCase)) return false;

            DataRow existente = BuscarRegistroPorNombre(nombre);
            if (existente != null && !EsRegistroActivo(existente))
            {
                _preguntandoReactivacion = true;
                _ultimoNombreConsultado = nombre;
                try
                {
                    if (MessageBox.Show(
                        $"ℹ️ El tipo de producto '{existente["nombre"]}' se encuentra desactivado.\n\n¿Desea reactivarlo?",
                        "Tipo de Producto Inactivo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        int idInactivo = Convert.ToInt32(existente["cod_tipo_producto"]);
                        if (tipoProductoRepo.Activar(idInactivo))
                        {
                            FinalizarAccionModal("✨ Tipo de producto activado correctamente.");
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

        protected override void LimpiarFormularioModal()
        {
            txtCodTipoProducto.Clear();
            txtNombre.Clear();
            _idViejoEdicion = 0;
            _ultimoNombreConsultado = string.Empty;
        }

        /* ===================================================== */
        /* 4) VALIDACIONES Y OPERACIONES CRUD                    */
        /* ===================================================== */
        protected override bool ValidarCamposModal()
        {
            if (modoActual == ModoOperacion.Registrando && !string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                if (VerificarYOfrecerReactivacion(txtNombre.Text.Trim()))
                    return false;
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        protected override void GuardarNueva()
        {
            bool ok = tipoProductoRepo.Guardar(txtNombre.Text.Trim());
            if (ok)
                FinalizarAccionModal("✨ Tipo de producto registrado con éxito.");
        }

        protected override void GuardarEdicion()
        {
            int cod = Convert.ToInt32(txtCodTipoProducto.Text);
            bool ok = tipoProductoRepo.Modificar(cod, txtNombre.Text.Trim());
            if (ok) FinalizarAccionModal("✨ Tipo de producto actualizado con éxito.");
        }

        /* ===================================================== */
        /* 5) CAMBIOS DE ESTADO                                  */
        /* ===================================================== */
        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                int cod = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["cod_tipo_producto"].Value);
                string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value.ToString();

                if (MessageBox.Show($"❓ ¿Desea desactivar el tipo de producto '{nombre}'?", "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (tipoProductoRepo.Desactivar(cod))
                    {
                        MessageBox.Show("✨ Tipo de producto desactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla();
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                int cod = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["cod_tipo_producto"].Value);
                string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value?.ToString() ?? string.Empty;

                if (MessageBox.Show($"❓ ¿Desea activar el tipo de producto '{nombre}'?", "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (tipoProductoRepo.Activar(cod))
                    {
                        MessageBox.Show("✨ Tipo de producto activado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla();
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}