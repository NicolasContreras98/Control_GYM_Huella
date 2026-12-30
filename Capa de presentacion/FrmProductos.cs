using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmProductos : FrmBaseCRUD
    {
        private readonly ProductoRepositorio productoRepo = new ProductoRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private FrmTipoProductos _frmTiposCache;
        private DataTable _dtProductos;
        private DataView _dvProductos;
        private int _codProductoSeleccionado = 0;
        private bool _preguntandoReactivacion = false;
        private string _ultimoNombreConsultado = string.Empty;

        public FrmProductos()
        {
            InitializeComponent();

            _frmTiposCache = new FrmTipoProductos();
            _frmTiposCache.TopLevel = false;
            _frmTiposCache.FormBorderStyle = FormBorderStyle.None;
            _frmTiposCache.Dock = DockStyle.Fill;

            _frmTiposCache.ConfigurarBotonVolver(true, (senderVolver, eVolver) =>
            {
                _frmTiposCache.Hide();
                pnlOverlay.Padding = new Padding(0);
                pnlOverlay.Visible = false;
                pnlFormulario.Visible = false;
                EvaluarEstadoBotones();
                CargarComboBoxes();
            });

            pnlOverlay.Controls.Add(_frmTiposCache);
            PuedeEspecial = false;

            dgvGrilla.CellFormatting += DgvGrilla_CellFormatting;

            ConfigurarValidacionModal();
            this.BackColorChanged += (s, e) =>
            {
                _validador.ReaplicarColoresTema();
                ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
            };
        }

        private void ConfigurarValidacionModal()
        {
            _validador.RegistrarTexto(
                txtNombre,
                "El nombre del producto",
                minLength: 2,
                obligatorio: true,
                esDuplicado: NombreProductoDuplicado,
                mensajeDuplicado: "⚠️ Ya existe un producto registrado con este nombre."
            );

            txtNombre.TextChanged += (s, e) => _ultimoNombreConsultado = string.Empty;

            txtNombre.Leave += (s, e) =>
            {
                if (modoActual == ModoOperacion.Registrando &&
                    !btnGuardarModal.Focused && !string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    VerificarYOfrecerReactivacion(txtNombre.Text.Trim());
                }
            };

            _validador.RegistrarCombo(cmbTipoProducto, "un tipo de producto", obligatorio: true);
            _validador.RegistrarMontoONumero(txtCosto, "El precio de costo", minimo: 1, obligatorio: true);
            _validador.RegistrarMontoONumero(txtPrecioVenta, "El precio de venta", minimo: 1, obligatorio: true);
            _validador.RegistrarMontoONumero(txtStock, "El stock inicial", minimo: 0, obligatorio: true);
            _validador.RegistrarMontoONumero(txtStockMinimo, "El stock mínimo", minimo: 0, obligatorio: true);

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private DataRow BuscarProductoPorNombre(string nombre)
        {
            if (_dtProductos == null)
                _dtProductos = productoRepo.ObtenerTodos();

            if (_dtProductos == null) return null;

            string buscado = nombre.Trim();
            foreach (DataRow row in _dtProductos.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                int codRow = row["cod_producto"] != DBNull.Value ? Convert.ToInt32(row["cod_producto"]) : 0;
                if (modoActual == ModoOperacion.Modificando && codRow == _codProductoSeleccionado)
                    continue;

                string nombreRow = row["nombre"]?.ToString().Trim() ?? string.Empty;
                if (string.Equals(nombreRow, buscado, StringComparison.OrdinalIgnoreCase))
                    return row;
            }

            return null;
        }

        private bool NombreProductoDuplicado(string nombre)
        {
            return BuscarProductoPorNombre(nombre) != null;
        }

        public override void InicializarFormulario()
        {
            CargarComboBoxes();
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: false, nombreEntidadPlural: "productos");

            btnAdministrarExtra.Visible = true;
            btnAdministrarExtra.Text = "⚙️ Gestión de Tipos";
            btnAdministrarExtra.Click -= BtnAdministrarTipos_Click;
            btnAdministrarExtra.Click += BtnAdministrarTipos_Click;

            base.InicializarFormulario();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        private void AbrirModalTiposProducto()
        {
            if (pnlFormulario != null) pnlFormulario.Visible = false;
            if (btnNuevo != null) { btnNuevo.Visible = false; btnEditar.Visible = false; btnDesactivar.Visible = false; }

            pnlOverlay.Padding = new Padding(100);
            pnlOverlay.Visible = true;
            pnlOverlay.BringToFront();

            _frmTiposCache.ConfigurarBotonVolver(true);
            _frmTiposCache.Show();
            _frmTiposCache.BringToFront();
            _frmTiposCache.InicializarFormulario();
        }

        protected override void LimpiarFiltros()
        {
            txtBuscar.Clear();
            EstadoActivoSeleccionado = true;
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        private void CargarComboBoxes()
        {
            cmbTipoProducto.DataSource = productoRepo.ObtenerTiposProductoComboBox();
            cmbTipoProducto.DisplayMember = "nombre";
            cmbTipoProducto.ValueMember = "cod_tipo_producto";
            cmbTipoProducto.SelectedIndex = -1;
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = productoRepo.ObtenerTodos();
                if (dt == null) return;

                _dtProductos = dt;
                _dvProductos = new DataView(dt);
                dgvGrilla.DataSource = _dvProductos;
                FiltrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar la grilla:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void FiltrarDatos()
        {
            if (_dvProductos == null) return;

            string filtro = txtBuscar.Text.Trim().Replace("'", "''");
            string estadoSel = ObtenerEstadoFiltroActual();

            string filtroEstado = estadoSel == "Inactivos" ? "estado = 0" : "estado = 1";
            string filtroTexto = !string.IsNullOrEmpty(filtro)
                ? $"(nombre LIKE '%{filtro}%' OR nombre_tipo_producto LIKE '%{filtro}%')"
                : string.Empty;

            _dvProductos.RowFilter = string.IsNullOrEmpty(filtroTexto)
                ? filtroEstado
                : $"{filtroEstado} AND {filtroTexto}";
        }

        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            pnlOverlay.Padding = new Padding(0);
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
                bool estaActivo = drv["estado"] == DBNull.Value || Convert.ToBoolean(drv["estado"]);
                if (!estaActivo)
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar un producto desactivado.\n\nPara modificar sus datos, primero debe activarlo.",
                        "Producto Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                CargarDatosRowEnControles(drv.Row);
                return true;
            }
            MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void CargarDatosRowEnControles(DataRow row)
        {
            _codProductoSeleccionado = Convert.ToInt32(row["cod_producto"]);
            cmbTipoProducto.SelectedValue = row["cod_tipo_producto"];
            txtNombre.Text = row["nombre"]?.ToString() ?? string.Empty;

            txtCosto.Text = row["precio_costo"] != DBNull.Value ? Convert.ToInt64(row["precio_costo"]).ToString() : "0";
            txtPrecioVenta.Text = row["precio_venta"] != DBNull.Value ? Convert.ToInt64(row["precio_venta"]).ToString() : "0";
            txtStock.Text = row["stock"] != DBNull.Value ? Convert.ToInt64(row["stock"]).ToString() : "0";
            txtStockMinimo.Text = row["stock_minimo"] != DBNull.Value ? Convert.ToInt64(row["stock_minimo"]).ToString() : "0";

            if (DateTime.TryParse(row["fecha_venc"]?.ToString(), out DateTime fecha))
                dtpFechaVenc.Value = fecha;
        }

        private bool VerificarYOfrecerReactivacion(string nombre)
        {
            if (_preguntandoReactivacion) return false;
            if (string.Equals(_ultimoNombreConsultado, nombre, StringComparison.OrdinalIgnoreCase)) return false;

            DataRow existente = BuscarProductoPorNombre(nombre);
            if (existente != null)
            {
                bool estaActivo = existente["estado"] == DBNull.Value || Convert.ToBoolean(existente["estado"]);
                if (!estaActivo)
                {
                    _preguntandoReactivacion = true;
                    _ultimoNombreConsultado = nombre;
                    try
                    {
                        if (MessageBox.Show(
                            $"ℹ️ El producto '{existente["nombre"]}' se encuentra desactivado.\n\n¿Desea reactivarlo?",
                            "Producto Inactivo",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            int codProducto = Convert.ToInt32(existente["cod_producto"]);
                            int codTipo = Convert.ToInt32(existente["cod_tipo_producto"]);
                            string nombreTipo = existente["nombre_tipo_producto"]?.ToString() ?? "asociado";

                            if (!productoRepo.TipoProductoEstaActivo(codTipo))
                            {
                                MessageBox.Show(
                                    $"⚠️ No se puede activar el producto '{existente["nombre"]}' porque su tipo de producto ('{nombreTipo}') se encuentra DESACTIVADO.\n\nPrimero debe activarlo desde '⚙️ Gestión de Tipos'.",
                                    "Tipo de Producto Desactivado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                return true;
                            }

                            if (productoRepo.Activar(codProducto))
                            {
                                FinalizarAccionModal("✨ Producto activado correctamente.");
                                return true;
                            }
                        }
                    }
                    finally
                    {
                        _preguntandoReactivacion = false;
                    }
                }
            }

            return false;
        }

        protected override void LimpiarFormularioModal()
        {
            _codProductoSeleccionado = 0;
            _ultimoNombreConsultado = string.Empty;
            cmbTipoProducto.SelectedIndex = -1;
            txtNombre.Clear();
            txtCosto.Clear();
            txtPrecioVenta.Clear();
            txtGanancia.Clear();
            txtStock.Clear();
            txtStockMinimo.Clear();
            dtpFechaVenc.Value = DateTime.Now;
        }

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

            long costo = txtCosto.ObtenerMontoEntero();
            long venta = txtPrecioVenta.ObtenerMontoEntero();
            if (venta < costo)
            {
                DialogResult resp = MessageBox.Show(
                    $"⚠️ El precio de venta ($ {venta:N0}) es MENOR que el precio de costo ($ {costo:N0}), lo que generará pérdida por unidad.\n\n¿Desea guardar el producto de todas formas?",
                    "Precio de Venta Inferior al Costo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (resp != DialogResult.Yes)
                {
                    txtPrecioVenta.Focus();
                    return false;
                }
            }

            return true;
        }

        protected override void GuardarNueva()
        {
            int costo = (int)txtCosto.ObtenerMontoEntero();
            int venta = (int)txtPrecioVenta.ObtenerMontoEntero();
            int ganancia = venta - costo;
            int stock = (int)txtStock.ObtenerMontoEntero();
            int stockMinimo = (int)txtStockMinimo.ObtenerMontoEntero();

            bool ok = productoRepo.Guardar(
                Convert.ToInt32(cmbTipoProducto.SelectedValue),
                txtNombre.Text.Trim(), dtpFechaVenc.Value, costo, venta, ganancia, stock, stockMinimo
            );

            if (ok) FinalizarAccionModal("✨ Producto registrado con éxito en el inventario.");
        }

        protected override void GuardarEdicion()
        {
            int costo = (int)txtCosto.ObtenerMontoEntero();
            int venta = (int)txtPrecioVenta.ObtenerMontoEntero();
            int ganancia = venta - costo;
            int stock = (int)txtStock.ObtenerMontoEntero();
            int stockMinimo = (int)txtStockMinimo.ObtenerMontoEntero();

            bool ok = productoRepo.Modificar(
                _codProductoSeleccionado, Convert.ToInt32(cmbTipoProducto.SelectedValue),
                txtNombre.Text.Trim(), dtpFechaVenc.Value, costo, venta, ganancia, stock, stockMinimo
            );

            if (ok) FinalizarAccionModal("✨ Producto actualizado correctamente.");
        }

        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                int cod = Convert.ToInt32(drv["cod_producto"]);
                string nombre = drv["nombre"]?.ToString() ?? string.Empty;

                if (MessageBox.Show($"❓ ¿Está seguro de desactivar el producto '{nombre}'?", "Confirmar Inactividad", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (productoRepo.Desactivar(cod))
                    {
                        MessageBox.Show("✨ Producto marcado como inactivo correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                int cod = Convert.ToInt32(drv["cod_producto"]);
                string nombre = drv["nombre"]?.ToString() ?? string.Empty;
                int codTipo = Convert.ToInt32(drv["cod_tipo_producto"]);
                string nombreTipo = drv["nombre_tipo_producto"]?.ToString() ?? "asociado";

                if (!productoRepo.TipoProductoEstaActivo(codTipo))
                {
                    MessageBox.Show(
                        $"⚠️ No se puede activar el producto '{nombre}' porque su tipo de producto ('{nombreTipo}') se encuentra DESACTIVADO.\n\nPrimero debe activarlo desde '⚙️ Gestión de Tipos'.",
                        "Tipo de Producto Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"❓ ¿Desea activar el producto '{nombre}'?", "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (productoRepo.Activar(cod))
                    {
                        MessageBox.Show("✨ Producto activado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarGrilla();
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtCosto_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtPrecioVenta_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtStock_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TtxtStockMinimo_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtStockMinimo_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);

        private void TxtCosto_TextChanged(object sender, EventArgs e)
        {
            txtCosto.FormatearTextoAMiles();
            CalcularGananciaAutomatica();
        }

        private void TxtPrecioVenta_TextChanged(object sender, EventArgs e)
        {
            txtPrecioVenta.FormatearTextoAMiles();
            CalcularGananciaAutomatica();
        }

        private void TxtStock_TextChanged(object sender, EventArgs e) => txtStock.FormatearTextoAMiles("");
        private void TxtStockMinimo_TextChanged(object sender, EventArgs e) => txtStockMinimo.FormatearTextoAMiles("");

        private void DgvGrilla_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvGrilla.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
            {
                if (int.TryParse(drv["stock"]?.ToString(), out int stockActual) &&
                    int.TryParse(drv["stock_minimo"]?.ToString(), out int stockMinimo))
                {
                    if (stockActual <= stockMinimo)
                    {
                        e.CellStyle.BackColor = Color.FromArgb(80, 30, 30);
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.SelectionBackColor = Color.FromArgb(120, 40, 40);
                        e.CellStyle.SelectionForeColor = Color.White;
                    }
                }
            }
        }

        private void CalcularGananciaAutomatica()
        {
            if (string.IsNullOrWhiteSpace(txtCosto.Text) || string.IsNullOrWhiteSpace(txtPrecioVenta.Text))
            {
                txtGanancia.Text = "$ 0";
                return;
            }

            long costo = txtCosto.ObtenerMontoEntero();
            long venta = txtPrecioVenta.ObtenerMontoEntero();
            long ganancia = venta - costo;
            txtGanancia.Text = $"$ {ganancia.ToString("N0", new CultureInfo("es-AR"))}";
        }

        private void BtnAdministrarTipos_Click(object sender, EventArgs e) => AbrirModalTiposProducto();

        protected override void FinalizarAccionModal(string mensaje)
        {
            base.FinalizarAccionModal(mensaje);
            if (pnlOverlay != null)
            {
                pnlOverlay.Padding = new Padding(0);
                pnlOverlay.Visible = false;
            }
            if (pnlFormulario != null) pnlFormulario.Visible = false;
            EvaluarEstadoBotones();
            CargarComboBoxes();
        }
    }
}