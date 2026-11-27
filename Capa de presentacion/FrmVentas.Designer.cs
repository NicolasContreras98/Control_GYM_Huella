using System;

namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Data.DataTable dtCarrito;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFondo = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpIzquierda = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTituloAgregar = new System.Windows.Forms.Panel();
            this.lblTituloAgregar = new System.Windows.Forms.Label();
            this.pnlAgregar = new System.Windows.Forms.Panel();
            this.tlpAgregar = new System.Windows.Forms.TableLayoutPanel();
            this.lblDniCliente = new System.Windows.Forms.Label();
            this.tlpDniCliente = new System.Windows.Forms.TableLayoutPanel();
            this.mtxtDniCliente = new System.Windows.Forms.MaskedTextBox();
            this.btnVerificarCliente = new System.Windows.Forms.Button();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cmbProducto = new System.Windows.Forms.ComboBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblDescuentoProd = new System.Windows.Forms.Label();
            this.tlpCantidad = new System.Windows.Forms.TableLayoutPanel();
            this.lblMenosCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblMasCantidad = new System.Windows.Forms.Label();
            this.tlpDescuento = new System.Windows.Forms.TableLayoutPanel();
            this.lblMenosDescuento = new System.Windows.Forms.Label();
            this.txtDescuentoProd = new System.Windows.Forms.TextBox();
            this.lblMasDescuento = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.tlpDerecha = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTituloCarrito = new System.Windows.Forms.Panel();
            this.lblTituloCarrito = new System.Windows.Forms.Label();
            this.pnlCarrito = new System.Windows.Forms.Panel();
            this.tlpCarrito = new System.Windows.Forms.TableLayoutPanel();
            this.dgvCarrito = new System.Windows.Forms.DataGridView();
            this.btnEliminarLinea = new System.Windows.Forms.Button();
            this.pnlTituloCobro = new System.Windows.Forms.Panel();
            this.lblTituloCobro = new System.Windows.Forms.Label();
            this.pnlCobro = new System.Windows.Forms.Panel();
            this.tlpCobro = new System.Windows.Forms.TableLayoutPanel();
            this.lblMedioPago = new System.Windows.Forms.Label();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.cmbMedioPago = new System.Windows.Forms.ComboBox();
            this.lblTotalMonto = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.pnlFondo.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.tlpIzquierda.SuspendLayout();
            this.pnlTituloAgregar.SuspendLayout();
            this.pnlAgregar.SuspendLayout();
            this.tlpAgregar.SuspendLayout();
            this.tlpDniCliente.SuspendLayout();
            this.tlpCantidad.SuspendLayout();
            this.tlpDescuento.SuspendLayout();
            this.tlpDerecha.SuspendLayout();
            this.pnlTituloCarrito.SuspendLayout();
            this.pnlCarrito.SuspendLayout();
            this.tlpCarrito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).BeginInit();
            this.pnlTituloCobro.SuspendLayout();
            this.pnlCobro.SuspendLayout();
            this.tlpCobro.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFondo
            // 
            this.pnlFondo.Controls.Add(this.tlpMain);
            this.pnlFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFondo.Location = new System.Drawing.Point(0, 0);
            this.pnlFondo.Name = "pnlFondo";
            this.pnlFondo.Size = new System.Drawing.Size(1333, 738);
            this.pnlFondo.TabIndex = 0;
            this.pnlFondo.Tag = "FondoPrincipal";
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.tlpIzquierda, 0, 0);
            this.tlpMain.Controls.Add(this.tlpDerecha, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1333, 738);
            this.tlpMain.TabIndex = 0;
            // 
            // tlpIzquierda
            // 
            this.tlpIzquierda.ColumnCount = 1;
            this.tlpIzquierda.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIzquierda.Controls.Add(this.pnlTituloAgregar, 0, 0);
            this.tlpIzquierda.Controls.Add(this.pnlAgregar, 0, 1);
            this.tlpIzquierda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIzquierda.Location = new System.Drawing.Point(0, 0);
            this.tlpIzquierda.Margin = new System.Windows.Forms.Padding(0);
            this.tlpIzquierda.Name = "tlpIzquierda";
            this.tlpIzquierda.RowCount = 2;
            this.tlpIzquierda.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tlpIzquierda.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIzquierda.Size = new System.Drawing.Size(360, 738);
            this.tlpIzquierda.TabIndex = 0;
            // 
            // pnlTituloAgregar
            // 
            this.pnlTituloAgregar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTituloAgregar.Controls.Add(this.lblTituloAgregar);
            this.pnlTituloAgregar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTituloAgregar.Location = new System.Drawing.Point(10, 10);
            this.pnlTituloAgregar.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            this.pnlTituloAgregar.Name = "pnlTituloAgregar";
            this.pnlTituloAgregar.Size = new System.Drawing.Size(340, 51);
            this.pnlTituloAgregar.TabIndex = 0;
            this.pnlTituloAgregar.Tag = "FondoSecundario";
            // 
            // lblTituloAgregar
            // 
            this.lblTituloAgregar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloAgregar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloAgregar.Location = new System.Drawing.Point(0, 0);
            this.lblTituloAgregar.Margin = new System.Windows.Forms.Padding(0);
            this.lblTituloAgregar.Name = "lblTituloAgregar";
            this.lblTituloAgregar.Size = new System.Drawing.Size(338, 49);
            this.lblTituloAgregar.TabIndex = 0;
            this.lblTituloAgregar.Tag = "TituloModal";
            this.lblTituloAgregar.Text = "🔍 BÚSQUEDA Y CLIENTE";
            this.lblTituloAgregar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlAgregar
            // 
            this.pnlAgregar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAgregar.Controls.Add(this.tlpAgregar);
            this.pnlAgregar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.pnlAgregar.Location = new System.Drawing.Point(10, 71);
            this.pnlAgregar.Margin = new System.Windows.Forms.Padding(10, 5, 10, 10);
            this.pnlAgregar.Name = "pnlAgregar";
            this.pnlAgregar.Padding = new System.Windows.Forms.Padding(14);
            this.pnlAgregar.Size = new System.Drawing.Size(340, 657);
            this.pnlAgregar.TabIndex = 1;
            this.pnlAgregar.Tag = "FondoSecundario";
            // 
            // tlpAgregar
            // 
            this.tlpAgregar.ColumnCount = 2;
            this.tlpAgregar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAgregar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAgregar.Controls.Add(this.lblDniCliente, 0, 0);
            this.tlpAgregar.Controls.Add(this.tlpDniCliente, 0, 1);
            this.tlpAgregar.Controls.Add(this.lblCategoria, 0, 2);
            this.tlpAgregar.Controls.Add(this.cmbCategoria, 0, 3);
            this.tlpAgregar.Controls.Add(this.lblProducto, 0, 4);
            this.tlpAgregar.Controls.Add(this.cmbProducto, 0, 5);
            this.tlpAgregar.Controls.Add(this.lblPrecio, 0, 6);
            this.tlpAgregar.Controls.Add(this.lblStock, 1, 6);
            this.tlpAgregar.Controls.Add(this.lblCantidad, 0, 7);
            this.tlpAgregar.Controls.Add(this.lblDescuentoProd, 1, 7);
            this.tlpAgregar.Controls.Add(this.tlpCantidad, 0, 8);
            this.tlpAgregar.Controls.Add(this.tlpDescuento, 1, 8);
            this.tlpAgregar.Controls.Add(this.btnAgregar, 0, 10);
            this.tlpAgregar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAgregar.Location = new System.Drawing.Point(14, 14);
            this.tlpAgregar.Name = "tlpAgregar";
            this.tlpAgregar.RowCount = 12;
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 13F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tlpAgregar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAgregar.Size = new System.Drawing.Size(310, 627);
            this.tlpAgregar.TabIndex = 0;
            // 
            // lblDniCliente
            // 
            this.lblDniCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDniCliente.AutoSize = true;
            this.tlpAgregar.SetColumnSpan(this.lblDniCliente, 2);
            this.lblDniCliente.Location = new System.Drawing.Point(0, 0);
            this.lblDniCliente.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblDniCliente.Name = "lblDniCliente";
            this.lblDniCliente.Size = new System.Drawing.Size(136, 22);
            this.lblDniCliente.TabIndex = 0;
            this.lblDniCliente.Text = "🪪 DNI Cliente:";
            // 
            // tlpDniCliente
            // 
            this.tlpDniCliente.ColumnCount = 2;
            this.tlpAgregar.SetColumnSpan(this.tlpDniCliente, 2);
            this.tlpDniCliente.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDniCliente.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpDniCliente.Controls.Add(this.mtxtDniCliente, 0, 0);
            this.tlpDniCliente.Controls.Add(this.btnVerificarCliente, 1, 0);
            this.tlpDniCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDniCliente.Location = new System.Drawing.Point(0, 22);
            this.tlpDniCliente.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDniCliente.Name = "tlpDniCliente";
            this.tlpDniCliente.RowCount = 1;
            this.tlpDniCliente.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDniCliente.Size = new System.Drawing.Size(310, 38);
            this.tlpDniCliente.TabIndex = 1;
            // 
            // mtxtDniCliente
            // 
            this.mtxtDniCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.mtxtDniCliente.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.mtxtDniCliente.Location = new System.Drawing.Point(0, 3);
            this.mtxtDniCliente.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.mtxtDniCliente.Mask = "00.000.000";
            this.mtxtDniCliente.Name = "mtxtDniCliente";
            this.mtxtDniCliente.Size = new System.Drawing.Size(182, 32);
            this.mtxtDniCliente.TabIndex = 0;
            this.mtxtDniCliente.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.mtxtDniCliente.TextChanged += new System.EventHandler(this.BuscarClienteAutomatico_TextChanged);
            this.mtxtDniCliente.Enter += new System.EventHandler(this.mtxtDniCliente_Enter);
            // 
            // btnVerificarCliente
            // 
            this.btnVerificarCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerificarCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerificarCliente.FlatAppearance.BorderSize = 0;
            this.btnVerificarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerificarCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnVerificarCliente.ForeColor = System.Drawing.Color.White;
            this.btnVerificarCliente.Location = new System.Drawing.Point(190, 3);
            this.btnVerificarCliente.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnVerificarCliente.Name = "btnVerificarCliente";
            this.btnVerificarCliente.Size = new System.Drawing.Size(120, 32);
            this.btnVerificarCliente.TabIndex = 1;
            this.btnVerificarCliente.Tag = "Primario";
            this.btnVerificarCliente.Text = "🔎 Verificar";
            this.btnVerificarCliente.UseVisualStyleBackColor = false;
            this.btnVerificarCliente.Click += new System.EventHandler(this.btnVerificarCliente_Click);
            // 
            // lblCategoria
            // 
            this.lblCategoria.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCategoria.AutoSize = true;
            this.tlpAgregar.SetColumnSpan(this.lblCategoria, 2);
            this.lblCategoria.Location = new System.Drawing.Point(0, 63);
            this.lblCategoria.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(230, 23);
            this.lblCategoria.TabIndex = 2;
            this.lblCategoria.Text = "📂 1. Seleccione Categoría:";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpAgregar.SetColumnSpan(this.cmbCategoria, 2);
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCategoria.IntegralHeight = false;
            this.cmbCategoria.Location = new System.Drawing.Point(0, 86);
            this.cmbCategoria.Margin = new System.Windows.Forms.Padding(0);
            this.cmbCategoria.MaxDropDownItems = 10;
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(310, 33);
            this.cmbCategoria.TabIndex = 3;
            // 
            // lblProducto
            // 
            this.lblProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProducto.AutoSize = true;
            this.tlpAgregar.SetColumnSpan(this.lblProducto, 2);
            this.lblProducto.Location = new System.Drawing.Point(0, 127);
            this.lblProducto.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(258, 23);
            this.lblProducto.TabIndex = 4;
            this.lblProducto.Text = "🛍️ 2. Buscar / Elegir Producto:";
            // 
            // cmbProducto
            // 
            this.cmbProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpAgregar.SetColumnSpan(this.cmbProducto, 2);
            this.cmbProducto.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbProducto.IntegralHeight = false;
            this.cmbProducto.Location = new System.Drawing.Point(0, 150);
            this.cmbProducto.Margin = new System.Windows.Forms.Padding(0);
            this.cmbProducto.MaxDropDownItems = 10;
            this.cmbProducto.MaxLength = 60;
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.Size = new System.Drawing.Size(310, 33);
            this.cmbProducto.TabIndex = 5;
            // 
            // lblPrecio
            // 
            this.lblPrecio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(0, 191);
            this.lblPrecio.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(123, 23);
            this.lblPrecio.TabIndex = 6;
            this.lblPrecio.Text = "💲 Precio: $ 0";
            // 
            // lblStock
            // 
            this.lblStock.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(155, 191);
            this.lblStock.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(105, 23);
            this.lblStock.TabIndex = 7;
            this.lblStock.Text = "📦 Stock: 0";
            // 
            // lblCantidad
            // 
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(0, 221);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(117, 23);
            this.lblCantidad.TabIndex = 8;
            this.lblCantidad.Text = "🔢 Cantidad:";
            // 
            // lblDescuentoProd
            // 
            this.lblDescuentoProd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDescuentoProd.AutoSize = true;
            this.lblDescuentoProd.Location = new System.Drawing.Point(155, 221);
            this.lblDescuentoProd.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.lblDescuentoProd.Name = "lblDescuentoProd";
            this.lblDescuentoProd.Size = new System.Drawing.Size(118, 23);
            this.lblDescuentoProd.TabIndex = 10;
            this.lblDescuentoProd.Text = "🏷️ Desc. (%):";
            // 
            // tlpCantidad
            // 
            this.tlpCantidad.ColumnCount = 3;
            this.tlpCantidad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpCantidad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCantidad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpCantidad.Controls.Add(this.lblMenosCantidad, 0, 0);
            this.tlpCantidad.Controls.Add(this.txtCantidad, 1, 0);
            this.tlpCantidad.Controls.Add(this.lblMasCantidad, 2, 0);
            this.tlpCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCantidad.Location = new System.Drawing.Point(0, 244);
            this.tlpCantidad.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.tlpCantidad.Name = "tlpCantidad";
            this.tlpCantidad.RowCount = 1;
            this.tlpCantidad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCantidad.Size = new System.Drawing.Size(140, 41);
            this.tlpCantidad.TabIndex = 11;
            // 
            // lblMenosCantidad
            // 
            this.lblMenosCantidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMenosCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMenosCantidad.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenosCantidad.Location = new System.Drawing.Point(0, 5);
            this.lblMenosCantidad.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblMenosCantidad.MaximumSize = new System.Drawing.Size(0, 30);
            this.lblMenosCantidad.MinimumSize = new System.Drawing.Size(0, 30);
            this.lblMenosCantidad.Name = "lblMenosCantidad";
            this.lblMenosCantidad.Size = new System.Drawing.Size(30, 30);
            this.lblMenosCantidad.TabIndex = 0;
            this.lblMenosCantidad.Text = "➖";
            this.lblMenosCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenosCantidad.Click += new System.EventHandler(this.lblMenosCantidad_Click);
            this.lblMenosCantidad.MouseEnter += new System.EventHandler(this.lblStepper_MouseEnter);
            this.lblMenosCantidad.MouseLeave += new System.EventHandler(this.lblStepper_MouseLeave);
            // 
            // txtCantidad
            // 
            this.txtCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCantidad.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtCantidad.Location = new System.Drawing.Point(30, 5);
            this.txtCantidad.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.txtCantidad.MaximumSize = new System.Drawing.Size(0, 30);
            this.txtCantidad.MaxLength = 5;
            this.txtCantidad.MinimumSize = new System.Drawing.Size(0, 30);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(80, 30);
            this.txtCantidad.TabIndex = 1;
            this.txtCantidad.Text = "1";
            this.txtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCantidad_KeyPress);
            // 
            // lblMasCantidad
            // 
            this.lblMasCantidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMasCantidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMasCantidad.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMasCantidad.Location = new System.Drawing.Point(110, 5);
            this.lblMasCantidad.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblMasCantidad.MaximumSize = new System.Drawing.Size(0, 30);
            this.lblMasCantidad.MinimumSize = new System.Drawing.Size(0, 30);
            this.lblMasCantidad.Name = "lblMasCantidad";
            this.lblMasCantidad.Size = new System.Drawing.Size(30, 30);
            this.lblMasCantidad.TabIndex = 2;
            this.lblMasCantidad.Text = "➕";
            this.lblMasCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMasCantidad.Click += new System.EventHandler(this.lblMasCantidad_Click);
            this.lblMasCantidad.MouseEnter += new System.EventHandler(this.lblStepper_MouseEnter);
            this.lblMasCantidad.MouseLeave += new System.EventHandler(this.lblStepper_MouseLeave);
            // 
            // tlpDescuento
            // 
            this.tlpDescuento.ColumnCount = 3;
            this.tlpDescuento.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpDescuento.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDescuento.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpDescuento.Controls.Add(this.lblMenosDescuento, 0, 0);
            this.tlpDescuento.Controls.Add(this.txtDescuentoProd, 1, 0);
            this.tlpDescuento.Controls.Add(this.lblMasDescuento, 2, 0);
            this.tlpDescuento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDescuento.Location = new System.Drawing.Point(155, 244);
            this.tlpDescuento.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDescuento.Name = "tlpDescuento";
            this.tlpDescuento.RowCount = 1;
            this.tlpDescuento.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDescuento.Size = new System.Drawing.Size(155, 41);
            this.tlpDescuento.TabIndex = 12;
            // 
            // lblMenosDescuento
            // 
            this.lblMenosDescuento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMenosDescuento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMenosDescuento.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMenosDescuento.Location = new System.Drawing.Point(0, 5);
            this.lblMenosDescuento.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblMenosDescuento.MaximumSize = new System.Drawing.Size(0, 30);
            this.lblMenosDescuento.MinimumSize = new System.Drawing.Size(0, 30);
            this.lblMenosDescuento.Name = "lblMenosDescuento";
            this.lblMenosDescuento.Size = new System.Drawing.Size(30, 30);
            this.lblMenosDescuento.TabIndex = 0;
            this.lblMenosDescuento.Text = "➖";
            this.lblMenosDescuento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenosDescuento.Click += new System.EventHandler(this.lblMenosDescuento_Click);
            this.lblMenosDescuento.MouseEnter += new System.EventHandler(this.lblStepper_MouseEnter);
            this.lblMenosDescuento.MouseLeave += new System.EventHandler(this.lblStepper_MouseLeave);
            // 
            // txtDescuentoProd
            // 
            this.txtDescuentoProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescuentoProd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtDescuentoProd.Location = new System.Drawing.Point(30, 5);
            this.txtDescuentoProd.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.txtDescuentoProd.MaximumSize = new System.Drawing.Size(0, 30);
            this.txtDescuentoProd.MaxLength = 3;
            this.txtDescuentoProd.MinimumSize = new System.Drawing.Size(0, 30);
            this.txtDescuentoProd.Name = "txtDescuentoProd";
            this.txtDescuentoProd.Size = new System.Drawing.Size(95, 30);
            this.txtDescuentoProd.TabIndex = 1;
            this.txtDescuentoProd.Text = "0";
            this.txtDescuentoProd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDescuentoProd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDescuentoProd_KeyPress);
            // 
            // lblMasDescuento
            // 
            this.lblMasDescuento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMasDescuento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMasDescuento.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMasDescuento.Location = new System.Drawing.Point(125, 5);
            this.lblMasDescuento.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblMasDescuento.MaximumSize = new System.Drawing.Size(0, 30);
            this.lblMasDescuento.MinimumSize = new System.Drawing.Size(0, 30);
            this.lblMasDescuento.Name = "lblMasDescuento";
            this.lblMasDescuento.Size = new System.Drawing.Size(30, 30);
            this.lblMasDescuento.TabIndex = 2;
            this.lblMasDescuento.Text = "➕";
            this.lblMasDescuento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMasDescuento.Click += new System.EventHandler(this.lblMasDescuento_Click);
            this.lblMasDescuento.MouseEnter += new System.EventHandler(this.lblStepper_MouseEnter);
            this.lblMasDescuento.MouseLeave += new System.EventHandler(this.lblStepper_MouseLeave);
            // 
            // btnAgregar
            // 
            this.tlpAgregar.SetColumnSpan(this.btnAgregar, 2);
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(0, 298);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(0);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(310, 55);
            this.btnAgregar.TabIndex = 12;
            this.btnAgregar.Tag = "Exito";
            this.btnAgregar.Text = "➕ Añadir al Carrito";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.AgregarAlCarrito_Click);
            // 
            // tlpDerecha
            // 
            this.tlpDerecha.ColumnCount = 1;
            this.tlpDerecha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDerecha.Controls.Add(this.pnlTituloCarrito, 0, 0);
            this.tlpDerecha.Controls.Add(this.pnlCarrito, 0, 1);
            this.tlpDerecha.Controls.Add(this.pnlTituloCobro, 0, 2);
            this.tlpDerecha.Controls.Add(this.pnlCobro, 0, 3);
            this.tlpDerecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDerecha.Location = new System.Drawing.Point(360, 0);
            this.tlpDerecha.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDerecha.Name = "tlpDerecha";
            this.tlpDerecha.RowCount = 4;
            this.tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tlpDerecha.Size = new System.Drawing.Size(973, 738);
            this.tlpDerecha.TabIndex = 1;
            // 
            // pnlTituloCarrito
            // 
            this.pnlTituloCarrito.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTituloCarrito.Controls.Add(this.lblTituloCarrito);
            this.pnlTituloCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTituloCarrito.Location = new System.Drawing.Point(10, 10);
            this.pnlTituloCarrito.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            this.pnlTituloCarrito.Name = "pnlTituloCarrito";
            this.pnlTituloCarrito.Size = new System.Drawing.Size(953, 51);
            this.pnlTituloCarrito.TabIndex = 0;
            this.pnlTituloCarrito.Tag = "FondoSecundario";
            // 
            // lblTituloCarrito
            // 
            this.lblTituloCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloCarrito.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloCarrito.Location = new System.Drawing.Point(0, 0);
            this.lblTituloCarrito.Margin = new System.Windows.Forms.Padding(0);
            this.lblTituloCarrito.Name = "lblTituloCarrito";
            this.lblTituloCarrito.Size = new System.Drawing.Size(951, 49);
            this.lblTituloCarrito.TabIndex = 0;
            this.lblTituloCarrito.Tag = "TituloModal";
            this.lblTituloCarrito.Text = "🛒 CARRITO DE COMPRAS";
            this.lblTituloCarrito.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCarrito
            // 
            this.pnlCarrito.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCarrito.Controls.Add(this.tlpCarrito);
            this.pnlCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCarrito.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.pnlCarrito.Location = new System.Drawing.Point(10, 71);
            this.pnlCarrito.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnlCarrito.Name = "pnlCarrito";
            this.pnlCarrito.Padding = new System.Windows.Forms.Padding(14);
            this.pnlCarrito.Size = new System.Drawing.Size(953, 436);
            this.pnlCarrito.TabIndex = 1;
            this.pnlCarrito.Tag = "FondoSecundario";
            // 
            // tlpCarrito
            // 
            this.tlpCarrito.ColumnCount = 1;
            this.tlpCarrito.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCarrito.Controls.Add(this.dgvCarrito, 0, 0);
            this.tlpCarrito.Controls.Add(this.btnEliminarLinea, 0, 1);
            this.tlpCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCarrito.Location = new System.Drawing.Point(14, 14);
            this.tlpCarrito.Name = "tlpCarrito";
            this.tlpCarrito.RowCount = 2;
            this.tlpCarrito.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCarrito.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpCarrito.Size = new System.Drawing.Size(923, 406);
            this.tlpCarrito.TabIndex = 0;
            // 
            // dgvCarrito
            // 
            this.dgvCarrito.AllowUserToAddRows = false;
            this.dgvCarrito.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarrito.ColumnHeadersHeight = 29;
            this.dgvCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCarrito.Location = new System.Drawing.Point(0, 0);
            this.dgvCarrito.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.dgvCarrito.Name = "dgvCarrito";
            this.dgvCarrito.ReadOnly = true;
            this.dgvCarrito.RowHeadersVisible = false;
            this.dgvCarrito.RowHeadersWidth = 51;
            this.dgvCarrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarrito.Size = new System.Drawing.Size(923, 348);
            this.dgvCarrito.TabIndex = 0;
            // 
            // btnEliminarLinea
            // 
            this.btnEliminarLinea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnEliminarLinea.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarLinea.FlatAppearance.BorderSize = 0;
            this.btnEliminarLinea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarLinea.ForeColor = System.Drawing.Color.White;
            this.btnEliminarLinea.Location = new System.Drawing.Point(0, 358);
            this.btnEliminarLinea.Margin = new System.Windows.Forms.Padding(0);
            this.btnEliminarLinea.Name = "btnEliminarLinea";
            this.btnEliminarLinea.Size = new System.Drawing.Size(260, 45);
            this.btnEliminarLinea.TabIndex = 1;
            this.btnEliminarLinea.Tag = "Peligro";
            this.btnEliminarLinea.Text = "🗑️ Quitar Fila Seleccionada";
            this.btnEliminarLinea.UseVisualStyleBackColor = false;
            this.btnEliminarLinea.Click += new System.EventHandler(this.EliminarFilaCarrito_Click);
            // 
            // pnlTituloCobro
            // 
            this.pnlTituloCobro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTituloCobro.Controls.Add(this.lblTituloCobro);
            this.pnlTituloCobro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTituloCobro.Location = new System.Drawing.Point(10, 517);
            this.pnlTituloCobro.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pnlTituloCobro.Name = "pnlTituloCobro";
            this.pnlTituloCobro.Size = new System.Drawing.Size(953, 51);
            this.pnlTituloCobro.TabIndex = 2;
            this.pnlTituloCobro.Tag = "FondoSecundario";
            // 
            // lblTituloCobro
            // 
            this.lblTituloCobro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloCobro.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloCobro.Location = new System.Drawing.Point(0, 0);
            this.lblTituloCobro.Margin = new System.Windows.Forms.Padding(0);
            this.lblTituloCobro.Name = "lblTituloCobro";
            this.lblTituloCobro.Size = new System.Drawing.Size(951, 49);
            this.lblTituloCobro.TabIndex = 0;
            this.lblTituloCobro.Tag = "TituloModal";
            this.lblTituloCobro.Text = "💳 FINALIZAR VENTA";
            this.lblTituloCobro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCobro
            // 
            this.pnlCobro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCobro.Controls.Add(this.tlpCobro);
            this.pnlCobro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCobro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.pnlCobro.Location = new System.Drawing.Point(10, 578);
            this.pnlCobro.Margin = new System.Windows.Forms.Padding(10, 5, 10, 10);
            this.pnlCobro.Name = "pnlCobro";
            this.pnlCobro.Padding = new System.Windows.Forms.Padding(14);
            this.pnlCobro.Size = new System.Drawing.Size(953, 150);
            this.pnlCobro.TabIndex = 3;
            this.pnlCobro.Tag = "FondoSecundario";
            // 
            // tlpCobro
            // 
            this.tlpCobro.ColumnCount = 3;
            this.tlpCobro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tlpCobro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tlpCobro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCobro.Controls.Add(this.lblMedioPago, 0, 0);
            this.tlpCobro.Controls.Add(this.lblTotalTitulo, 1, 0);
            this.tlpCobro.Controls.Add(this.cmbMedioPago, 0, 1);
            this.tlpCobro.Controls.Add(this.lblTotalMonto, 1, 1);
            this.tlpCobro.Controls.Add(this.btnCancelar, 0, 2);
            this.tlpCobro.Controls.Add(this.btnCobrar, 1, 2);
            this.tlpCobro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCobro.Location = new System.Drawing.Point(14, 14);
            this.tlpCobro.Name = "tlpCobro";
            this.tlpCobro.RowCount = 3;
            this.tlpCobro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tlpCobro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpCobro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpCobro.Size = new System.Drawing.Size(923, 120);
            this.tlpCobro.TabIndex = 0;
            // 
            // lblMedioPago
            // 
            this.lblMedioPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMedioPago.AutoSize = true;
            this.lblMedioPago.Location = new System.Drawing.Point(0, 2);
            this.lblMedioPago.Margin = new System.Windows.Forms.Padding(0);
            this.lblMedioPago.Name = "lblMedioPago";
            this.lblMedioPago.Size = new System.Drawing.Size(165, 23);
            this.lblMedioPago.TabIndex = 0;
            this.lblMedioPago.Text = "💵 Medio de Pago:";
            // 
            // lblTotalTitulo
            // 
            this.lblTotalTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalTitulo.AutoSize = true;
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitulo.Location = new System.Drawing.Point(260, 0);
            this.lblTotalTitulo.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.Size = new System.Drawing.Size(203, 25);
            this.lblTotalTitulo.TabIndex = 2;
            this.lblTotalTitulo.Text = "💰 TOTAL A PAGAR:";
            // 
            // cmbMedioPago
            // 
            this.cmbMedioPago.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMedioPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedioPago.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbMedioPago.Items.AddRange(new object[] {
            "💵 Efectivo",
            "📲 Transferencia",
            "💳 Tarjeta"});
            this.cmbMedioPago.Location = new System.Drawing.Point(0, 25);
            this.cmbMedioPago.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.cmbMedioPago.Name = "cmbMedioPago";
            this.cmbMedioPago.Size = new System.Drawing.Size(245, 33);
            this.cmbMedioPago.TabIndex = 1;
            // 
            // lblTotalMonto
            // 
            this.lblTotalMonto.AutoSize = true;
            this.lblTotalMonto.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalMonto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblTotalMonto.Location = new System.Drawing.Point(260, 25);
            this.lblTotalMonto.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalMonto.Name = "lblTotalMonto";
            this.lblTotalMonto.Size = new System.Drawing.Size(126, 45);
            this.lblTotalMonto.TabIndex = 3;
            this.lblTotalMonto.Text = "💵 $ 0";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(0, 70);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(245, 50);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Tag = "Secundario";
            this.btnCancelar.Text = "❌ Limpiar Carrito";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnCobrar
            // 
            this.btnCobrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCobrar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCobrar.FlatAppearance.BorderSize = 0;
            this.btnCobrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCobrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCobrar.ForeColor = System.Drawing.Color.White;
            this.btnCobrar.Location = new System.Drawing.Point(260, 70);
            this.btnCobrar.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(245, 50);
            this.btnCobrar.TabIndex = 4;
            this.btnCobrar.Tag = "Primario";
            this.btnCobrar.Text = "✅ COBRAR";
            this.btnCobrar.UseVisualStyleBackColor = false;
            this.btnCobrar.Click += new System.EventHandler(this.Cobrar_Click);
            // 
            // FrmVentas
            // 
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Controls.Add(this.pnlFondo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmVentas";
            this.Text = "🏪 Punto de Venta";
            this.Load += new System.EventHandler(this.FrmVentas_Load);
            this.pnlFondo.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.tlpIzquierda.ResumeLayout(false);
            this.pnlTituloAgregar.ResumeLayout(false);
            this.pnlAgregar.ResumeLayout(false);
            this.tlpAgregar.ResumeLayout(false);
            this.tlpAgregar.PerformLayout();
            this.tlpDniCliente.ResumeLayout(false);
            this.tlpDniCliente.PerformLayout();
            this.tlpCantidad.ResumeLayout(false);
            this.tlpCantidad.PerformLayout();
            this.tlpDescuento.ResumeLayout(false);
            this.tlpDescuento.PerformLayout();
            this.tlpDerecha.ResumeLayout(false);
            this.pnlTituloCarrito.ResumeLayout(false);
            this.pnlCarrito.ResumeLayout(false);
            this.tlpCarrito.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).EndInit();
            this.pnlTituloCobro.ResumeLayout(false);
            this.pnlCobro.ResumeLayout(false);
            this.tlpCobro.ResumeLayout(false);
            this.tlpCobro.PerformLayout();
            this.ResumeLayout(false);

        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            dtCarrito = new System.Data.DataTable();
            dtCarrito.Columns.Add("cod_producto", typeof(long));
            dtCarrito.Columns.Add("Producto", typeof(string));
            dtCarrito.Columns.Add("Precio Unitario", typeof(long));
            dtCarrito.Columns.Add("Cantidad", typeof(int));
            dtCarrito.Columns.Add("Descuento %", typeof(int));
            dtCarrito.Columns.Add("Subtotal", typeof(long));

            dtCarrito.RowChanged += new System.Data.DataRowChangeEventHandler(this.dtCarrito_RowChanged_1);
            dtCarrito.RowDeleted += new System.Data.DataRowChangeEventHandler(this.dtCarrito_RowDeleted_1);

            dgvCarrito.DataSource = dtCarrito;
        }

        private System.Windows.Forms.Panel pnlFondo;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpIzquierda;

        private System.Windows.Forms.Panel pnlTituloAgregar;
        private System.Windows.Forms.Label lblTituloAgregar;
        private System.Windows.Forms.Panel pnlAgregar;
        private System.Windows.Forms.TableLayoutPanel tlpAgregar;
        private System.Windows.Forms.Label lblDniCliente;
        private System.Windows.Forms.TableLayoutPanel tlpDniCliente;
        private System.Windows.Forms.MaskedTextBox mtxtDniCliente;
        private System.Windows.Forms.Button btnVerificarCliente;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TableLayoutPanel tlpCantidad;
        private System.Windows.Forms.Label lblMenosCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblMasCantidad;
        private System.Windows.Forms.Label lblDescuentoProd;
        private System.Windows.Forms.TableLayoutPanel tlpDescuento;
        private System.Windows.Forms.Label lblMenosDescuento;
        private System.Windows.Forms.TextBox txtDescuentoProd;
        private System.Windows.Forms.Label lblMasDescuento;
        private System.Windows.Forms.Button btnAgregar;

        private System.Windows.Forms.TableLayoutPanel tlpDerecha;

        private System.Windows.Forms.Panel pnlTituloCarrito;
        private System.Windows.Forms.Label lblTituloCarrito;
        private System.Windows.Forms.Panel pnlCarrito;
        private System.Windows.Forms.TableLayoutPanel tlpCarrito;
        private System.Windows.Forms.DataGridView dgvCarrito;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescuento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Button btnEliminarLinea;

        private System.Windows.Forms.Panel pnlTituloCobro;
        private System.Windows.Forms.Label lblTituloCobro;
        private System.Windows.Forms.Panel pnlCobro;
        private System.Windows.Forms.TableLayoutPanel tlpCobro;
        private System.Windows.Forms.Label lblMedioPago;
        private System.Windows.Forms.ComboBox cmbMedioPago;
        private System.Windows.Forms.Label lblTotalTitulo;
        private System.Windows.Forms.Label lblTotalMonto;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnCancelar;
    }
}