namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmExportarExcel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTituloModulo = new System.Windows.Forms.Panel();
            this.lblTituloModulo = new System.Windows.Forms.Label();
            this.pnlBarraSuperior = new System.Windows.Forms.Panel();
            this.lblResumenSeleccion = new System.Windows.Forms.Label();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.tlpSidebar = new System.Windows.Forms.TableLayoutPanel();
            this.lblTituloLista = new System.Windows.Forms.Label();
            this.clbTablas = new System.Windows.Forms.CheckedListBox();
            this.tlpBotonesSeleccion = new System.Windows.Forms.TableLayoutPanel();
            this.btnMarcarTodas = new System.Windows.Forms.Button();
            this.btnDesmarcarTodas = new System.Windows.Forms.Button();
            this.pnlRangoFechas = new System.Windows.Forms.Panel();
            this.tlpRangoFechas = new System.Windows.Forms.TableLayoutPanel();
            this.chkFiltrarFechas = new System.Windows.Forms.CheckBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.tlpPresetsFecha = new System.Windows.Forms.TableLayoutPanel();
            this.btnMesActual = new System.Windows.Forms.Button();
            this.btnAnioActual = new System.Windows.Forms.Button();
            this.pnlGrillaPreview = new System.Windows.Forms.Panel();
            this.dgvVistaPrevia = new System.Windows.Forms.DataGridView();
            this.pnlHeaderPreview = new System.Windows.Forms.Panel();
            this.lblTituloPreview = new System.Windows.Forms.Label();
            this.cmbModoExportacion = new System.Windows.Forms.ComboBox();
            this.tlpPrincipal.SuspendLayout();
            this.pnlTituloModulo.SuspendLayout();
            this.pnlBarraSuperior.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.tlpSidebar.SuspendLayout();
            this.tlpBotonesSeleccion.SuspendLayout();
            this.pnlRangoFechas.SuspendLayout();
            this.tlpRangoFechas.SuspendLayout();
            this.tlpPresetsFecha.SuspendLayout();
            this.pnlGrillaPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).BeginInit();
            this.pnlHeaderPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlTituloModulo, 0, 0);
            this.tlpPrincipal.Controls.Add(this.pnlBarraSuperior, 1, 0);
            this.tlpPrincipal.Controls.Add(this.pnlSidebar, 0, 1);
            this.tlpPrincipal.Controls.Add(this.pnlGrillaPreview, 1, 1);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(18);
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1300, 720);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // pnlTituloModulo
            // 
            this.pnlTituloModulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTituloModulo.Controls.Add(this.lblTituloModulo);
            this.pnlTituloModulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTituloModulo.Location = new System.Drawing.Point(18, 18);
            this.pnlTituloModulo.Margin = new System.Windows.Forms.Padding(0, 0, 10, 5);
            this.pnlTituloModulo.Name = "pnlTituloModulo";
            this.pnlTituloModulo.Size = new System.Drawing.Size(330, 70);
            this.pnlTituloModulo.TabIndex = 0;
            this.pnlTituloModulo.Tag = "FondoSecundario";
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.Location = new System.Drawing.Point(0, 0);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Size = new System.Drawing.Size(328, 68);
            this.lblTituloModulo.TabIndex = 0;
            this.lblTituloModulo.Tag = "TituloModulo";
            this.lblTituloModulo.Text = "📊 Exportar a Excel";
            this.lblTituloModulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBarraSuperior
            // 
            this.pnlBarraSuperior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBarraSuperior.Controls.Add(this.lblResumenSeleccion);
            this.pnlBarraSuperior.Controls.Add(this.btnExportarExcel);
            this.pnlBarraSuperior.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarraSuperior.Location = new System.Drawing.Point(368, 18);
            this.pnlBarraSuperior.Margin = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.pnlBarraSuperior.Name = "pnlBarraSuperior";
            this.pnlBarraSuperior.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlBarraSuperior.Size = new System.Drawing.Size(914, 70);
            this.pnlBarraSuperior.TabIndex = 1;
            this.pnlBarraSuperior.Tag = "FondoSecundario";
            // 
            // lblResumenSeleccion
            // 
            this.lblResumenSeleccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResumenSeleccion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblResumenSeleccion.Location = new System.Drawing.Point(15, 10);
            this.lblResumenSeleccion.Name = "lblResumenSeleccion";
            this.lblResumenSeleccion.Size = new System.Drawing.Size(642, 48);
            this.lblResumenSeleccion.TabIndex = 0;
            this.lblResumenSeleccion.Text = "📋 0 categorías marcadas";
            this.lblResumenSeleccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarExcel.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExportarExcel.FlatAppearance.BorderSize = 0;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportarExcel.Location = new System.Drawing.Point(657, 10);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(240, 48);
            this.btnExportarExcel.TabIndex = 1;
            this.btnExportarExcel.Tag = "Exito";
            this.btnExportarExcel.Text = "📥 Exportar Seleccionadas";
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSidebar.Controls.Add(this.tlpSidebar);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Location = new System.Drawing.Point(18, 103);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(0, 10, 10, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlSidebar.Size = new System.Drawing.Size(330, 599);
            this.pnlSidebar.TabIndex = 2;
            this.pnlSidebar.Tag = "FondoSecundario";
            // 
            // tlpSidebar
            // 
            this.tlpSidebar.ColumnCount = 1;
            this.tlpSidebar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSidebar.Controls.Add(this.lblTituloLista, 0, 0);
            this.tlpSidebar.Controls.Add(this.clbTablas, 0, 1);
            this.tlpSidebar.Controls.Add(this.tlpBotonesSeleccion, 0, 2);
            this.tlpSidebar.Controls.Add(this.pnlRangoFechas, 0, 3);
            this.tlpSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSidebar.Location = new System.Drawing.Point(12, 12);
            this.tlpSidebar.Name = "tlpSidebar";
            this.tlpSidebar.RowCount = 4;
            this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 182F));
            this.tlpSidebar.Size = new System.Drawing.Size(304, 573);
            this.tlpSidebar.TabIndex = 0;
            // 
            // lblTituloLista
            // 
            this.lblTituloLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloLista.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloLista.Location = new System.Drawing.Point(3, 0);
            this.lblTituloLista.Name = "lblTituloLista";
            this.lblTituloLista.Size = new System.Drawing.Size(298, 32);
            this.lblTituloLista.TabIndex = 0;
            this.lblTituloLista.Text = "📊 DATOS A EXPORTAR";
            this.lblTituloLista.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clbTablas
            // 
            this.clbTablas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbTablas.CheckOnClick = true;
            this.clbTablas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbTablas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.clbTablas.FormattingEnabled = true;
            this.clbTablas.IntegralHeight = false;
            this.clbTablas.Location = new System.Drawing.Point(3, 36);
            this.clbTablas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 6);
            this.clbTablas.Name = "clbTablas";
            this.clbTablas.Size = new System.Drawing.Size(298, 305);
            this.clbTablas.TabIndex = 1;
            this.clbTablas.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbTablas_ItemCheck);
            this.clbTablas.SelectedIndexChanged += new System.EventHandler(this.clbTablas_SelectedIndexChanged);
            // 
            // tlpBotonesSeleccion
            // 
            this.tlpBotonesSeleccion.ColumnCount = 2;
            this.tlpBotonesSeleccion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotonesSeleccion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBotonesSeleccion.Controls.Add(this.btnMarcarTodas, 0, 0);
            this.tlpBotonesSeleccion.Controls.Add(this.btnDesmarcarTodas, 1, 0);
            this.tlpBotonesSeleccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBotonesSeleccion.Location = new System.Drawing.Point(0, 347);
            this.tlpBotonesSeleccion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.tlpBotonesSeleccion.Name = "tlpBotonesSeleccion";
            this.tlpBotonesSeleccion.RowCount = 1;
            this.tlpBotonesSeleccion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBotonesSeleccion.Size = new System.Drawing.Size(304, 38);
            this.tlpBotonesSeleccion.TabIndex = 2;
            // 
            // btnMarcarTodas
            // 
            this.btnMarcarTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarcarTodas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMarcarTodas.FlatAppearance.BorderSize = 0;
            this.btnMarcarTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarcarTodas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMarcarTodas.Location = new System.Drawing.Point(3, 2);
            this.btnMarcarTodas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMarcarTodas.Name = "btnMarcarTodas";
            this.btnMarcarTodas.Size = new System.Drawing.Size(146, 34);
            this.btnMarcarTodas.TabIndex = 0;
            this.btnMarcarTodas.Tag = "Primario";
            this.btnMarcarTodas.Text = "☑️ Todas";
            this.btnMarcarTodas.Click += new System.EventHandler(this.btnMarcarTodas_Click);
            // 
            // btnDesmarcarTodas
            // 
            this.btnDesmarcarTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesmarcarTodas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDesmarcarTodas.FlatAppearance.BorderSize = 0;
            this.btnDesmarcarTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesmarcarTodas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDesmarcarTodas.Location = new System.Drawing.Point(155, 2);
            this.btnDesmarcarTodas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDesmarcarTodas.Name = "btnDesmarcarTodas";
            this.btnDesmarcarTodas.Size = new System.Drawing.Size(146, 34);
            this.btnDesmarcarTodas.TabIndex = 1;
            this.btnDesmarcarTodas.Tag = "Limpiar";
            this.btnDesmarcarTodas.Text = "⬜ Ninguna";
            this.btnDesmarcarTodas.Click += new System.EventHandler(this.btnDesmarcarTodas_Click);
            // 
            // pnlRangoFechas
            // 
            this.pnlRangoFechas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRangoFechas.Controls.Add(this.tlpRangoFechas);
            this.pnlRangoFechas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRangoFechas.Location = new System.Drawing.Point(3, 395);
            this.pnlRangoFechas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 2);
            this.pnlRangoFechas.Name = "pnlRangoFechas";
            this.pnlRangoFechas.Padding = new System.Windows.Forms.Padding(8);
            this.pnlRangoFechas.Size = new System.Drawing.Size(298, 176);
            this.pnlRangoFechas.TabIndex = 3;
            this.pnlRangoFechas.Tag = "FondoElemento";
            // 
            // tlpRangoFechas
            // 
            this.tlpRangoFechas.ColumnCount = 2;
            this.tlpRangoFechas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpRangoFechas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRangoFechas.Controls.Add(this.chkFiltrarFechas, 0, 0);
            this.tlpRangoFechas.Controls.Add(this.lblDesde, 0, 1);
            this.tlpRangoFechas.Controls.Add(this.dtpFechaDesde, 1, 1);
            this.tlpRangoFechas.Controls.Add(this.lblHasta, 0, 2);
            this.tlpRangoFechas.Controls.Add(this.dtpFechaHasta, 1, 2);
            this.tlpRangoFechas.Controls.Add(this.tlpPresetsFecha, 0, 3);
            this.tlpRangoFechas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRangoFechas.Location = new System.Drawing.Point(8, 8);
            this.tlpRangoFechas.Name = "tlpRangoFechas";
            this.tlpRangoFechas.RowCount = 4;
            this.tlpRangoFechas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpRangoFechas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpRangoFechas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpRangoFechas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRangoFechas.Size = new System.Drawing.Size(280, 158);
            this.tlpRangoFechas.TabIndex = 0;
            // 
            // chkFiltrarFechas
            // 
            this.chkFiltrarFechas.Checked = true;
            this.chkFiltrarFechas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tlpRangoFechas.SetColumnSpan(this.chkFiltrarFechas, 2);
            this.chkFiltrarFechas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkFiltrarFechas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkFiltrarFechas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkFiltrarFechas.Location = new System.Drawing.Point(3, 2);
            this.chkFiltrarFechas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkFiltrarFechas.Name = "chkFiltrarFechas";
            this.chkFiltrarFechas.Size = new System.Drawing.Size(274, 28);
            this.chkFiltrarFechas.TabIndex = 0;
            this.chkFiltrarFechas.Text = "📅 Filtrar por Rango de Fechas";
            this.chkFiltrarFechas.UseVisualStyleBackColor = true;
            this.chkFiltrarFechas.CheckedChanged += new System.EventHandler(this.chkFiltrarFechas_CheckedChanged);
            // 
            // lblDesde
            // 
            this.lblDesde.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDesde.Location = new System.Drawing.Point(3, 32);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(69, 38);
            this.lblDesde.TabIndex = 1;
            this.lblDesde.Text = "Desde:";
            this.lblDesde.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFechaDesde
            // 
            this.dtpFechaDesde.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFechaDesde.CalendarFont = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFechaDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesde.Location = new System.Drawing.Point(78, 36);
            this.dtpFechaDesde.Name = "dtpFechaDesde";
            this.dtpFechaDesde.Size = new System.Drawing.Size(199, 30);
            this.dtpFechaDesde.TabIndex = 2;
            this.dtpFechaDesde.ValueChanged += new System.EventHandler(this.dtpFechaDesde_ValueChanged);
            // 
            // lblHasta
            // 
            this.lblHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHasta.Location = new System.Drawing.Point(3, 70);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(69, 38);
            this.lblHasta.TabIndex = 3;
            this.lblHasta.Text = "Hasta:";
            this.lblHasta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFechaHasta
            // 
            this.dtpFechaHasta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFechaHasta.CalendarFont = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFechaHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaHasta.Location = new System.Drawing.Point(78, 74);
            this.dtpFechaHasta.Name = "dtpFechaHasta";
            this.dtpFechaHasta.Size = new System.Drawing.Size(199, 30);
            this.dtpFechaHasta.TabIndex = 4;
            this.dtpFechaHasta.ValueChanged += new System.EventHandler(this.dtpFechaHasta_ValueChanged);
            // 
            // tlpPresetsFecha
            // 
            this.tlpPresetsFecha.ColumnCount = 2;
            this.tlpRangoFechas.SetColumnSpan(this.tlpPresetsFecha, 2);
            this.tlpPresetsFecha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPresetsFecha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPresetsFecha.Controls.Add(this.btnMesActual, 0, 0);
            this.tlpPresetsFecha.Controls.Add(this.btnAnioActual, 1, 0);
            this.tlpPresetsFecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPresetsFecha.Location = new System.Drawing.Point(0, 110);
            this.tlpPresetsFecha.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.tlpPresetsFecha.Name = "tlpPresetsFecha";
            this.tlpPresetsFecha.RowCount = 1;
            this.tlpPresetsFecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPresetsFecha.Size = new System.Drawing.Size(280, 48);
            this.tlpPresetsFecha.TabIndex = 5;
            // 
            // btnMesActual
            // 
            this.btnMesActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMesActual.FlatAppearance.BorderSize = 0;
            this.btnMesActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesActual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMesActual.Location = new System.Drawing.Point(2, 4);
            this.btnMesActual.Margin = new System.Windows.Forms.Padding(2, 4, 3, 2);
            this.btnMesActual.Name = "btnMesActual";
            this.btnMesActual.Size = new System.Drawing.Size(135, 42);
            this.btnMesActual.TabIndex = 0;
            this.btnMesActual.Tag = "Secundario";
            this.btnMesActual.Text = "🔄 Mes Actual";
            this.btnMesActual.Click += new System.EventHandler(this.btnMesActual_Click);
            // 
            // btnAnioActual
            // 
            this.btnAnioActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnioActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAnioActual.FlatAppearance.BorderSize = 0;
            this.btnAnioActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnioActual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAnioActual.Location = new System.Drawing.Point(143, 4);
            this.btnAnioActual.Margin = new System.Windows.Forms.Padding(3, 4, 2, 2);
            this.btnAnioActual.Name = "btnAnioActual";
            this.btnAnioActual.Size = new System.Drawing.Size(135, 42);
            this.btnAnioActual.TabIndex = 1;
            this.btnAnioActual.Tag = "Secundario";
            this.btnAnioActual.Text = "📆 Año Actual";
            this.btnAnioActual.Click += new System.EventHandler(this.btnAnioActual_Click);
            // 
            // pnlGrillaPreview
            // 
            this.pnlGrillaPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrillaPreview.Controls.Add(this.dgvVistaPrevia);
            this.pnlGrillaPreview.Controls.Add(this.pnlHeaderPreview);
            this.pnlGrillaPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrillaPreview.Location = new System.Drawing.Point(368, 103);
            this.pnlGrillaPreview.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnlGrillaPreview.Name = "pnlGrillaPreview";
            this.pnlGrillaPreview.Padding = new System.Windows.Forms.Padding(10);
            this.pnlGrillaPreview.Size = new System.Drawing.Size(914, 599);
            this.pnlGrillaPreview.TabIndex = 3;
            this.pnlGrillaPreview.Tag = "FondoSecundario";
            // 
            // dgvVistaPrevia
            // 
            this.dgvVistaPrevia.AllowUserToAddRows = false;
            this.dgvVistaPrevia.AllowUserToDeleteRows = false;
            this.dgvVistaPrevia.AllowUserToResizeRows = false;
            this.dgvVistaPrevia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVistaPrevia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVistaPrevia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVistaPrevia.Location = new System.Drawing.Point(10, 48);
            this.dgvVistaPrevia.MultiSelect = false;
            this.dgvVistaPrevia.Name = "dgvVistaPrevia";
            this.dgvVistaPrevia.ReadOnly = true;
            this.dgvVistaPrevia.RowHeadersVisible = false;
            this.dgvVistaPrevia.RowHeadersWidth = 51;
            this.dgvVistaPrevia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVistaPrevia.Size = new System.Drawing.Size(892, 539);
            this.dgvVistaPrevia.TabIndex = 1;
            // 
            // pnlHeaderPreview
            // 
            this.pnlHeaderPreview.Controls.Add(this.lblTituloPreview);
            this.pnlHeaderPreview.Controls.Add(this.cmbModoExportacion);
            this.pnlHeaderPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderPreview.Location = new System.Drawing.Point(10, 10);
            this.pnlHeaderPreview.Name = "pnlHeaderPreview";
            this.pnlHeaderPreview.Padding = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.pnlHeaderPreview.Size = new System.Drawing.Size(892, 38);
            this.pnlHeaderPreview.TabIndex = 0;
            // 
            // lblTituloPreview
            // 
            this.lblTituloPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloPreview.Location = new System.Drawing.Point(0, 2);
            this.lblTituloPreview.Name = "lblTituloPreview";
            this.lblTituloPreview.Size = new System.Drawing.Size(642, 32);
            this.lblTituloPreview.TabIndex = 0;
            this.lblTituloPreview.Text = "👁️ Haz clic en una categoría para ver su vista previa";
            this.lblTituloPreview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbModoExportacion
            // 
            this.cmbModoExportacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbModoExportacion.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbModoExportacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModoExportacion.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbModoExportacion.FormattingEnabled = true;
            this.cmbModoExportacion.Location = new System.Drawing.Point(642, 2);
            this.cmbModoExportacion.Name = "cmbModoExportacion";
            this.cmbModoExportacion.Size = new System.Drawing.Size(250, 29);
            this.cmbModoExportacion.TabIndex = 2;
            // 
            // FrmExportarExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 720);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmExportarExcel";
            this.Text = "📊 Exportar Datos a Excel";
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlTituloModulo.ResumeLayout(false);
            this.pnlBarraSuperior.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.tlpSidebar.ResumeLayout(false);
            this.tlpBotonesSeleccion.ResumeLayout(false);
            this.pnlRangoFechas.ResumeLayout(false);
            this.tlpRangoFechas.ResumeLayout(false);
            this.tlpPresetsFecha.ResumeLayout(false);
            this.pnlGrillaPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).EndInit();
            this.pnlHeaderPreview.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlTituloModulo;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Panel pnlBarraSuperior;
        private System.Windows.Forms.Label lblResumenSeleccion;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.TableLayoutPanel tlpSidebar;
        private System.Windows.Forms.Label lblTituloLista;
        private System.Windows.Forms.CheckedListBox clbTablas;
        private System.Windows.Forms.TableLayoutPanel tlpBotonesSeleccion;
        private System.Windows.Forms.Button btnMarcarTodas;
        private System.Windows.Forms.Button btnDesmarcarTodas;
        private System.Windows.Forms.Panel pnlRangoFechas;
        private System.Windows.Forms.TableLayoutPanel tlpRangoFechas;
        private System.Windows.Forms.CheckBox chkFiltrarFechas;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpFechaDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpFechaHasta;
        private System.Windows.Forms.TableLayoutPanel tlpPresetsFecha;
        private System.Windows.Forms.Button btnMesActual;
        private System.Windows.Forms.Button btnAnioActual;
        private System.Windows.Forms.Panel pnlGrillaPreview;
        private System.Windows.Forms.Panel pnlHeaderPreview;
        private System.Windows.Forms.Label lblTituloPreview;
        private System.Windows.Forms.ComboBox cmbModoExportacion;
        private System.Windows.Forms.DataGridView dgvVistaPrevia;
    }
}