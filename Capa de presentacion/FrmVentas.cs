using Control_Gym.Capa_de_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmVentas : Form
    {
        /* ===================================================== */
        /* 1) 🏗️ CAMPOS / CONSTRUCTOR                          */
        /* ===================================================== */

        private const int MAX_PRODUCTOS_MOSTRADOS = 15;
        private const int MAX_CATEGORIAS_VISIBLES = 10;
        private static readonly CultureInfo CulturaMonedaAR = CultureInfo.GetCultureInfo("es-AR");

        private readonly VentaRepositorio ventaRepo = new VentaRepositorio();
        private string _dniEmpleadoActual = string.Empty;

        // Caché de productos de la categoría seleccionada para búsqueda instantánea
        private DataTable _dtProductosCategoria;
        private bool _actualizandoComboProducto = false;
        private bool _procesandoDniCliente = false;

        // Variables de caché para el producto seleccionado
        private long prodTemporal_Cod = 0;
        private long prodTemporal_Precio = 0;
        private int prodTemporal_Stock = 0;
        private string prodTemporal_Nombre = "";
        private const int MAX_DESCUENTO_EMPLEADO = 15;

        public FrmVentas()
        {
            InitializeComponent();
            this.dgvCarrito.SelectionChanged += DgvCarrito_SelectionChanged;
            this.dgvCarrito.DataBindingComplete += DgvCarrito_DataBindingComplete;
            ConfigurarControlesBusquedaYSteppers();
        }

        private void DgvCarrito_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvCarrito.Columns.Contains("cod_producto"))
                dgvCarrito.Columns["cod_producto"].Visible = false;
        }

        private void ConfigurarControlesBusquedaYSteppers()
        {
            // Documento internacional LATAM (5 a 20 caracteres alfanuméricos o guion)
            mtxtDniCliente.Mask = string.Empty;
            mtxtDniCliente.MaxLength = 20;
            mtxtDniCliente.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtxtDniCliente.KeyPress += MtxtDniCliente_KeyPress;
            mtxtDniCliente.KeyDown += MtxtDniCliente_KeyDown;

            // Categorías: sin buscador, máximo 10 visibles
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.IntegralHeight = false;
            cmbCategoria.MaxDropDownItems = MAX_CATEGORIAS_VISIBLES;

            // Productos: con buscador integrado y límite de ítems mostrados
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProducto.AutoCompleteMode = AutoCompleteMode.None;
            cmbProducto.AutoCompleteSource = AutoCompleteSource.None;
            cmbProducto.IntegralHeight = false;
            cmbProducto.MaxDropDownItems = 10;
            cmbProducto.MaxLength = 60;

            cmbProducto.TextUpdate += CmbProducto_TextUpdate;
            cmbProducto.SelectionChangeCommitted += CmbProducto_SelectionChangeCommitted;
            cmbProducto.KeyDown += CmbProducto_KeyDown;
            cmbProducto.DropDown += CmbProducto_DropDown;

            // Inputs numéricos protegidos contra pegado de texto inválido
            txtCantidad.MaxLength = 5;
            txtDescuentoProd.MaxLength = 3;
            txtCantidad.TextChanged += TxtCantidad_TextChanged;
            txtCantidad.Leave += TxtCantidad_Leave;
            txtDescuentoProd.TextChanged += TxtDescuentoProd_TextChanged;
            txtDescuentoProd.Leave += TxtDescuentoProd_Leave;
        }

        // 2. INICIALIZAR FORMULARIO (Estándar B): Punto de entrada oficial
        public void InicializarFormulario(string dniEmpleado)
        {
            _dniEmpleadoActual = (dniEmpleado ?? string.Empty).Trim().ToUpperInvariant();
            CargarCombosCategorias();
            LimpiarTodo();

            AplicarTemaLocal();

            ActualizarEstadoBotonesCarrito();
        }

        private void AplicarTemaLocal()
        {
            TemaManager.AplicarTemaGlobal(this);

            Label[] stepperLabels = { lblMasCantidad, lblMenosCantidad, lblMasDescuento, lblMenosDescuento };
            foreach (var lbl in stepperLabels)
            {
                lbl.BackColor = TemaManager.FondoElemento;
                lbl.ForeColor = TemaManager.TextoPrincipal;
                lbl.BorderStyle = BorderStyle.FixedSingle;
            }

            mtxtDniCliente.BackColor = TemaManager.FondoElemento;
            mtxtDniCliente.ForeColor = TemaManager.TextoPrincipal;
            mtxtDniCliente.BorderStyle = BorderStyle.FixedSingle;

            txtCantidad.BackColor = TemaManager.FondoElemento;
            txtCantidad.ForeColor = TemaManager.TextoPrincipal;
            txtCantidad.BorderStyle = BorderStyle.FixedSingle;

            txtDescuentoProd.BackColor = TemaManager.FondoElemento;
            txtDescuentoProd.ForeColor = TemaManager.TextoPrincipal;
            txtDescuentoProd.BorderStyle = BorderStyle.FixedSingle;

            cmbCategoria.BackColor = TemaManager.FondoElemento;
            cmbCategoria.ForeColor = TemaManager.TextoPrincipal;
            cmbCategoria.FlatStyle = FlatStyle.Flat;

            cmbProducto.BackColor = TemaManager.FondoElemento;
            cmbProducto.ForeColor = TemaManager.TextoPrincipal;
            cmbProducto.FlatStyle = FlatStyle.Flat;

            cmbMedioPago.BackColor = TemaManager.FondoElemento;
            cmbMedioPago.ForeColor = TemaManager.TextoPrincipal;
            cmbMedioPago.FlatStyle = FlatStyle.Flat;

            TemaManager.AplicarTemaDataGridView(dgvCarrito);
        }

        private static string FormatearMoneda(long monto)
        {
            return monto.ToString("C0", CulturaMonedaAR);
        }

        private static string NormalizarTextoBusqueda(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;

            string descompuesto = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(descompuesto.Length);
            foreach (char c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private int ObtenerStockDisponibleProductoActual()
        {
            if (prodTemporal_Cod == 0) return 0;
            int enCarrito = ObtenerCantidadEnCarrito(prodTemporal_Cod);
            return Math.Max(0, prodTemporal_Stock - enCarrito);
        }

        private int ObtenerCantidadEnCarrito(long codProducto)
        {
            if (!(dgvCarrito.DataSource is DataTable dt)) return 0;

            int total = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (Convert.ToInt64(row["cod_producto"]) == codProducto)
                {
                    total += Convert.ToInt32(row["Cantidad"]);
                }
            }
            return total;
        }

        private void ModificarValorTextBox(TextBox txt, int incremento, int min, int max)
        {
            if (max < min) max = min;

            if (int.TryParse(txt.Text, out int valorActual))
            {
                int nuevoValor = valorActual + incremento;
                if (nuevoValor < min) nuevoValor = min;
                if (nuevoValor > max) nuevoValor = max;
                txt.Text = nuevoValor.ToString();
            }
            else
            {
                txt.Text = min.ToString();
            }
        }

        private void ActualizarPrecioYStockDinamico()
        {
            if (prodTemporal_Cod == 0)
            {
                lblPrecio.Text = $"Precio: {FormatearMoneda(0)}";
                lblStock.Text = "Stock: 0";
                return;
            }

            int stockDisponible = ObtenerStockDisponibleProductoActual();
            int cantidad = int.TryParse(txtCantidad.Text, out int c) ? Math.Max(0, c) : 0;
            int descuento = int.TryParse(txtDescuentoProd.Text, out int d) ? Math.Max(0, Math.Min(100, d)) : 0;

            if (cantidad > stockDisponible)
                cantidad = stockDisponible;

            long descuentoMonetario = (prodTemporal_Precio * descuento) / 100;
            long precioUnitarioFinal = prodTemporal_Precio - descuentoMonetario;
            long precioTotalDinamico = precioUnitarioFinal * cantidad;
            int stockRestante = Math.Max(0, stockDisponible - cantidad);

            lblPrecio.Text = $"Precio: {FormatearMoneda(precioTotalDinamico)}";
            lblStock.Text = $"Stock: {stockRestante}";
        }

        private DialogResult MostrarModalConOverlay(Form modal)
        {
            return OverlayHelper.MostrarDialogoConOverlay(this, modal);
        }

        /* ===================================================== */
        /* 2) 🔍 CLIENTES Y COMBOS (CASCADA + BUSCADOR)          */
        /* ===================================================== */

        private string ObtenerDniClienteLimpio()
        {
            return (mtxtDniCliente.Text ?? string.Empty).Trim().ToUpperInvariant();
        }

        private static bool EsDocumentoValido(string doc)
        {
            if (doc == "0") return true; // Consumidor Final
            return !string.IsNullOrWhiteSpace(doc) &&
                   doc.Length >= 5 &&
                   doc.Length <= 20 &&
                   doc.Any(char.IsDigit) &&
                   doc.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-');
        }

        private void MtxtDniCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
                e.Handled = true;
        }

        private void MtxtDniCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ValidarYBuscarCliente(mostrarAlertaFormato: true);
            }
        }

        private void btnVerificarCliente_Click(object sender, EventArgs e)
        {
            ValidarYBuscarCliente(mostrarAlertaFormato: true);
        }

        private void BuscarClienteAutomatico_TextChanged(object sender, EventArgs e)
        {
            // Mantenido por compatibilidad con el evento vinculado en el Diseñador
        }

        private void ValidarYBuscarCliente(bool mostrarAlertaFormato)
        {
            if (_procesandoDniCliente) return;

            string dniTexto = ObtenerDniClienteLimpio();
            if (string.IsNullOrEmpty(dniTexto))
            {
                if (mostrarAlertaFormato)
                {
                    MessageBox.Show("⚠️ Ingrese el DNI o documento del cliente para verificar.", "Validación de Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mtxtDniCliente.Focus();
                }
                return;
            }

            _procesandoDniCliente = true;
            try
            {
                mtxtDniCliente.Text = dniTexto;

                if (!EsDocumentoValido(dniTexto))
                {
                    if (mostrarAlertaFormato)
                    {
                        MessageBox.Show("⚠️ Ingrese un documento válido (5 a 20 caracteres alfanuméricos o guion).", "Validación de Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        mtxtDniCliente.Focus();
                        mtxtDniCliente.SelectAll();
                    }
                    return;
                }

                if (dniTexto == "0")
                    ventaRepo.AsegurarConsumidorFinal();

                if (ventaRepo.ClienteExiste(dniTexto))
                {
                    string nombre = ventaRepo.ObtenerNombreCliente(dniTexto);
                    string detalle = string.IsNullOrWhiteSpace(nombre) ? "" : $"\nCliente: {nombre}";
                    MessageBox.Show($"✅ Cliente verificado en el sistema.{detalle}", "Validación de Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbCategoria.Focus();
                }
                else
                {
                    using (FrmAgregarCliente frm = new FrmAgregarCliente(dniTexto))
                    {
                        if (MostrarModalConOverlay(frm) == DialogResult.OK && ventaRepo.ClienteExiste(dniTexto))
                        {
                            cmbCategoria.Focus();
                        }
                        else
                        {
                            mtxtDniCliente.Clear();
                            mtxtDniCliente.Focus();
                        }
                    }
                }
            }
            finally
            {
                _procesandoDniCliente = false;
            }
        }

        private void CargarCombosCategorias()
        {
            DataTable dtCat = ventaRepo.ObtenerCategorias();
            cmbCategoria.SelectedIndexChanged -= CmbCategoria_SelectedIndexChanged;
            cmbCategoria.DataSource = dtCat;
            cmbCategoria.DisplayMember = "nombre";
            cmbCategoria.ValueMember = "cod_tipo_producto";
            cmbCategoria.SelectedIndex = -1;
            cmbCategoria.SelectedIndexChanged += CmbCategoria_SelectedIndexChanged;
        }

        private void CmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedValue != null && int.TryParse(cmbCategoria.SelectedValue.ToString(), out int codCat))
            {
                _dtProductosCategoria = ventaRepo.ObtenerProductosPorCategoria(codCat);
                AplicarFiltroProductosEnCombo(string.Empty, abrirDesplegable: false);
                LimpiarDetallesProducto();
                cmbProducto.Focus();
            }
            else
            {
                _dtProductosCategoria = null;
                LimpiarComboProducto();
                LimpiarDetallesProducto();
            }
        }

        private void LimpiarComboProducto()
        {
            _actualizandoComboProducto = true;
            try
            {
                cmbProducto.SelectedIndexChanged -= CmbProducto_SelectedIndexChanged;
                cmbProducto.DataSource = null;
                cmbProducto.Items.Clear();
                cmbProducto.Text = string.Empty;
                cmbProducto.SelectedIndexChanged += CmbProducto_SelectedIndexChanged;
            }
            finally
            {
                _actualizandoComboProducto = false;
            }
        }

        private void AplicarFiltroProductosEnCombo(string textoBusqueda, bool abrirDesplegable)
        {
            if (_dtProductosCategoria == null)
            {
                LimpiarComboProducto();
                return;
            }

            string filtroNorm = NormalizarTextoBusqueda(textoBusqueda);
            DataTable dtFiltrado = _dtProductosCategoria.Clone();

            var filasCoincidentes = _dtProductosCategoria.AsEnumerable()
                .Where(r =>
                {
                    if (string.IsNullOrEmpty(filtroNorm)) return true;
                    string nombre = NormalizarTextoBusqueda(r.Field<string>("nombre"));
                    return nombre.Contains(filtroNorm);
                })
                .Take(MAX_PRODUCTOS_MOSTRADOS);

            foreach (DataRow fila in filasCoincidentes)
            {
                dtFiltrado.ImportRow(fila);
            }

            int posCursor = cmbProducto.SelectionStart;

            _actualizandoComboProducto = true;
            try
            {
                cmbProducto.SelectedIndexChanged -= CmbProducto_SelectedIndexChanged;
                cmbProducto.DataSource = dtFiltrado;
                cmbProducto.DisplayMember = "nombre";
                cmbProducto.ValueMember = "cod_producto";
                cmbProducto.SelectedIndex = -1;

                cmbProducto.Text = textoBusqueda;
                cmbProducto.SelectionStart = Math.Min(posCursor, cmbProducto.Text.Length);
                cmbProducto.SelectionLength = 0;

                cmbProducto.SelectedIndexChanged += CmbProducto_SelectedIndexChanged;
            }
            finally
            {
                _actualizandoComboProducto = false;
            }

            if (abrirDesplegable)
            {
                if (dtFiltrado.Rows.Count > 0)
                {
                    if (!cmbProducto.DroppedDown)
                    {
                        cmbProducto.DroppedDown = true;
                        Cursor.Current = Cursors.Default;
                    }
                }
                else if (cmbProducto.DroppedDown)
                {
                    cmbProducto.DroppedDown = false;
                }
            }
        }

        private void CmbProducto_TextUpdate(object sender, EventArgs e)
        {
            if (_actualizandoComboProducto) return;

            string textoActual = cmbProducto.Text;

            if (prodTemporal_Cod != 0 &&
                !string.Equals(textoActual.Trim(), prodTemporal_Nombre, StringComparison.OrdinalIgnoreCase))
            {
                LimpiarDetallesProducto();
            }

            AplicarFiltroProductosEnCombo(textoActual, abrirDesplegable: true);
        }

        private void CmbProducto_DropDown(object sender, EventArgs e)
        {
            if (_actualizandoComboProducto || _dtProductosCategoria == null) return;

            if (prodTemporal_Cod != 0 &&
                string.Equals(cmbProducto.Text.Trim(), prodTemporal_Nombre, StringComparison.OrdinalIgnoreCase))
            {
                AplicarFiltroProductosEnCombo(string.Empty, abrirDesplegable: false);
            }
        }

        private void CmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_actualizandoComboProducto) return;

            if (cmbProducto.SelectedItem is DataRowView fila)
            {
                CargarProductoDesdeFila(fila);
            }
        }

        private void CmbProducto_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (_actualizandoComboProducto) return;

            if (cmbProducto.SelectedItem is DataRowView fila)
            {
                CargarProductoDesdeFila(fila);
                txtCantidad.Focus();
                txtCantidad.SelectAll();
            }
        }

        private void CmbProducto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && cmbProducto.SelectedItem is DataRowView fila)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                cmbProducto.DroppedDown = false;
                CargarProductoDesdeFila(fila);
                txtCantidad.Focus();
                txtCantidad.SelectAll();
            }
        }

        private void CargarProductoDesdeFila(DataRowView fila)
        {
            prodTemporal_Cod = Convert.ToInt64(fila["cod_producto"]);
            prodTemporal_Nombre = fila["nombre"].ToString();
            prodTemporal_Precio = Convert.ToInt64(fila["precio_venta"]);
            prodTemporal_Stock = Convert.ToInt32(fila["stock"]);

            int stockDisponible = ObtenerStockDisponibleProductoActual();
            txtCantidad.Text = stockDisponible > 0 ? "1" : "0";
            txtDescuentoProd.Text = "0";

            ActualizarPrecioYStockDinamico();
        }

        /* ===================================================== */
        /* 3) 🛒 LÓGICA DEL CARRITO Y VISIBILIDAD DINÁMICA       */
        /* ===================================================== */

        public void ActualizarTotalCaja()
        {
            if (dgvCarrito.DataSource is DataTable dtCarrito)
            {
                long total = 0;
                foreach (DataRow row in dtCarrito.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        total += Convert.ToInt64(row["Subtotal"]);
                    }
                }
                lblTotalMonto.Text = FormatearMoneda(total);
            }
            ActualizarEstadoBotonesCarrito();
            ActualizarPrecioYStockDinamico();
        }

        private void ActualizarEstadoBotonesCarrito()
        {
            bool tieneProductos = false;
            if (dgvCarrito.DataSource is DataTable dtCarrito)
            {
                int countVigentes = 0;
                foreach (DataRow r in dtCarrito.Rows)
                {
                    if (r.RowState != DataRowState.Deleted) countVigentes++;
                }
                tieneProductos = countVigentes > 0;
            }

            btnCancelar.Visible = tieneProductos;
            btnCobrar.Visible = tieneProductos;
            cmbMedioPago.Visible = tieneProductos;
            lblMedioPago.Visible = tieneProductos;
            lblTotalTitulo.Visible = tieneProductos;
            lblTotalMonto.Visible = tieneProductos;

            bool filaSeleccionada = tieneProductos && dgvCarrito.SelectedRows.Count > 0;
            btnEliminarLinea.Visible = filaSeleccionada;
        }

        private void DgvCarrito_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotonesCarrito();
        }

        private void LimpiarDetallesProducto()
        {
            lblPrecio.Text = $"Precio: {FormatearMoneda(0)}";
            lblStock.Text = "Stock: 0";
            txtCantidad.Text = "1";
            txtDescuentoProd.Text = "0";

            prodTemporal_Cod = 0;
            prodTemporal_Precio = 0;
            prodTemporal_Stock = 0;
            prodTemporal_Nombre = "";
        }

        private void LimpiarTodo()
        {
            _procesandoDniCliente = true;
            try
            {
                mtxtDniCliente.Clear();
            }
            finally
            {
                _procesandoDniCliente = false;
            }

            if (dgvCarrito.DataSource is DataTable dtCarrito)
            {
                dtCarrito.Clear();
                dtCarrito.AcceptChanges();
            }

            if (cmbMedioPago.Items.Count > 0)
                cmbMedioPago.SelectedIndex = 0;

            _dtProductosCategoria = null;
            cmbCategoria.SelectedIndex = -1;
            LimpiarComboProducto();

            LimpiarDetallesProducto();
            ActualizarTotalCaja();
        }

        /* ===================================================== */
        /* 4) 💾 OPERACIONES DE VENTA Y EVENTOS DE UI            */
        /* ===================================================== */

        private void AgregarAlCarrito_Click(object sender, EventArgs e)
        {
            if (prodTemporal_Cod == 0)
            {
                MessageBox.Show("⚠️ Primero seleccione una categoría y un producto válido de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProducto.Focus();
                return;
            }

            int cantidad = int.TryParse(txtCantidad.Text, out int c) ? c : 0;
            int descuento = int.TryParse(txtDescuentoProd.Text, out int d) ? d : -1;

            if (cantidad <= 0 || descuento < 0 || descuento > 100)
            {
                MessageBox.Show("⚠️ Cantidad o Descuento inválidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!SesionUsuario.EsAdministrador && descuento > MAX_DESCUENTO_EMPLEADO)
            {
                MessageBox.Show(
                    $"🚫 Su rol permite aplicar hasta un {MAX_DESCUENTO_EMPLEADO}% de descuento por producto.\n\nPara descuentos mayores se requiere autorización de un Administrador.",
                    "Límite de Descuento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtDescuentoProd.Text = MAX_DESCUENTO_EMPLEADO.ToString();
                txtDescuentoProd.Focus();
                return;
            }

            DataTable dtCarrito = dgvCarrito.DataSource as DataTable;
            if (dtCarrito == null) return;

            int cantidadEnCarrito = ObtenerCantidadEnCarrito(prodTemporal_Cod);

            if ((cantidadEnCarrito + cantidad) > prodTemporal_Stock)
            {
                MessageBox.Show($"⚠️ El stock es insuficiente. Stock total: {prodTemporal_Stock}, ya en carrito: {cantidadEnCarrito}.", "Sin Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            long descuentoMonetario = (prodTemporal_Precio * descuento) / 100;
            long precioFinal = prodTemporal_Precio - descuentoMonetario;
            long subtotal = precioFinal * cantidad;

            DataRow filaExistente = null;
            foreach (DataRow row in dtCarrito.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                if (Convert.ToInt64(row["cod_producto"]) == prodTemporal_Cod &&
                    Convert.ToInt32(row["Descuento %"]) == descuento)
                {
                    filaExistente = row;
                    break;
                }
            }

            if (filaExistente != null)
            {
                int nuevaCantidad = Convert.ToInt32(filaExistente["Cantidad"]) + cantidad;
                filaExistente["Cantidad"] = nuevaCantidad;
                filaExistente["Subtotal"] = precioFinal * nuevaCantidad;
            }
            else
            {
                dtCarrito.Rows.Add(prodTemporal_Cod, prodTemporal_Nombre, prodTemporal_Precio, cantidad, descuento, subtotal);
            }

            dtCarrito.AcceptChanges();

            _dtProductosCategoria = null;
            cmbCategoria.SelectedIndex = -1;
            LimpiarComboProducto();
            LimpiarDetallesProducto();
            ActualizarTotalCaja();
            cmbCategoria.Focus();
        }

        private void EliminarFilaCarrito_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.SelectedRows.Count > 0 && dgvCarrito.DataSource is DataTable dtCarrito)
            {
                if (dgvCarrito.SelectedRows[0].DataBoundItem is DataRowView drv)
                {
                    drv.Row.Delete();
                    dtCarrito.AcceptChanges();
                }
                else
                {
                    dgvCarrito.Rows.RemoveAt(dgvCarrito.SelectedRows[0].Index);
                    dtCarrito.AcceptChanges();
                }

                ActualizarTotalCaja();
            }
        }

        private void Cobrar_Click(object sender, EventArgs e)
        {
            DataTable dtCarrito = dgvCarrito.DataSource as DataTable;
            if (dtCarrito == null) return;

            var filasVigentes = dtCarrito.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .ToList();

            if (filasVigentes.Count == 0)
            {
                MessageBox.Show("🛒 El carrito está vacío.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string dniCliente = ObtenerDniClienteLimpio();
            if (!EsDocumentoValido(dniCliente))
            {
                MessageBox.Show("👤 Ingrese un documento de cliente válido (5 a 20 caracteres alfanuméricos o guion).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtDniCliente.Focus();
                return;
            }

            if (dniCliente == "0")
                ventaRepo.AsegurarConsumidorFinal();

            if (!ventaRepo.ClienteExiste(dniCliente))
            {
                using (FrmAgregarCliente frm = new FrmAgregarCliente(dniCliente))
                {
                    if (MostrarModalConOverlay(frm) != DialogResult.OK || !ventaRepo.ClienteExiste(dniCliente))
                    {
                        MessageBox.Show("👤 El cliente ingresado no está registrado. Complete el alta del cliente antes de cobrar.", "Cliente No Registrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        mtxtDniCliente.Focus();
                        return;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(_dniEmpleadoActual))
            {
                MessageBox.Show("🚨 Sesión de empleado inválida. Vuelva a iniciar sesión.", "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (SesionUsuario.IdSesionCaja <= 0)
            {
                MessageBox.Show("🚨 No hay una sesión de caja ABIERTA registrada. Vaya al módulo de Caja y ábrala primero.", "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbMedioPago.SelectedItem == null)
            {
                MessageBox.Show("💳 Seleccione un medio de pago válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMedioPago.Focus();
                return;
            }

            var cantidadesPorProducto = new Dictionary<long, int>();
            long total = 0;
            List<DetalleVentaDTO> detalles = new List<DetalleVentaDTO>();
            List<string> resumenProductos = new List<string>();

            foreach (DataRow row in filasVigentes)
            {
                long codProd = Convert.ToInt64(row["cod_producto"]);
                long subtotal = Convert.ToInt64(row["Subtotal"]);
                int cantidad = Convert.ToInt32(row["Cantidad"]);
                int descuento = Convert.ToInt32(row["Descuento %"]);
                string nombreProd = row["Producto"].ToString();

                if (cantidad <= 0 || subtotal < 0)
                {
                    MessageBox.Show($"⚠️ El producto '{nombreProd}' tiene valores inválidos en el carrito.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!SesionUsuario.EsAdministrador && descuento > MAX_DESCUENTO_EMPLEADO)
                {
                    MessageBox.Show($"🚫 El producto '{nombreProd}' supera el descuento máximo permitido ({MAX_DESCUENTO_EMPLEADO}%).", "Límite de Descuento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cantidadesPorProducto.ContainsKey(codProd))
                    cantidadesPorProducto[codProd] += cantidad;
                else
                    cantidadesPorProducto[codProd] = cantidad;

                total += subtotal;

                detalles.Add(new DetalleVentaDTO
                {
                    CodProducto = codProd,
                    Cantidad = cantidad,
                    Descuento = descuento,
                    Subtotal = subtotal
                });

                resumenProductos.Add($"{cantidad}x {nombreProd}");
            }

            if (total <= 0)
            {
                MessageBox.Show("⚠️ El total a cobrar debe ser mayor a $ 0.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var kvp in cantidadesPorProducto)
            {
                DataTable dtProdActual = ventaRepo.ObtenerProductoParaVenta(kvp.Key);
                if (dtProdActual == null || dtProdActual.Rows.Count == 0)
                {
                    MessageBox.Show($"🚨 El producto con código {kvp.Key} ya no se encuentra activo en el catálogo.", "Producto No Disponible", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int stockBd = Convert.ToInt32(dtProdActual.Rows[0]["stock"]);
                string nombreBd = dtProdActual.Rows[0]["nombre"].ToString();
                if (kvp.Value > stockBd)
                {
                    MessageBox.Show($"⚠️ Stock insuficiente para '{nombreBd}'.\nDisponible en sistema: {stockBd} | Solicitado: {kvp.Value}.", "Stock Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string nombreCliente = ventaRepo.ObtenerNombreCliente(dniCliente);
            if (string.IsNullOrWhiteSpace(nombreCliente)) nombreCliente = "Doc. " + dniCliente;

            string conceptoFinal = string.Join(", ", resumenProductos) + " | Cliente: " + nombreCliente;
            if (conceptoFinal.Length > 200) conceptoFinal = conceptoFinal.Substring(0, 197) + "...";

            if (MessageBox.Show($"❓ ¿Confirmar venta por {FormatearMoneda(total)}?", "Confirmar Cobro", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool exito = ventaRepo.RealizarVenta(
                    dniCliente,
                    _dniEmpleadoActual,
                    SesionUsuario.IdSesionCaja,
                    cmbMedioPago.SelectedItem.ToString(),
                    0,
                    total,
                    detalles,
                    conceptoFinal
                );

                if (exito)
                {
                    MessageBox.Show("✨ ¡Venta registrada y cobrada exitosamente!", "Venta Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarTodo();
                }
            }
        }

        // Eventos manejadores de controles estipulados en el Diseñador
        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        private void txtDescuentoProd_KeyPress(object sender, KeyPressEventArgs e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);

        private void TxtCantidad_TextChanged(object sender, EventArgs e)
        {
            string limpio = new string((txtCantidad.Text ?? string.Empty).Where(char.IsDigit).ToArray());
            if (txtCantidad.Text != limpio)
            {
                txtCantidad.Text = limpio;
                txtCantidad.SelectionStart = txtCantidad.Text.Length;
                return;
            }

            if (prodTemporal_Cod != 0 && int.TryParse(limpio, out int cant))
            {
                int stockMax = ObtenerStockDisponibleProductoActual();
                if (stockMax > 0 && cant > stockMax)
                {
                    txtCantidad.Text = stockMax.ToString();
                    txtCantidad.SelectionStart = txtCantidad.Text.Length;
                    return;
                }
            }

            ActualizarPrecioYStockDinamico();
        }

        private void TxtCantidad_Leave(object sender, EventArgs e)
        {
            int stockMax = ObtenerStockDisponibleProductoActual();
            if (!int.TryParse(txtCantidad.Text, out int cant) || cant <= 0)
            {
                txtCantidad.Text = (prodTemporal_Cod != 0 && stockMax == 0) ? "0" : "1";
            }
            else if (prodTemporal_Cod != 0 && stockMax > 0 && cant > stockMax)
            {
                txtCantidad.Text = stockMax.ToString();
            }

            ActualizarPrecioYStockDinamico();
        }

        private void TxtDescuentoProd_TextChanged(object sender, EventArgs e)
        {
            string limpio = new string((txtDescuentoProd.Text ?? string.Empty).Where(char.IsDigit).ToArray());
            if (txtDescuentoProd.Text != limpio)
            {
                txtDescuentoProd.Text = limpio;
                txtDescuentoProd.SelectionStart = txtDescuentoProd.Text.Length;
                return;
            }

            if (int.TryParse(limpio, out int desc) && desc > 100)
            {
                txtDescuentoProd.Text = "100";
                txtDescuentoProd.SelectionStart = txtDescuentoProd.Text.Length;
                return;
            }

            ActualizarPrecioYStockDinamico();
        }

        private void TxtDescuentoProd_Leave(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDescuentoProd.Text, out int desc) || desc < 0)
                txtDescuentoProd.Text = "0";
            else if (desc > 100)
                txtDescuentoProd.Text = "100";

            ActualizarPrecioYStockDinamico();
        }

        private void lblMasCantidad_Click(object sender, EventArgs e)
        {
            if (prodTemporal_Cod != 0)
            {
                int stockDisponible = ObtenerStockDisponibleProductoActual();
                if (stockDisponible <= 0) return;
                ModificarValorTextBox(txtCantidad, 1, 1, stockDisponible);
                return;
            }

            ModificarValorTextBox(txtCantidad, 1, 1, 999);
        }

        private void lblMenosCantidad_Click(object sender, EventArgs e)
        {
            ModificarValorTextBox(txtCantidad, -1, 1, 999);
        }

        private void lblMasDescuento_Click(object sender, EventArgs e)
        {
            int maxDesc = SesionUsuario.EsAdministrador ? 100 : MAX_DESCUENTO_EMPLEADO;
            ModificarValorTextBox(txtDescuentoProd, 10, 0, maxDesc);
        }
        private void lblMenosDescuento_Click(object sender, EventArgs e) => ModificarValorTextBox(txtDescuentoProd, -10, 0, 100);

        private void lblStepper_MouseEnter(object sender, EventArgs e) { if (sender is Label lbl) lbl.BackColor = TemaManager.AcentoHover; }
        private void lblStepper_MouseLeave(object sender, EventArgs e) { if (sender is Label lbl) lbl.BackColor = TemaManager.FondoElemento; }

        private void btnCancelar_Click(object sender, EventArgs e) => LimpiarTodo();

        private void mtxtDniCliente_Enter(object sender, EventArgs e)
        {
            MetodosReutilizables.MoverCursorAlInicio(mtxtDniCliente);
        }

        public void dtCarrito_RowChanged_1(object sender, DataRowChangeEventArgs e) => ActualizarTotalCaja();
        public void dtCarrito_RowDeleted_1(object sender, DataRowChangeEventArgs e) => ActualizarTotalCaja();
    }
}