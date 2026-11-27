namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmTurnoActual
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelBanner = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblApertura = new System.Windows.Forms.Label();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.tlpTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.gbIngresoCuotas = new System.Windows.Forms.GroupBox();
            this.lblIngresoCuotasValor = new System.Windows.Forms.Label();
            this.gbIngresoVentas = new System.Windows.Forms.GroupBox();
            this.lblIngresoVentasValor = new System.Windows.Forms.Label();
            this.gbMontoInicial = new System.Windows.Forms.GroupBox();
            this.lblMontoInicialValor = new System.Windows.Forms.Label();
            this.gbEfectivoEsperado = new System.Windows.Forms.GroupBox();
            this.lblEfectivoEsperadoValor = new System.Windows.Forms.Label();
            this.gbEgresos = new System.Windows.Forms.GroupBox();
            this.lblEgresosValor = new System.Windows.Forms.Label();
            this.gbIngresoExtras = new System.Windows.Forms.GroupBox();
            this.lblIngresoExtras = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnRegistrarIngreso = new System.Windows.Forms.Button();
            this.btnRegistrarEgreso = new System.Windows.Forms.Button();
            this.btnCierreCaja = new System.Windows.Forms.Button();
            this.gbMovimientos = new System.Windows.Forms.GroupBox();
            this.dgvMovimientosTurno = new System.Windows.Forms.DataGridView();
            this.colHora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedioPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMovimiento = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCancelarMovimiento = new System.Windows.Forms.Button();
            this.lblTituloMovimiento = new System.Windows.Forms.Label();
            this.btnGuardarMovimiento = new System.Windows.Forms.Button();
            this.txtMontoMovimiento = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboMedioPago = new System.Windows.Forms.ComboBox();
            this.txtConceptoMovimiento = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panelBanner.SuspendLayout();
            this.tlpTarjetas.SuspendLayout();
            this.gbIngresoCuotas.SuspendLayout();
            this.gbIngresoVentas.SuspendLayout();
            this.gbMontoInicial.SuspendLayout();
            this.gbEfectivoEsperado.SuspendLayout();
            this.gbEgresos.SuspendLayout();
            this.gbIngresoExtras.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.gbMovimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientosTurno)).BeginInit();
            this.pnlMovimiento.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBanner
            // 
            this.panelBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.panelBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBanner.Controls.Add(this.lblEstado);
            this.panelBanner.Controls.Add(this.lblApertura);
            this.panelBanner.Controls.Add(this.lblEmpleado);
            this.panelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBanner.Location = new System.Drawing.Point(10, 10);
            this.panelBanner.Margin = new System.Windows.Forms.Padding(4);
            this.panelBanner.Name = "panelBanner";
            this.panelBanner.Size = new System.Drawing.Size(1098, 55);
            this.panelBanner.TabIndex = 0;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblEstado.Location = new System.Drawing.Point(752, 15);
            this.lblEstado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(304, 23);
            this.lblEstado.TabIndex = 2;
            this.lblEstado.Text = "🟢 Estado: CAJA ABIERTA (ID: #104)";
            // 
            // lblApertura
            // 
            this.lblApertura.AutoSize = true;
            this.lblApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblApertura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblApertura.Location = new System.Drawing.Point(427, 15);
            this.lblApertura.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblApertura.Name = "lblApertura";
            this.lblApertura.Size = new System.Drawing.Size(276, 23);
            this.lblApertura.TabIndex = 1;
            this.lblApertura.Text = "📅 Apertura: 24/09/2026 08:30 AM";
            // 
            // lblEmpleado
            // 
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblEmpleado.Location = new System.Drawing.Point(20, 15);
            this.lblEmpleado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(213, 23);
            this.lblEmpleado.TabIndex = 0;
            this.lblEmpleado.Text = "👤 Empleado: Juan Pérez";
            // 
            // tlpTarjetas
            // 
            this.tlpTarjetas.ColumnCount = 6;
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpTarjetas.Controls.Add(this.gbIngresoCuotas, 1, 0);
            this.tlpTarjetas.Controls.Add(this.gbIngresoVentas, 2, 0);
            this.tlpTarjetas.Controls.Add(this.gbMontoInicial, 0, 0);
            this.tlpTarjetas.Controls.Add(this.gbEfectivoEsperado, 5, 0);
            this.tlpTarjetas.Controls.Add(this.gbEgresos, 4, 0);
            this.tlpTarjetas.Controls.Add(this.gbIngresoExtras, 3, 0);
            this.tlpTarjetas.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTarjetas.Location = new System.Drawing.Point(10, 65);
            this.tlpTarjetas.Margin = new System.Windows.Forms.Padding(4);
            this.tlpTarjetas.Name = "tlpTarjetas";
            this.tlpTarjetas.RowCount = 1;
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTarjetas.Size = new System.Drawing.Size(1098, 117);
            this.tlpTarjetas.TabIndex = 1;
            // 
            // gbIngresoCuotas
            // 
            this.gbIngresoCuotas.Controls.Add(this.lblIngresoCuotasValor);
            this.gbIngresoCuotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbIngresoCuotas.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIngresoCuotas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbIngresoCuotas.Location = new System.Drawing.Point(187, 4);
            this.gbIngresoCuotas.Margin = new System.Windows.Forms.Padding(4);
            this.gbIngresoCuotas.Name = "gbIngresoCuotas";
            this.gbIngresoCuotas.Padding = new System.Windows.Forms.Padding(4);
            this.gbIngresoCuotas.Size = new System.Drawing.Size(175, 109);
            this.gbIngresoCuotas.TabIndex = 1;
            this.gbIngresoCuotas.TabStop = false;
            this.gbIngresoCuotas.Text = "📈 INGRESO MEMBRESIAS";
            // 
            // lblIngresoCuotasValor
            // 
            this.lblIngresoCuotasValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIngresoCuotasValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblIngresoCuotasValor.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblIngresoCuotasValor.Location = new System.Drawing.Point(4, 22);
            this.lblIngresoCuotasValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIngresoCuotasValor.Name = "lblIngresoCuotasValor";
            this.lblIngresoCuotasValor.Size = new System.Drawing.Size(167, 83);
            this.lblIngresoCuotasValor.TabIndex = 0;
            this.lblIngresoCuotasValor.Text = "+ $ 45.000,00";
            this.lblIngresoCuotasValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbIngresoVentas
            // 
            this.gbIngresoVentas.Controls.Add(this.lblIngresoVentasValor);
            this.gbIngresoVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbIngresoVentas.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIngresoVentas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbIngresoVentas.Location = new System.Drawing.Point(370, 4);
            this.gbIngresoVentas.Margin = new System.Windows.Forms.Padding(4);
            this.gbIngresoVentas.Name = "gbIngresoVentas";
            this.gbIngresoVentas.Padding = new System.Windows.Forms.Padding(4);
            this.gbIngresoVentas.Size = new System.Drawing.Size(175, 109);
            this.gbIngresoVentas.TabIndex = 2;
            this.gbIngresoVentas.TabStop = false;
            this.gbIngresoVentas.Text = "🛍️ INGRESO VENTAS";
            // 
            // lblIngresoVentasValor
            // 
            this.lblIngresoVentasValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIngresoVentasValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblIngresoVentasValor.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblIngresoVentasValor.Location = new System.Drawing.Point(4, 22);
            this.lblIngresoVentasValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIngresoVentasValor.Name = "lblIngresoVentasValor";
            this.lblIngresoVentasValor.Size = new System.Drawing.Size(167, 83);
            this.lblIngresoVentasValor.TabIndex = 0;
            this.lblIngresoVentasValor.Text = "+ $ 12.500,00";
            this.lblIngresoVentasValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbMontoInicial
            // 
            this.gbMontoInicial.Controls.Add(this.lblMontoInicialValor);
            this.gbMontoInicial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbMontoInicial.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbMontoInicial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbMontoInicial.Location = new System.Drawing.Point(4, 4);
            this.gbMontoInicial.Margin = new System.Windows.Forms.Padding(4);
            this.gbMontoInicial.Name = "gbMontoInicial";
            this.gbMontoInicial.Padding = new System.Windows.Forms.Padding(4);
            this.gbMontoInicial.Size = new System.Drawing.Size(175, 109);
            this.gbMontoInicial.TabIndex = 0;
            this.gbMontoInicial.TabStop = false;
            this.gbMontoInicial.Text = "💵 MONTO INICIAL";
            // 
            // lblMontoInicialValor
            // 
            this.lblMontoInicialValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMontoInicialValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMontoInicialValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMontoInicialValor.Location = new System.Drawing.Point(4, 22);
            this.lblMontoInicialValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMontoInicialValor.Name = "lblMontoInicialValor";
            this.lblMontoInicialValor.Size = new System.Drawing.Size(167, 83);
            this.lblMontoInicialValor.TabIndex = 0;
            this.lblMontoInicialValor.Text = "$ 15.000,00";
            this.lblMontoInicialValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbEfectivoEsperado
            // 
            this.gbEfectivoEsperado.Controls.Add(this.lblEfectivoEsperadoValor);
            this.gbEfectivoEsperado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbEfectivoEsperado.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbEfectivoEsperado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbEfectivoEsperado.Location = new System.Drawing.Point(919, 4);
            this.gbEfectivoEsperado.Margin = new System.Windows.Forms.Padding(4);
            this.gbEfectivoEsperado.Name = "gbEfectivoEsperado";
            this.gbEfectivoEsperado.Padding = new System.Windows.Forms.Padding(4);
            this.gbEfectivoEsperado.Size = new System.Drawing.Size(175, 109);
            this.gbEfectivoEsperado.TabIndex = 4;
            this.gbEfectivoEsperado.TabStop = false;
            this.gbEfectivoEsperado.Text = "💰 MONTO ESPERADO";
            // 
            // lblEfectivoEsperadoValor
            // 
            this.lblEfectivoEsperadoValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEfectivoEsperadoValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEfectivoEsperadoValor.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblEfectivoEsperadoValor.Location = new System.Drawing.Point(4, 22);
            this.lblEfectivoEsperadoValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEfectivoEsperadoValor.Name = "lblEfectivoEsperadoValor";
            this.lblEfectivoEsperadoValor.Size = new System.Drawing.Size(167, 83);
            this.lblEfectivoEsperadoValor.TabIndex = 1;
            this.lblEfectivoEsperadoValor.Text = "$ 70.500,00";
            this.lblEfectivoEsperadoValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbEgresos
            // 
            this.gbEgresos.Controls.Add(this.lblEgresosValor);
            this.gbEgresos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbEgresos.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbEgresos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbEgresos.Location = new System.Drawing.Point(736, 4);
            this.gbEgresos.Margin = new System.Windows.Forms.Padding(4);
            this.gbEgresos.Name = "gbEgresos";
            this.gbEgresos.Padding = new System.Windows.Forms.Padding(4);
            this.gbEgresos.Size = new System.Drawing.Size(175, 109);
            this.gbEgresos.TabIndex = 3;
            this.gbEgresos.TabStop = false;
            this.gbEgresos.Text = "GASTOS";
            // 
            // lblEgresosValor
            // 
            this.lblEgresosValor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEgresosValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEgresosValor.ForeColor = System.Drawing.Color.DarkRed;
            this.lblEgresosValor.Location = new System.Drawing.Point(4, 22);
            this.lblEgresosValor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEgresosValor.Name = "lblEgresosValor";
            this.lblEgresosValor.Size = new System.Drawing.Size(167, 83);
            this.lblEgresosValor.TabIndex = 0;
            this.lblEgresosValor.Text = "- $ 2.000,00";
            this.lblEgresosValor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbIngresoExtras
            // 
            this.gbIngresoExtras.Controls.Add(this.lblIngresoExtras);
            this.gbIngresoExtras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbIngresoExtras.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIngresoExtras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbIngresoExtras.Location = new System.Drawing.Point(553, 4);
            this.gbIngresoExtras.Margin = new System.Windows.Forms.Padding(4);
            this.gbIngresoExtras.Name = "gbIngresoExtras";
            this.gbIngresoExtras.Padding = new System.Windows.Forms.Padding(4);
            this.gbIngresoExtras.Size = new System.Drawing.Size(175, 109);
            this.gbIngresoExtras.TabIndex = 5;
            this.gbIngresoExtras.TabStop = false;
            this.gbIngresoExtras.Text = "📈 INGRESO EXTRAS";
            // 
            // lblIngresoExtras
            // 
            this.lblIngresoExtras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIngresoExtras.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblIngresoExtras.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblIngresoExtras.Location = new System.Drawing.Point(4, 22);
            this.lblIngresoExtras.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIngresoExtras.Name = "lblIngresoExtras";
            this.lblIngresoExtras.Size = new System.Drawing.Size(167, 83);
            this.lblIngresoExtras.TabIndex = 0;
            this.lblIngresoExtras.Text = "+ $ 45.000,00";
            this.lblIngresoExtras.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelAcciones
            // 
            this.panelAcciones.Controls.Add(this.btnRegistrarIngreso);
            this.panelAcciones.Controls.Add(this.btnRegistrarEgreso);
            this.panelAcciones.Controls.Add(this.btnCierreCaja);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(10, 182);
            this.panelAcciones.Margin = new System.Windows.Forms.Padding(4);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Size = new System.Drawing.Size(1098, 68);
            this.panelAcciones.TabIndex = 2;
            // 
            // btnRegistrarIngreso
            // 
            this.btnRegistrarIngreso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnRegistrarIngreso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarIngreso.FlatAppearance.BorderSize = 0;
            this.btnRegistrarIngreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarIngreso.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarIngreso.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarIngreso.Location = new System.Drawing.Point(4, 10);
            this.btnRegistrarIngreso.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegistrarIngreso.Name = "btnRegistrarIngreso";
            this.btnRegistrarIngreso.Size = new System.Drawing.Size(293, 47);
            this.btnRegistrarIngreso.TabIndex = 0;
            this.btnRegistrarIngreso.Text = "🟢 + Registrar Ingreso Extra";
            this.btnRegistrarIngreso.UseVisualStyleBackColor = false;
            this.btnRegistrarIngreso.Click += new System.EventHandler(this.BtnRegistrarIngreso_Click);
            // 
            // btnRegistrarEgreso
            // 
            this.btnRegistrarEgreso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnRegistrarEgreso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrarEgreso.FlatAppearance.BorderSize = 0;
            this.btnRegistrarEgreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarEgreso.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarEgreso.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarEgreso.Location = new System.Drawing.Point(313, 10);
            this.btnRegistrarEgreso.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegistrarEgreso.Name = "btnRegistrarEgreso";
            this.btnRegistrarEgreso.Size = new System.Drawing.Size(293, 47);
            this.btnRegistrarEgreso.TabIndex = 1;
            this.btnRegistrarEgreso.Text = "🟠 - Registrar Gasto";
            this.btnRegistrarEgreso.UseVisualStyleBackColor = false;
            this.btnRegistrarEgreso.Click += new System.EventHandler(this.BtnRegistrarEgreso_Click);
            // 
            // btnCierreCaja
            // 
            this.btnCierreCaja.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCierreCaja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCierreCaja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCierreCaja.FlatAppearance.BorderSize = 0;
            this.btnCierreCaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCierreCaja.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCierreCaja.ForeColor = System.Drawing.Color.White;
            this.btnCierreCaja.Location = new System.Drawing.Point(768, 10);
            this.btnCierreCaja.Margin = new System.Windows.Forms.Padding(4);
            this.btnCierreCaja.Name = "btnCierreCaja";
            this.btnCierreCaja.Size = new System.Drawing.Size(327, 47);
            this.btnCierreCaja.TabIndex = 2;
            this.btnCierreCaja.Text = "🔴 🔒 REALIZAR CIERRE DE CAJA";
            this.btnCierreCaja.UseVisualStyleBackColor = false;
            this.btnCierreCaja.Click += new System.EventHandler(this.BtnCierreCaja_Click);
            // 
            // gbMovimientos
            // 
            this.gbMovimientos.Controls.Add(this.dgvMovimientosTurno);
            this.gbMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbMovimientos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbMovimientos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbMovimientos.Location = new System.Drawing.Point(10, 250);
            this.gbMovimientos.Margin = new System.Windows.Forms.Padding(4);
            this.gbMovimientos.Name = "gbMovimientos";
            this.gbMovimientos.Padding = new System.Windows.Forms.Padding(4);
            this.gbMovimientos.Size = new System.Drawing.Size(1098, 430);
            this.gbMovimientos.TabIndex = 3;
            this.gbMovimientos.TabStop = false;
            this.gbMovimientos.Text = "MOVIMIENTOS EN VIVO DEL TURNO ACTUAL";
            // 
            // dgvMovimientosTurno
            // 
            this.dgvMovimientosTurno.AllowUserToAddRows = false;
            this.dgvMovimientosTurno.AllowUserToDeleteRows = false;
            this.dgvMovimientosTurno.AllowUserToResizeRows = false;
            this.dgvMovimientosTurno.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientosTurno.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovimientosTurno.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.dgvMovimientosTurno.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMovimientosTurno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimientosTurno.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHora,
            this.colTipo,
            this.colConcepto,
            this.colMedioPago,
            this.colMonto,
            this.colUsuario});
            this.dgvMovimientosTurno.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMovimientosTurno.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMovimientosTurno.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovimientosTurno.EnableHeadersVisualStyles = false;
            this.dgvMovimientosTurno.Location = new System.Drawing.Point(4, 24);
            this.dgvMovimientosTurno.Margin = new System.Windows.Forms.Padding(4);
            this.dgvMovimientosTurno.MultiSelect = false;
            this.dgvMovimientosTurno.Name = "dgvMovimientosTurno";
            this.dgvMovimientosTurno.ReadOnly = true;
            this.dgvMovimientosTurno.RowHeadersVisible = false;
            this.dgvMovimientosTurno.RowHeadersWidth = 51;
            this.dgvMovimientosTurno.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientosTurno.Size = new System.Drawing.Size(1090, 402);
            this.dgvMovimientosTurno.TabIndex = 0;
            this.dgvMovimientosTurno.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvMovimientosTurno_CellFormatting);
            // 
            // colHora
            // 
            this.colHora.FillWeight = 12F;
            this.colHora.HeaderText = "Hora";
            this.colHora.MinimumWidth = 6;
            this.colHora.Name = "colHora";
            this.colHora.ReadOnly = true;
            // 
            // colTipo
            // 
            this.colTipo.FillWeight = 15F;
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.MinimumWidth = 6;
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            // 
            // colConcepto
            // 
            this.colConcepto.FillWeight = 40F;
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.MinimumWidth = 6;
            this.colConcepto.Name = "colConcepto";
            this.colConcepto.ReadOnly = true;
            // 
            // colMedioPago
            // 
            this.colMedioPago.FillWeight = 18F;
            this.colMedioPago.HeaderText = "Medio Pago";
            this.colMedioPago.MinimumWidth = 6;
            this.colMedioPago.Name = "colMedioPago";
            this.colMedioPago.ReadOnly = true;
            // 
            // colMonto
            // 
            this.colMonto.FillWeight = 18F;
            this.colMonto.HeaderText = "Monto";
            this.colMonto.MinimumWidth = 6;
            this.colMonto.Name = "colMonto";
            this.colMonto.ReadOnly = true;
            // 
            // colUsuario
            // 
            this.colUsuario.FillWeight = 20F;
            this.colUsuario.HeaderText = "Usuario";
            this.colUsuario.MinimumWidth = 6;
            this.colUsuario.Name = "colUsuario";
            this.colUsuario.ReadOnly = true;
            // 
            // pnlMovimiento (Modal flotante independiente en el centro del Form)
            // 
            this.pnlMovimiento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMovimiento.Controls.Add(this.label1);
            this.pnlMovimiento.Controls.Add(this.btnCancelarMovimiento);
            this.pnlMovimiento.Controls.Add(this.lblTituloMovimiento);
            this.pnlMovimiento.Controls.Add(this.btnGuardarMovimiento);
            this.pnlMovimiento.Controls.Add(this.txtMontoMovimiento);
            this.pnlMovimiento.Controls.Add(this.label4);
            this.pnlMovimiento.Controls.Add(this.label2);
            this.pnlMovimiento.Controls.Add(this.cboMedioPago);
            this.pnlMovimiento.Controls.Add(this.txtConceptoMovimiento);
            this.pnlMovimiento.Controls.Add(this.label3);
            this.pnlMovimiento.Location = new System.Drawing.Point(295, 173);
            this.pnlMovimiento.Name = "pnlMovimiento";
            this.pnlMovimiento.Size = new System.Drawing.Size(528, 343);
            this.pnlMovimiento.TabIndex = 4;
            this.pnlMovimiento.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 47);
            this.label1.TabIndex = 9;
            this.label1.Text = "📋 MOVIMIENTOS";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancelarMovimiento
            // 
            this.btnCancelarMovimiento.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCancelarMovimiento.BackColor = System.Drawing.Color.Gray;
            this.btnCancelarMovimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarMovimiento.FlatAppearance.BorderSize = 0;
            this.btnCancelarMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarMovimiento.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelarMovimiento.ForeColor = System.Drawing.Color.White;
            this.btnCancelarMovimiento.Location = new System.Drawing.Point(266, 249);
            this.btnCancelarMovimiento.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelarMovimiento.Name = "btnCancelarMovimiento";
            this.btnCancelarMovimiento.Size = new System.Drawing.Size(223, 55);
            this.btnCancelarMovimiento.TabIndex = 8;
            this.btnCancelarMovimiento.Text = "❌ CERRAR";
            this.btnCancelarMovimiento.UseVisualStyleBackColor = false;
            this.btnCancelarMovimiento.Click += new System.EventHandler(this.BtnCancelarMovimiento_Click);
            // 
            // lblTituloMovimiento
            // 
            this.lblTituloMovimiento.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTituloMovimiento.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloMovimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTituloMovimiento.Location = new System.Drawing.Point(116, 62);
            this.lblTituloMovimiento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloMovimiento.Name = "lblTituloMovimiento";
            this.lblTituloMovimiento.Size = new System.Drawing.Size(319, 36);
            this.lblTituloMovimiento.TabIndex = 1;
            this.lblTituloMovimiento.Text = "➕ Registrar Ingreso Extra";
            this.lblTituloMovimiento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGuardarMovimiento
            // 
            this.btnGuardarMovimiento.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGuardarMovimiento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnGuardarMovimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarMovimiento.FlatAppearance.BorderSize = 0;
            this.btnGuardarMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarMovimiento.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarMovimiento.ForeColor = System.Drawing.Color.White;
            this.btnGuardarMovimiento.Location = new System.Drawing.Point(35, 249);
            this.btnGuardarMovimiento.Margin = new System.Windows.Forms.Padding(4);
            this.btnGuardarMovimiento.Name = "btnGuardarMovimiento";
            this.btnGuardarMovimiento.Size = new System.Drawing.Size(223, 55);
            this.btnGuardarMovimiento.TabIndex = 3;
            this.btnGuardarMovimiento.Text = "📥 REGISTRAR INGRESO";
            this.btnGuardarMovimiento.UseVisualStyleBackColor = false;
            this.btnGuardarMovimiento.Click += new System.EventHandler(this.BtnGuardarMovimiento_Click);
            // 
            // txtMontoMovimiento
            // 
            this.txtMontoMovimiento.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMontoMovimiento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMontoMovimiento.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMontoMovimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMontoMovimiento.Location = new System.Drawing.Point(265, 120);
            this.txtMontoMovimiento.Name = "txtMontoMovimiento";
            this.txtMontoMovimiento.Size = new System.Drawing.Size(183, 30);
            this.txtMontoMovimiento.TabIndex = 2;
            this.txtMontoMovimiento.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtMontoMovimiento_KeyPress);
            this.txtMontoMovimiento.TextChanged += new System.EventHandler(this.TxtMontoMovimiento_TextChanged);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label4.Location = new System.Drawing.Point(82, 186);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "💳 Medio de Pago :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label2.Location = new System.Drawing.Point(157, 120);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 26);
            this.label2.TabIndex = 3;
            this.label2.Text = "💲Monto :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboMedioPago
            // 
            this.cboMedioPago.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cboMedioPago.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboMedioPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedioPago.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMedioPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cboMedioPago.FormattingEnabled = true;
            this.cboMedioPago.Location = new System.Drawing.Point(265, 186);
            this.cboMedioPago.Name = "cboMedioPago";
            this.cboMedioPago.Size = new System.Drawing.Size(183, 31);
            this.cboMedioPago.TabIndex = 6;
            // 
            // txtConceptoMovimiento
            // 
            this.txtConceptoMovimiento.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtConceptoMovimiento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConceptoMovimiento.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConceptoMovimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtConceptoMovimiento.Location = new System.Drawing.Point(265, 153);
            this.txtConceptoMovimiento.Name = "txtConceptoMovimiento";
            this.txtConceptoMovimiento.Size = new System.Drawing.Size(183, 30);
            this.txtConceptoMovimiento.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.label3.Location = new System.Drawing.Point(127, 153);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 26);
            this.label3.TabIndex = 5;
            this.label3.Text = "📝 Concepto :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmTurnoActual
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1118, 690);
            this.Controls.Add(this.pnlMovimiento);
            this.Controls.Add(this.gbMovimientos);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.tlpTarjetas);
            this.Controls.Add(this.panelBanner);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmTurnoActual";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Turno Actual";
            this.panelBanner.ResumeLayout(false);
            this.panelBanner.PerformLayout();
            this.tlpTarjetas.ResumeLayout(false);
            this.gbIngresoCuotas.ResumeLayout(false);
            this.gbIngresoVentas.ResumeLayout(false);
            this.gbMontoInicial.ResumeLayout(false);
            this.gbEfectivoEsperado.ResumeLayout(false);
            this.gbEgresos.ResumeLayout(false);
            this.gbIngresoExtras.ResumeLayout(false);
            this.panelAcciones.ResumeLayout(false);
            this.gbMovimientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientosTurno)).EndInit();
            this.pnlMovimiento.ResumeLayout(false);
            this.pnlMovimiento.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.Label lblApertura;
        private System.Windows.Forms.Label lblEstado;

        private System.Windows.Forms.TableLayoutPanel tlpTarjetas;
        private System.Windows.Forms.GroupBox gbMontoInicial;
        private System.Windows.Forms.Label lblMontoInicialValor;
        private System.Windows.Forms.GroupBox gbIngresoCuotas;
        private System.Windows.Forms.Label lblIngresoCuotasValor;
        private System.Windows.Forms.GroupBox gbIngresoVentas;
        private System.Windows.Forms.Label lblIngresoVentasValor;
        private System.Windows.Forms.GroupBox gbEgresos;
        private System.Windows.Forms.Label lblEgresosValor;
        private System.Windows.Forms.GroupBox gbEfectivoEsperado;
        private System.Windows.Forms.Label lblEfectivoEsperadoValor;

        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnRegistrarIngreso;
        private System.Windows.Forms.Button btnRegistrarEgreso;
        private System.Windows.Forms.Button btnCierreCaja;

        private System.Windows.Forms.GroupBox gbMovimientos;
        private System.Windows.Forms.DataGridView dgvMovimientosTurno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedioPago;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.Label lblTituloMovimiento;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMontoMovimiento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtConceptoMovimiento;
        private System.Windows.Forms.ComboBox cboMedioPago;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCancelarMovimiento;
        private System.Windows.Forms.Button btnGuardarMovimiento;
        private System.Windows.Forms.GroupBox gbIngresoExtras;
        private System.Windows.Forms.Label lblIngresoExtras;
        private System.Windows.Forms.Panel pnlMovimiento;
        private System.Windows.Forms.Label label1;
    }
}