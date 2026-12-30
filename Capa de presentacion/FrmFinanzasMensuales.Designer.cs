namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmFinanzasMensuales
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle montoStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBarraSuperior = new System.Windows.Forms.Panel();
            this.tlpBarraSuperior = new System.Windows.Forms.TableLayoutPanel();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.nudAnio = new System.Windows.Forms.NumericUpDown();
            this.btnMesActual = new System.Windows.Forms.Button();
            this.btnCopiarAnterior = new System.Windows.Forms.Button();
            this.btnNuevoIngresoExt = new System.Windows.Forms.Button();
            this.btnNuevoGastoExt = new System.Windows.Forms.Button();

            this.tlpTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSistema = new System.Windows.Forms.Panel();
            this.lblTituloSistema = new System.Windows.Forms.Label();
            this.lblDetalleSistema = new System.Windows.Forms.Label();
            this.lblNetoSistema = new System.Windows.Forms.Label();

            this.pnlExterno = new System.Windows.Forms.Panel();
            this.lblTituloExterno = new System.Windows.Forms.Label();
            this.lblDetalleExterno = new System.Windows.Forms.Label();
            this.lblNetoExterno = new System.Windows.Forms.Label();

            this.pnlGlobal = new System.Windows.Forms.Panel();
            this.lblTituloGlobal = new System.Windows.Forms.Label();
            this.lblDetalleGlobal = new System.Windows.Forms.Label();
            this.lblNetoGlobal = new System.Windows.Forms.Label();

            this.pnlGrillaContenedor = new System.Windows.Forms.Panel();
            this.tlpCabeceraGrilla = new System.Windows.Forms.TableLayoutPanel();
            this.lblTituloGrilla = new System.Windows.Forms.Label();
            this.btnEditarMovimiento = new System.Windows.Forms.Button();
            this.btnEliminarMovimiento = new System.Windows.Forms.Button();
            this.dgvMovimientosExternos = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModal = new System.Windows.Forms.Panel();
            this.lblTituloModal = new System.Windows.Forms.Label();
            this.lblCategoriaModal = new System.Windows.Forms.Label();
            this.cmbCategoriaModal = new System.Windows.Forms.ComboBox();
            this.lblConceptoModal = new System.Windows.Forms.Label();
            this.txtConceptoModal = new System.Windows.Forms.TextBox();
            this.lblMontoModal = new System.Windows.Forms.Label();
            this.txtMontoModal = new System.Windows.Forms.TextBox();
            this.lblPeriodoModal = new System.Windows.Forms.Label();
            this.cmbMesModal = new System.Windows.Forms.ComboBox();
            this.nudAnioModal = new System.Windows.Forms.NumericUpDown();
            this.btnGuardarModal = new System.Windows.Forms.Button();
            this.btnCancelarModal = new System.Windows.Forms.Button();

            this.btnEditarMovimiento.Visible = false;
            this.btnEliminarMovimiento.Visible = false;

            this.tlpPrincipal.SuspendLayout();
            this.pnlBarraSuperior.SuspendLayout();
            this.tlpBarraSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnio)).BeginInit();
            this.tlpTarjetas.SuspendLayout();
            this.pnlSistema.SuspendLayout();
            this.pnlExterno.SuspendLayout();
            this.pnlGlobal.SuspendLayout();
            this.pnlGrillaContenedor.SuspendLayout();
            this.tlpCabeceraGrilla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientosExternos)).BeginInit();
            this.pnlModal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnioModal)).BeginInit();
            this.SuspendLayout();

            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlBarraSuperior, 0, 0);
            this.tlpPrincipal.Controls.Add(this.tlpTarjetas, 0, 1);
            this.tlpPrincipal.Controls.Add(this.pnlGrillaContenedor, 0, 2);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(14);
            this.tlpPrincipal.RowCount = 3;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1280, 700);
            this.tlpPrincipal.TabIndex = 0;

            // 
            // pnlBarraSuperior
            // 
            this.pnlBarraSuperior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBarraSuperior.Controls.Add(this.tlpBarraSuperior);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarraSuperior.Location = new System.Drawing.Point(14, 14);
            this.pnlBarraSuperior.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlBarraSuperior.Name = "pnlBarraSuperior";
            this.pnlBarraSuperior.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlBarraSuperior.Size = new System.Drawing.Size(1252, 54);
            this.pnlBarraSuperior.TabIndex = 0;
            this.pnlBarraSuperior.Tag = "FondoSecundario";

            // 
            // tlpBarraSuperior
            // 
            this.tlpBarraSuperior.ColumnCount = 8;
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F)); // 0: Período:
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F)); // 1: cmbMes
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));  // 2: nudAnio
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F)); // 3: Mes Actual
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));  // 4: Espaciador
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F)); // 5: Copiar mes ant
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 195F)); // 6: + Ingreso Externo
            this.tlpBarraSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 195F)); // 7: - Gasto / Sueldo
            this.tlpBarraSuperior.Controls.Add(this.lblPeriodo, 0, 0);
            this.tlpBarraSuperior.Controls.Add(this.cmbMes, 1, 0);
            this.tlpBarraSuperior.Controls.Add(this.nudAnio, 2, 0);
            this.tlpBarraSuperior.Controls.Add(this.btnMesActual, 3, 0);
            this.tlpBarraSuperior.Controls.Add(this.btnCopiarAnterior, 5, 0);
            this.tlpBarraSuperior.Controls.Add(this.btnNuevoIngresoExt, 6, 0);
            this.tlpBarraSuperior.Controls.Add(this.btnNuevoGastoExt, 7, 0);
            this.tlpBarraSuperior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBarraSuperior.Location = new System.Drawing.Point(10, 6);
            this.tlpBarraSuperior.Name = "tlpBarraSuperior";
            this.tlpBarraSuperior.RowCount = 1;
            this.tlpBarraSuperior.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBarraSuperior.Size = new System.Drawing.Size(1230, 40);
            this.tlpBarraSuperior.TabIndex = 0;

            // 
            // lblPeriodo
            // 
            this.lblPeriodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPeriodo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriodo.Location = new System.Drawing.Point(0, 0);
            this.lblPeriodo.Margin = new System.Windows.Forms.Padding(0);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Size = new System.Drawing.Size(118, 40);
            this.lblPeriodo.TabIndex = 0;
            this.lblPeriodo.Text = "📅 Mes / Año:";
            this.lblPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // cmbMes
            // 
            this.cmbMes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbMes.FormattingEnabled = true;
            this.cmbMes.Location = new System.Drawing.Point(120, 6);
            this.cmbMes.Margin = new System.Windows.Forms.Padding(2, 3, 6, 3);
            this.cmbMes.Name = "cmbMes";
            this.cmbMes.Size = new System.Drawing.Size(132, 29);
            this.cmbMes.TabIndex = 1;
            this.cmbMes.SelectedIndexChanged += new System.EventHandler(this.FiltroPeriodo_Changed);

            // 
            // nudAnio
            // 
            this.nudAnio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudAnio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.nudAnio.Location = new System.Drawing.Point(260, 6);
            this.nudAnio.Margin = new System.Windows.Forms.Padding(2, 3, 8, 3);
            this.nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudAnio.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.nudAnio.Name = "nudAnio";
            this.nudAnio.Size = new System.Drawing.Size(74, 29);
            this.nudAnio.TabIndex = 2;
            this.nudAnio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            this.nudAnio.ValueChanged += new System.EventHandler(this.FiltroPeriodo_Changed);

            // 
            // btnMesActual
            // 
            this.btnMesActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMesActual.FlatAppearance.BorderSize = 0;
            this.btnMesActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesActual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMesActual.Location = new System.Drawing.Point(344, 3);
            this.btnMesActual.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnMesActual.Name = "btnMesActual";
            this.btnMesActual.Size = new System.Drawing.Size(104, 34);
            this.btnMesActual.TabIndex = 3;
            this.btnMesActual.Tag = "Secundario";
            this.btnMesActual.Text = "Mes Actual";
            this.btnMesActual.Click += new System.EventHandler(this.btnMesActual_Click);

            // 
            // btnCopiarAnterior
            // 
            this.btnCopiarAnterior.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopiarAnterior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCopiarAnterior.FlatAppearance.BorderSize = 0;
            this.btnCopiarAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopiarAnterior.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCopiarAnterior.Location = new System.Drawing.Point(668, 3);
            this.btnCopiarAnterior.Margin = new System.Windows.Forms.Padding(3);
            this.btnCopiarAnterior.Name = "btnCopiarAnterior";
            this.btnCopiarAnterior.Size = new System.Drawing.Size(169, 34);
            this.btnCopiarAnterior.TabIndex = 4;
            this.btnCopiarAnterior.Tag = "Primario";
            this.btnCopiarAnterior.Text = "📋 Copiar Mes Anterior";
            this.btnCopiarAnterior.Click += new System.EventHandler(this.btnCopiarAnterior_Click);

            // 
            // btnNuevoIngresoExt
            // 
            this.btnNuevoIngresoExt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnNuevoIngresoExt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoIngresoExt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNuevoIngresoExt.FlatAppearance.BorderSize = 0;
            this.btnNuevoIngresoExt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoIngresoExt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevoIngresoExt.ForeColor = System.Drawing.Color.White;
            this.btnNuevoIngresoExt.Location = new System.Drawing.Point(843, 3);
            this.btnNuevoIngresoExt.Margin = new System.Windows.Forms.Padding(3);
            this.btnNuevoIngresoExt.Name = "btnNuevoIngresoExt";
            this.btnNuevoIngresoExt.Size = new System.Drawing.Size(189, 34);
            this.btnNuevoIngresoExt.TabIndex = 5;
            this.btnNuevoIngresoExt.Text = "➕ Ingreso Externo";
            this.btnNuevoIngresoExt.UseVisualStyleBackColor = false;
            this.btnNuevoIngresoExt.Click += new System.EventHandler(this.btnNuevoIngresoExt_Click);

            // 
            // btnNuevoGastoExt
            // 
            this.btnNuevoGastoExt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnNuevoGastoExt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoGastoExt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNuevoGastoExt.FlatAppearance.BorderSize = 0;
            this.btnNuevoGastoExt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoGastoExt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevoGastoExt.ForeColor = System.Drawing.Color.White;
            this.btnNuevoGastoExt.Location = new System.Drawing.Point(1038, 3);
            this.btnNuevoGastoExt.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.btnNuevoGastoExt.Name = "btnNuevoGastoExt";
            this.btnNuevoGastoExt.Size = new System.Drawing.Size(192, 34);
            this.btnNuevoGastoExt.TabIndex = 6;
            this.btnNuevoGastoExt.Text = "➖ Gasto / Sueldo";
            this.btnNuevoGastoExt.UseVisualStyleBackColor = false;
            this.btnNuevoGastoExt.Click += new System.EventHandler(this.btnNuevoGastoExt_Click);

            // 
            // tlpTarjetas (3 Bloques: Sistema Interno vs Externo Manual vs Balance Global)
            // 
            this.tlpTarjetas.ColumnCount = 3;
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpTarjetas.Controls.Add(this.pnlSistema, 0, 0);
            this.tlpTarjetas.Controls.Add(this.pnlExterno, 1, 0);
            this.tlpTarjetas.Controls.Add(this.pnlGlobal, 2, 0);
            this.tlpTarjetas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTarjetas.Location = new System.Drawing.Point(14, 76);
            this.tlpTarjetas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpTarjetas.Name = "tlpTarjetas";
            this.tlpTarjetas.RowCount = 1;
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTarjetas.Size = new System.Drawing.Size(1252, 136);
            this.tlpTarjetas.TabIndex = 1;

            ConfigurarTarjetaBalance(this.pnlSistema, this.lblTituloSistema, this.lblDetalleSistema, this.lblNetoSistema, "🏢 FINANZAS INTERNAS DEL SISTEMA", new System.Windows.Forms.Padding(0, 0, 6, 0));
            ConfigurarTarjetaBalance(this.pnlExterno, this.lblTituloExterno, this.lblDetalleExterno, this.lblNetoExterno, "💼 FINANZAS EXTERNAS (MANUAL)", new System.Windows.Forms.Padding(4, 0, 4, 0));
            ConfigurarTarjetaBalance(this.pnlGlobal, this.lblTituloGlobal, this.lblDetalleGlobal, this.lblNetoGlobal, "⚖️ BALANCE FINAL GLOBAL UNIFICADO", new System.Windows.Forms.Padding(6, 0, 0, 0));

            // 
            // pnlGrillaContenedor
            // 
            this.pnlGrillaContenedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrillaContenedor.Controls.Add(this.dgvMovimientosExternos);
            this.pnlGrillaContenedor.Controls.Add(this.tlpCabeceraGrilla);
            this.pnlGrillaContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrillaContenedor.Location = new System.Drawing.Point(14, 222);
            this.pnlGrillaContenedor.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGrillaContenedor.Name = "pnlGrillaContenedor";
            this.pnlGrillaContenedor.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGrillaContenedor.Size = new System.Drawing.Size(1252, 464);
            this.pnlGrillaContenedor.TabIndex = 2;
            this.pnlGrillaContenedor.Tag = "FondoSecundario";

            // 
            // tlpCabeceraGrilla
            // 
            this.tlpCabeceraGrilla.ColumnCount = 3;
            this.tlpCabeceraGrilla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCabeceraGrilla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.tlpCabeceraGrilla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.tlpCabeceraGrilla.Controls.Add(this.lblTituloGrilla, 0, 0);
            this.tlpCabeceraGrilla.Controls.Add(this.btnEditarMovimiento, 1, 0);
            this.tlpCabeceraGrilla.Controls.Add(this.btnEliminarMovimiento, 2, 0);
            this.tlpCabeceraGrilla.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCabeceraGrilla.Location = new System.Drawing.Point(12, 12);
            this.tlpCabeceraGrilla.Name = "tlpCabeceraGrilla";
            this.tlpCabeceraGrilla.RowCount = 1;
            this.tlpCabeceraGrilla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCabeceraGrilla.Size = new System.Drawing.Size(1226, 40);
            this.tlpCabeceraGrilla.TabIndex = 0;

            // 
            // lblTituloGrilla
            // 
            this.lblTituloGrilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloGrilla.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloGrilla.Location = new System.Drawing.Point(0, 0);
            this.lblTituloGrilla.Margin = new System.Windows.Forms.Padding(0);
            this.lblTituloGrilla.Name = "lblTituloGrilla";
            this.lblTituloGrilla.Size = new System.Drawing.Size(976, 40);
            this.lblTituloGrilla.TabIndex = 0;
            this.lblTituloGrilla.Text = "📋 Detalle de Sueldos, Ingresos y Gastos Externos del Mes";
            this.lblTituloGrilla.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // btnEditarMovimiento
            // 
            this.btnEditarMovimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditarMovimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditarMovimiento.FlatAppearance.BorderSize = 0;
            this.btnEditarMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarMovimiento.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnEditarMovimiento.Location = new System.Drawing.Point(979, 3);
            this.btnEditarMovimiento.Margin = new System.Windows.Forms.Padding(3);
            this.btnEditarMovimiento.Name = "btnEditarMovimiento";
            this.btnEditarMovimiento.Size = new System.Drawing.Size(119, 34);
            this.btnEditarMovimiento.TabIndex = 1;
            this.btnEditarMovimiento.Tag = "Secundario";
            this.btnEditarMovimiento.Text = "✏️ Editar";
            this.btnEditarMovimiento.Click += new System.EventHandler(this.btnEditarMovimiento_Click);

            // 
            // btnEliminarMovimiento
            // 
            this.btnEliminarMovimiento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnEliminarMovimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarMovimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEliminarMovimiento.FlatAppearance.BorderSize = 0;
            this.btnEliminarMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarMovimiento.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnEliminarMovimiento.ForeColor = System.Drawing.Color.White;
            this.btnEliminarMovimiento.Location = new System.Drawing.Point(1104, 3);
            this.btnEliminarMovimiento.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.btnEliminarMovimiento.Name = "btnEliminarMovimiento";
            this.btnEliminarMovimiento.Size = new System.Drawing.Size(122, 34);
            this.btnEliminarMovimiento.TabIndex = 2;
            this.btnEliminarMovimiento.Text = "🗑️ Desactivar";
            this.btnEliminarMovimiento.UseVisualStyleBackColor = false;
            this.btnEliminarMovimiento.Click += new System.EventHandler(this.btnEliminarMovimiento_Click);

            // 
            // dgvMovimientosExternos
            // 
            this.dgvMovimientosExternos.AllowUserToAddRows = false;
            this.dgvMovimientosExternos.AllowUserToDeleteRows = false;
            this.dgvMovimientosExternos.AllowUserToResizeRows = false;
            this.dgvMovimientosExternos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientosExternos.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovimientosExternos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMovimientosExternos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMovimientosExternos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvMovimientosExternos.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvMovimientosExternos.ColumnHeadersHeight = 38;
            this.dgvMovimientosExternos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMovimientosExternos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colFecha, this.colTipo, this.colCategoria, this.colConcepto, this.colMonto, this.colUsuario
            });
            this.dgvMovimientosExternos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovimientosExternos.EnableHeadersVisualStyles = false;
            this.dgvMovimientosExternos.Location = new System.Drawing.Point(12, 52);
            this.dgvMovimientosExternos.MultiSelect = false;
            this.dgvMovimientosExternos.Name = "dgvMovimientosExternos";
            this.dgvMovimientosExternos.ReadOnly = true;
            this.dgvMovimientosExternos.RowHeadersVisible = false;
            this.dgvMovimientosExternos.RowTemplate.Height = 34;
            this.dgvMovimientosExternos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientosExternos.Size = new System.Drawing.Size(1226, 398);
            this.dgvMovimientosExternos.TabIndex = 1;
            this.dgvMovimientosExternos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMovimientosExternos_CellFormatting);

            this.colId.Name = "colId";
            this.colId.Visible = false;

            this.colFecha.FillWeight = 13F;
            this.colFecha.HeaderText = "📅 Fecha Carga";
            this.colFecha.Name = "colFecha";

            this.colTipo.FillWeight = 13F;
            this.colTipo.HeaderText = "📌 Tipo";
            this.colTipo.Name = "colTipo";

            this.colCategoria.FillWeight = 20F;
            this.colCategoria.HeaderText = "🏷️ Categoría";
            this.colCategoria.Name = "colCategoria";

            this.colConcepto.FillWeight = 32F;
            this.colConcepto.HeaderText = "📝 Concepto / Descripción";
            this.colConcepto.Name = "colConcepto";

            montoStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            montoStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.colMonto.DefaultCellStyle = montoStyle;
            this.colMonto.FillWeight = 16F;
            this.colMonto.HeaderText = "💵 Monto";
            this.colMonto.Name = "colMonto";

            this.colUsuario.FillWeight = 18F;
            this.colUsuario.HeaderText = "👤 Registrado por";
            this.colUsuario.Name = "colUsuario";

            // 
            // pnlModal (Modal flotante estilo Control_Gym)
            // 
            this.pnlModal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModal.Controls.Add(this.lblTituloModal);
            this.pnlModal.Controls.Add(this.lblCategoriaModal);
            this.pnlModal.Controls.Add(this.cmbCategoriaModal);
            this.pnlModal.Controls.Add(this.lblConceptoModal);
            this.pnlModal.Controls.Add(this.txtConceptoModal);
            this.pnlModal.Controls.Add(this.lblMontoModal);
            this.pnlModal.Controls.Add(this.txtMontoModal);
            this.pnlModal.Controls.Add(this.lblPeriodoModal);
            this.pnlModal.Controls.Add(this.cmbMesModal);
            this.pnlModal.Controls.Add(this.nudAnioModal);
            this.pnlModal.Controls.Add(this.btnGuardarModal);
            this.pnlModal.Controls.Add(this.btnCancelarModal);
            this.pnlModal.Location = new System.Drawing.Point(350, 150);
            this.pnlModal.Name = "pnlModal";
            this.pnlModal.Size = new System.Drawing.Size(580, 395);
            this.pnlModal.TabIndex = 3;
            this.pnlModal.Visible = false;

            this.lblTituloModal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloModal.Location = new System.Drawing.Point(20, 16);
            this.lblTituloModal.Name = "lblTituloModal";
            this.lblTituloModal.Size = new System.Drawing.Size(536, 28);
            this.lblTituloModal.Text = "➕ Registrar Movimiento Externo";

            this.lblCategoriaModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCategoriaModal.Location = new System.Drawing.Point(20, 56);
            this.lblCategoriaModal.Name = "lblCategoriaModal";
            this.lblCategoriaModal.Size = new System.Drawing.Size(536, 22);
            this.lblCategoriaModal.Text = "🏷️ Categoría:";

            this.cmbCategoriaModal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoriaModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategoriaModal.Location = new System.Drawing.Point(20, 80);
            this.cmbCategoriaModal.Name = "cmbCategoriaModal";
            this.cmbCategoriaModal.Size = new System.Drawing.Size(536, 31);

            this.lblConceptoModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConceptoModal.Location = new System.Drawing.Point(20, 120);
            this.lblConceptoModal.Name = "lblConceptoModal";
            this.lblConceptoModal.Size = new System.Drawing.Size(536, 22);
            this.lblConceptoModal.Text = "📝 Concepto (Ej: Sueldo de Ana / Plan Social):";

            this.txtConceptoModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConceptoModal.Location = new System.Drawing.Point(20, 144);
            this.txtConceptoModal.MaxLength = 190;
            this.txtConceptoModal.Name = "txtConceptoModal";
            this.txtConceptoModal.Size = new System.Drawing.Size(536, 30);

            this.lblMontoModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMontoModal.Location = new System.Drawing.Point(20, 184);
            this.lblMontoModal.Name = "lblMontoModal";
            this.lblMontoModal.Size = new System.Drawing.Size(220, 22);
            this.lblMontoModal.Text = "💵 Monto ($):";

            this.txtMontoModal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtMontoModal.Location = new System.Drawing.Point(20, 208);
            this.txtMontoModal.Name = "txtMontoModal";
            this.txtMontoModal.Size = new System.Drawing.Size(220, 32);
            this.txtMontoModal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMontoModal_KeyPress);
            this.txtMontoModal.TextChanged += new System.EventHandler(this.txtMontoModal_TextChanged);

            this.lblPeriodoModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriodoModal.Location = new System.Drawing.Point(256, 184);
            this.lblPeriodoModal.Name = "lblPeriodoModal";
            this.lblPeriodoModal.Size = new System.Drawing.Size(300, 22);
            this.lblPeriodoModal.Text = "📅 Mes / Año Imputado:";

            this.cmbMesModal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMesModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMesModal.Location = new System.Drawing.Point(256, 208);
            this.cmbMesModal.Name = "cmbMesModal";
            this.cmbMesModal.Size = new System.Drawing.Size(196, 31);

            this.nudAnioModal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.nudAnioModal.Location = new System.Drawing.Point(460, 208);
            this.nudAnioModal.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudAnioModal.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.nudAnioModal.Name = "nudAnioModal";
            this.nudAnioModal.Size = new System.Drawing.Size(96, 30);
            this.nudAnioModal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudAnioModal.Value = new decimal(new int[] { 2026, 0, 0, 0 });

            this.btnGuardarModal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnGuardarModal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarModal.FlatAppearance.BorderSize = 0;
            this.btnGuardarModal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardarModal.ForeColor = System.Drawing.Color.White;
            this.btnGuardarModal.Location = new System.Drawing.Point(20, 326);
            this.btnGuardarModal.Name = "btnGuardarModal";
            this.btnGuardarModal.Size = new System.Drawing.Size(368, 44);
            this.btnGuardarModal.Text = "✅ GUARDAR MOVIMIENTO";
            this.btnGuardarModal.UseVisualStyleBackColor = false;
            this.btnGuardarModal.Click += new System.EventHandler(this.btnGuardarModal_Click);

            this.btnCancelarModal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnCancelarModal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarModal.FlatAppearance.BorderSize = 0;
            this.btnCancelarModal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelarModal.ForeColor = System.Drawing.Color.White;
            this.btnCancelarModal.Location = new System.Drawing.Point(398, 326);
            this.btnCancelarModal.Name = "btnCancelarModal";
            this.btnCancelarModal.Size = new System.Drawing.Size(160, 44);
            this.btnCancelarModal.Text = "❌ CANCELAR";
            this.btnCancelarModal.UseVisualStyleBackColor = false;
            this.btnCancelarModal.Click += new System.EventHandler(this.btnCancelarModal_Click);

            // 
            // FrmFinanzasMensuales
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1280, 700);
            this.Controls.Add(this.pnlModal);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmFinanzasMensuales";
            this.Text = "Ingresos y Gastos Mensuales";
            this.SizeChanged += new System.EventHandler(this.FrmFinanzasMensuales_SizeChanged);

            this.tlpPrincipal.ResumeLayout(false);
            this.pnlBarraSuperior.ResumeLayout(false);
            this.tlpBarraSuperior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudAnio)).EndInit();
            this.tlpTarjetas.ResumeLayout(false);
            this.pnlSistema.ResumeLayout(false);
            this.pnlExterno.ResumeLayout(false);
            this.pnlGlobal.ResumeLayout(false);
            this.pnlGrillaContenedor.ResumeLayout(false);
            this.tlpCabeceraGrilla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientosExternos)).EndInit();
            this.pnlModal.ResumeLayout(false);
            this.pnlModal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnioModal)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigurarTarjetaBalance(System.Windows.Forms.Panel pnl, System.Windows.Forms.Label lblTitulo, System.Windows.Forms.Label lblDetalle, System.Windows.Forms.Label lblNeto, string titulo, System.Windows.Forms.Padding margin)
        {
            pnl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnl.Controls.Add(lblNeto);
            pnl.Controls.Add(lblDetalle);
            pnl.Controls.Add(lblTitulo);
            pnl.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl.Margin = margin;
            pnl.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            pnl.Tag = "FondoSecundario";

            lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblTitulo.Height = 24;
            lblTitulo.Text = titulo;

            lblDetalle.AutoEllipsis = true;
            lblDetalle.Dock = System.Windows.Forms.DockStyle.Top;
            lblDetalle.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblDetalle.Height = 56;
            lblDetalle.Text = "Ingresos: $ 0 | Gastos: $ 0";

            lblNeto.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNeto.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblNeto.Text = "Balance: $ 0";
            lblNeto.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        }

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.TableLayoutPanel tlpBarraSuperior;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.NumericUpDown nudAnio;
        private System.Windows.Forms.Button btnMesActual;
        private System.Windows.Forms.Button btnCopiarAnterior;
        private System.Windows.Forms.Button btnNuevoIngresoExt;
        private System.Windows.Forms.Button btnNuevoGastoExt;
        private System.Windows.Forms.TableLayoutPanel tlpTarjetas;
        private System.Windows.Forms.Panel pnlSistema;
        private System.Windows.Forms.Label lblTituloSistema;
        private System.Windows.Forms.Label lblDetalleSistema;
        private System.Windows.Forms.Label lblNetoSistema;
        private System.Windows.Forms.Panel pnlExterno;
        private System.Windows.Forms.Label lblTituloExterno;
        private System.Windows.Forms.Label lblDetalleExterno;
        private System.Windows.Forms.Label lblNetoExterno;
        private System.Windows.Forms.Panel pnlGlobal;
        private System.Windows.Forms.Label lblTituloGlobal;
        private System.Windows.Forms.Label lblDetalleGlobal;
        private System.Windows.Forms.Label lblNetoGlobal;
        private System.Windows.Forms.Panel pnlGrillaContenedor;
        private System.Windows.Forms.TableLayoutPanel tlpCabeceraGrilla;
        private System.Windows.Forms.Label lblTituloGrilla;
        private System.Windows.Forms.Button btnEditarMovimiento;
        private System.Windows.Forms.Button btnEliminarMovimiento;
        private System.Windows.Forms.DataGridView dgvMovimientosExternos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.Panel pnlModal;
        private System.Windows.Forms.Label lblTituloModal;
        private System.Windows.Forms.Label lblCategoriaModal;
        private System.Windows.Forms.ComboBox cmbCategoriaModal;
        private System.Windows.Forms.Label lblConceptoModal;
        private System.Windows.Forms.TextBox txtConceptoModal;
        private System.Windows.Forms.Label lblMontoModal;
        private System.Windows.Forms.TextBox txtMontoModal;
        private System.Windows.Forms.Label lblPeriodoModal;
        private System.Windows.Forms.ComboBox cmbMesModal;
        private System.Windows.Forms.NumericUpDown nudAnioModal;
        private System.Windows.Forms.Button btnGuardarModal;
        private System.Windows.Forms.Button btnCancelarModal;
    }
}