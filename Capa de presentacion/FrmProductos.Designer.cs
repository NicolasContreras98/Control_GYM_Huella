namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTipoProducto = new System.Windows.Forms.Label();
            this.cmbTipoProducto = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCosto = new System.Windows.Forms.Label();
            this.txtCosto = new System.Windows.Forms.TextBox();
            this.lblVenta = new System.Windows.Forms.Label();
            this.txtPrecioVenta = new System.Windows.Forms.TextBox();
            this.lblGanancia = new System.Windows.Forms.Label();
            this.txtGanancia = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblStockMinimo = new System.Windows.Forms.Label();
            this.txtStockMinimo = new System.Windows.Forms.TextBox();
            this.lblFechaVenc = new System.Windows.Forms.Label();
            this.dtpFechaVenc = new System.Windows.Forms.DateTimePicker();

            // 🌟 COLUMNAS DEL DATAGRIDVIEW
            System.Windows.Forms.DataGridViewTextBoxColumn colNombreTipoProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colPrecioCosto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colPrecioVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colGanancia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colStockMinimo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colFechaVenc = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlOverlay.SuspendLayout();
            this.pnlFormulario.SuspendLayout();
            this.pnlModalHeader.SuspendLayout();
            this.pnlModalContenido.SuspendLayout();
            this.pnlModalFooter.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Text = "🛒 PRODUCTOS E INVENTARIO";

            // 
            // lblTipoProducto
            // 
            this.lblTipoProducto.AutoSize = true;
            this.lblTipoProducto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTipoProducto.Location = new System.Drawing.Point(450, 20);
            this.lblTipoProducto.Text = "* Tipo de Producto:";
            this.lblTipoProducto.Name = "lblTipoProducto";

            // 
            // cmbTipoProducto
            // 
            this.cmbTipoProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoProducto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipoProducto.Location = new System.Drawing.Point(450, 45);
            this.cmbTipoProducto.Size = new System.Drawing.Size(190, 31);
            this.cmbTipoProducto.Name = "cmbTipoProducto";

            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            this.lblNombre.Text = "* Nombre del Producto:";
            this.lblNombre.Name = "lblNombre";

            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(20, 45);
            this.txtNombre.Size = new System.Drawing.Size(410, 30);
            this.txtNombre.Name = "txtNombre";

            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCosto.Location = new System.Drawing.Point(20, 90);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Text = "* Precio Costo:";

            // 
            // txtCosto
            // 
            this.txtCosto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCosto.Location = new System.Drawing.Point(20, 115);
            this.txtCosto.Size = new System.Drawing.Size(190, 30);
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.ShortcutsEnabled = false;
            this.txtCosto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtCosto_KeyPress);
            this.txtCosto.TextChanged += new System.EventHandler(this.TxtCosto_TextChanged);

            // 
            // lblVenta
            // 
            this.lblVenta.AutoSize = true;
            this.lblVenta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblVenta.Location = new System.Drawing.Point(235, 90);
            this.lblVenta.Name = "lblVenta";
            this.lblVenta.Text = "* Precio Venta:";

            // 
            // txtPrecioVenta
            // 
            this.txtPrecioVenta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrecioVenta.Location = new System.Drawing.Point(235, 115);
            this.txtPrecioVenta.Size = new System.Drawing.Size(190, 30);
            this.txtPrecioVenta.Name = "txtPrecioVenta";
            this.txtPrecioVenta.ShortcutsEnabled = false;
            this.txtPrecioVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtPrecioVenta_KeyPress);
            this.txtPrecioVenta.TextChanged += new System.EventHandler(this.TxtPrecioVenta_TextChanged);

            // 
            // lblGanancia
            // 
            this.lblGanancia.AutoSize = true;
            this.lblGanancia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGanancia.Location = new System.Drawing.Point(450, 90);
            this.lblGanancia.Name = "lblGanancia";
            this.lblGanancia.Text = "Ganancia (Auto):";

            // 
            // txtGanancia
            // 
            this.txtGanancia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtGanancia.Location = new System.Drawing.Point(450, 115);
            this.txtGanancia.Size = new System.Drawing.Size(190, 30);
            this.txtGanancia.Name = "txtGanancia";
            this.txtGanancia.ReadOnly = true;
            this.txtGanancia.BackColor = System.Drawing.Color.Gainsboro;

            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStock.Location = new System.Drawing.Point(20, 160);
            this.lblStock.Name = "lblStock";
            this.lblStock.Text = "* Stock Inicial:";

            // 
            // txtStock
            // 
            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStock.Location = new System.Drawing.Point(20, 185);
            this.txtStock.Size = new System.Drawing.Size(190, 30);
            this.txtStock.Name = "txtStock";
            this.txtStock.ShortcutsEnabled = false;
            this.txtStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtStock_KeyPress);
            this.txtStock.TextChanged += new System.EventHandler(this.TxtStock_TextChanged);

            // 
            // lblStockMinimo
            // 
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStockMinimo.Location = new System.Drawing.Point(235, 160);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Text = "* Stock Mínimo:";

            // 
            // txtStockMinimo
            // 
            this.txtStockMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStockMinimo.Location = new System.Drawing.Point(235, 185);
            this.txtStockMinimo.Size = new System.Drawing.Size(190, 30);
            this.txtStockMinimo.Name = "txtStockMinimo";
            this.txtStockMinimo.ShortcutsEnabled = false;
            this.txtStockMinimo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtStockMinimo_KeyPress);
            this.txtStockMinimo.TextChanged += new System.EventHandler(this.TxtStockMinimo_TextChanged);

            // 
            // lblFechaVenc
            // 
            this.lblFechaVenc.AutoSize = true;
            this.lblFechaVenc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFechaVenc.Location = new System.Drawing.Point(450, 160);
            this.lblFechaVenc.Name = "lblFechaVenc";
            this.lblFechaVenc.Text = "Vencimiento (Opc.):";

            // 
            // dtpFechaVenc
            // 
            this.dtpFechaVenc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaVenc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaVenc.Location = new System.Drawing.Point(450, 185);
            this.dtpFechaVenc.Size = new System.Drawing.Size(190, 30);
            this.dtpFechaVenc.Name = "dtpFechaVenc";

            // 
            // dgvGrilla
            // 
            colNombreTipoProducto.DataPropertyName = "nombre_tipo_producto";
            colNombreTipoProducto.HeaderText = "Tipo";
            colNombreTipoProducto.Name = "nombre_tipo_producto";

            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Producto";
            colNombre.Name = "nombre";

            colPrecioCosto.DataPropertyName = "precio_costo";
            colPrecioCosto.HeaderText = "COSTO";
            colPrecioCosto.Name = "precio_costo";
            colPrecioCosto.DefaultCellStyle.Format = "C0";
            colPrecioCosto.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;

            colPrecioVenta.DataPropertyName = "precio_venta";
            colPrecioVenta.HeaderText = "VENTA";
            colPrecioVenta.Name = "precio_venta";
            colPrecioVenta.DefaultCellStyle.Format = "C0";
            colPrecioVenta.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;

            colGanancia.DataPropertyName = "ganancia";
            colGanancia.HeaderText = "GANANCIA";
            colGanancia.Name = "ganancia";
            colGanancia.DefaultCellStyle.Format = "C0";
            colGanancia.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;

            colStock.DataPropertyName = "stock";
            colStock.HeaderText = "Stock Actual";
            colStock.Name = "stock";

            colStockMinimo.DataPropertyName = "stock_minimo";
            colStockMinimo.HeaderText = "Stock Mín.";
            colStockMinimo.Name = "stock_minimo";

            colFechaVenc.DataPropertyName = "fecha_venc";
            colFechaVenc.HeaderText = "Vencimiento";
            colFechaVenc.Name = "fecha_venc";

            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colNombreTipoProducto,
                colNombre,
                colPrecioCosto,
                colPrecioVenta,
                colGanancia,
                colStock,
                colStockMinimo,
                colFechaVenc
            });

            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.lblTipoProducto);
            this.pnlModalContenido.Controls.Add(this.cmbTipoProducto);
            this.pnlModalContenido.Controls.Add(this.lblNombre);
            this.pnlModalContenido.Controls.Add(this.txtNombre);
            this.pnlModalContenido.Controls.Add(this.lblCosto);
            this.pnlModalContenido.Controls.Add(this.txtCosto);
            this.pnlModalContenido.Controls.Add(this.lblVenta);
            this.pnlModalContenido.Controls.Add(this.txtPrecioVenta);
            this.pnlModalContenido.Controls.Add(this.lblGanancia);
            this.pnlModalContenido.Controls.Add(this.txtGanancia);
            this.pnlModalContenido.Controls.Add(this.lblStock);
            this.pnlModalContenido.Controls.Add(this.txtStock);
            this.pnlModalContenido.Controls.Add(this.lblStockMinimo);
            this.pnlModalContenido.Controls.Add(this.txtStockMinimo);
            this.pnlModalContenido.Controls.Add(this.lblFechaVenc);
            this.pnlModalContenido.Controls.Add(this.dtpFechaVenc);

            // 
            // FrmProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmProductos";
            this.Text = "Módulo de Productos";
            this.pnlOverlay.ResumeLayout(false);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlModalHeader.ResumeLayout(false);
            this.pnlModalHeader.PerformLayout();
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.pnlModalFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        protected System.Windows.Forms.Label lblTipoProducto;
        protected System.Windows.Forms.ComboBox cmbTipoProducto;
        protected System.Windows.Forms.Label lblNombre;
        protected System.Windows.Forms.TextBox txtNombre;
        protected System.Windows.Forms.Label lblCosto;
        protected System.Windows.Forms.TextBox txtCosto;
        protected System.Windows.Forms.Label lblVenta;
        protected System.Windows.Forms.TextBox txtPrecioVenta;
        protected System.Windows.Forms.Label lblGanancia;
        protected System.Windows.Forms.TextBox txtGanancia;
        protected System.Windows.Forms.Label lblStock;
        protected System.Windows.Forms.TextBox txtStock;
        protected System.Windows.Forms.Label lblStockMinimo;
        protected System.Windows.Forms.TextBox txtStockMinimo;
        protected System.Windows.Forms.Label lblFechaVenc;
        protected System.Windows.Forms.DateTimePicker dtpFechaVenc;
    }
}