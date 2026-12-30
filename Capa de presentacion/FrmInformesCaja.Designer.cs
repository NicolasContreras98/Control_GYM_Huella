namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmInformesCaja
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _temaDesde?.Dispose();
                _temaHasta?.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();

            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.tlpBarraFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.lblTipoInforme = new System.Windows.Forms.Label();
            this.cmbTipoInforme = new System.Windows.Forms.ComboBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnHoy = new System.Windows.Forms.Button();
            this.btnSemana = new System.Windows.Forms.Button();
            this.btnMesActual = new System.Windows.Forms.Button();
            this.btnAnioActual = new System.Windows.Forms.Button();
            this.btnTodo = new System.Windows.Forms.Button();
            this.btnExportarPng = new System.Windows.Forms.Button();
            this.tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpi1Titulo = new System.Windows.Forms.Label();
            this.lblKpi1Valor = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpi2Titulo = new System.Windows.Forms.Label();
            this.lblKpi2Valor = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpi3Titulo = new System.Windows.Forms.Label();
            this.lblKpi3Valor = new System.Windows.Forms.Label();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpi4Titulo = new System.Windows.Forms.Label();
            this.lblKpi4Valor = new System.Windows.Forms.Label();
            this.tlpGraficos = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGraficoIzq = new System.Windows.Forms.Panel();
            this.chartPrincipal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlGraficoDer = new System.Windows.Forms.Panel();
            this.chartSecundario = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.tlpPrincipal.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.tlpBarraFiltros.SuspendLayout();
            this.tlpKpis.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.tlpGraficos.SuspendLayout();
            this.pnlGraficoIzq.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPrincipal)).BeginInit();
            this.pnlGraficoDer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSecundario)).BeginInit();
            this.SuspendLayout();

            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlFiltros, 0, 0);
            this.tlpPrincipal.Controls.Add(this.tlpKpis, 0, 1);
            this.tlpPrincipal.Controls.Add(this.tlpGraficos, 0, 2);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            this.tlpPrincipal.RowCount = 3;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1300, 720);
            this.tlpPrincipal.TabIndex = 0;

            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFiltros.Controls.Add(this.tlpBarraFiltros);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFiltros.Location = new System.Drawing.Point(14, 12);
            this.pnlFiltros.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.pnlFiltros.Size = new System.Drawing.Size(1272, 104);
            this.pnlFiltros.TabIndex = 0;
            this.pnlFiltros.Tag = "FondoSecundario";

            // 
            // tlpBarraFiltros (2 filas amplias para evitar recortes)
            // Fila 0: [Informe Estadístico:] [ComboBox amplio] ... [Exportar PNG]
            // Fila 1: [Desde:] [dtpDesde] [Hasta:] [dtpHasta] [Hoy] [Últimos 7 días] [Mes actual] [Año actual] [Todo el historial]
            // 
            this.tlpBarraFiltros.ColumnCount = 11;
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F)); // Col 0: Informe Estadístico / Desde
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F)); // Col 1: dtpDesde / parte de Combo
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));  // Col 2: Hasta: / parte de Combo
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F)); // Col 3: dtpHasta / parte de Combo
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 74F));  // Col 4: Hoy / parte de Combo
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F)); // Col 5: Últimos 7 días
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F)); // Col 6: Mes actual
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F)); // Col 7: Año actual
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F)); // Col 8: Todo el historial
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));  // Col 9: Espaciador flexible
            this.tlpBarraFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F)); // Col 10: Exportar PNG

            this.tlpBarraFiltros.RowCount = 2;
            this.tlpBarraFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBarraFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.tlpBarraFiltros.Controls.Add(this.lblTipoInforme, 0, 0);
            this.tlpBarraFiltros.Controls.Add(this.cmbTipoInforme, 1, 0);
            this.tlpBarraFiltros.SetColumnSpan(this.cmbTipoInforme, 4);
            this.tlpBarraFiltros.Controls.Add(this.btnExportarPng, 10, 0);

            this.tlpBarraFiltros.Controls.Add(this.lblDesde, 0, 1);
            this.tlpBarraFiltros.Controls.Add(this.dtpDesde, 1, 1);
            this.tlpBarraFiltros.Controls.Add(this.lblHasta, 2, 1);
            this.tlpBarraFiltros.Controls.Add(this.dtpHasta, 3, 1);
            this.tlpBarraFiltros.Controls.Add(this.btnHoy, 4, 1);
            this.tlpBarraFiltros.Controls.Add(this.btnSemana, 5, 1);
            this.tlpBarraFiltros.Controls.Add(this.btnMesActual, 6, 1);
            this.tlpBarraFiltros.Controls.Add(this.btnAnioActual, 7, 1);
            this.tlpBarraFiltros.Controls.Add(this.btnTodo, 8, 1);

            this.tlpBarraFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBarraFiltros.Location = new System.Drawing.Point(12, 6);
            this.tlpBarraFiltros.Name = "tlpBarraFiltros";
            this.tlpBarraFiltros.Size = new System.Drawing.Size(1246, 90);
            this.tlpBarraFiltros.TabIndex = 0;

            // 
            // lblTipoInforme
            // 
            this.lblTipoInforme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTipoInforme.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTipoInforme.Location = new System.Drawing.Point(0, 0);
            this.lblTipoInforme.Margin = new System.Windows.Forms.Padding(0);
            this.lblTipoInforme.Name = "lblTipoInforme";
            this.lblTipoInforme.Size = new System.Drawing.Size(145, 45);
            this.lblTipoInforme.TabIndex = 0;
            this.lblTipoInforme.Text = "Informe Estadístico:";
            this.lblTipoInforme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // cmbTipoInforme
            // 
            this.cmbTipoInforme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTipoInforme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbTipoInforme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoInforme.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbTipoInforme.FormattingEnabled = true;
            this.cmbTipoInforme.Location = new System.Drawing.Point(147, 8);
            this.cmbTipoInforme.Margin = new System.Windows.Forms.Padding(2, 3, 8, 3);
            this.cmbTipoInforme.Name = "cmbTipoInforme";
            this.cmbTipoInforme.Size = new System.Drawing.Size(386, 29);
            this.cmbTipoInforme.TabIndex = 1;
            this.cmbTipoInforme.SelectedIndexChanged += new System.EventHandler(this.cmbTipoInforme_SelectedIndexChanged);

            // 
            // btnExportarPng
            // 
            this.btnExportarPng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarPng.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportarPng.FlatAppearance.BorderSize = 0;
            this.btnExportarPng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarPng.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarPng.Location = new System.Drawing.Point(1103, 5);
            this.btnExportarPng.Margin = new System.Windows.Forms.Padding(2, 5, 0, 5);
            this.btnExportarPng.Name = "btnExportarPng";
            this.btnExportarPng.Size = new System.Drawing.Size(143, 35);
            this.btnExportarPng.TabIndex = 11;
            this.btnExportarPng.Tag = "Exito";
            this.btnExportarPng.Text = "Exportar PNG";
            this.btnExportarPng.Click += new System.EventHandler(this.btnExportarPng_Click);

            // 
            // lblDesde
            // 
            this.lblDesde.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDesde.Location = new System.Drawing.Point(0, 45);
            this.lblDesde.Margin = new System.Windows.Forms.Padding(0);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(145, 45);
            this.lblDesde.TabIndex = 2;
            this.lblDesde.Text = "Rango — Desde:";
            this.lblDesde.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dtpDesde
            // 
            this.dtpDesde.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(147, 53);
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(2, 3, 8, 3);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(122, 29);
            this.dtpDesde.TabIndex = 3;
            this.dtpDesde.ValueChanged += new System.EventHandler(this.dtpDesde_ValueChanged);

            // 
            // lblHasta
            // 
            this.lblHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHasta.Location = new System.Drawing.Point(277, 45);
            this.lblHasta.Margin = new System.Windows.Forms.Padding(0);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(58, 45);
            this.lblHasta.TabIndex = 4;
            this.lblHasta.Text = "Hasta:";
            this.lblHasta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // dtpHasta
            // 
            this.dtpHasta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(337, 53);
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(2, 3, 12, 3);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(118, 29);
            this.dtpHasta.TabIndex = 5;
            this.dtpHasta.ValueChanged += new System.EventHandler(this.dtpHasta_ValueChanged);

            // 
            // btnHoy
            // 
            this.btnHoy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHoy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHoy.FlatAppearance.BorderSize = 0;
            this.btnHoy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHoy.Location = new System.Drawing.Point(470, 50);
            this.btnHoy.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnHoy.Name = "btnHoy";
            this.btnHoy.Size = new System.Drawing.Size(68, 35);
            this.btnHoy.TabIndex = 6;
            this.btnHoy.Tag = "Secundario";
            this.btnHoy.Text = "Hoy";
            this.btnHoy.Click += new System.EventHandler(this.btnHoy_Click);

            // 
            // btnSemana
            // 
            this.btnSemana.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSemana.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSemana.FlatAppearance.BorderSize = 0;
            this.btnSemana.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSemana.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSemana.Location = new System.Drawing.Point(544, 50);
            this.btnSemana.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnSemana.Name = "btnSemana";
            this.btnSemana.Size = new System.Drawing.Size(118, 35);
            this.btnSemana.TabIndex = 7;
            this.btnSemana.Tag = "Secundario";
            this.btnSemana.Text = "Últimos 7 días";
            this.btnSemana.Click += new System.EventHandler(this.btnSemana_Click);

            // 
            // btnMesActual
            // 
            this.btnMesActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMesActual.FlatAppearance.BorderSize = 0;
            this.btnMesActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesActual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMesActual.Location = new System.Drawing.Point(668, 50);
            this.btnMesActual.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnMesActual.Name = "btnMesActual";
            this.btnMesActual.Size = new System.Drawing.Size(102, 35);
            this.btnMesActual.TabIndex = 8;
            this.btnMesActual.Tag = "Primario";
            this.btnMesActual.Text = "Mes actual";
            this.btnMesActual.Click += new System.EventHandler(this.btnMesActual_Click);

            // 
            // btnAnioActual
            // 
            this.btnAnioActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnioActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAnioActual.FlatAppearance.BorderSize = 0;
            this.btnAnioActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnioActual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAnioActual.Location = new System.Drawing.Point(776, 50);
            this.btnAnioActual.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnAnioActual.Name = "btnAnioActual";
            this.btnAnioActual.Size = new System.Drawing.Size(102, 35);
            this.btnAnioActual.TabIndex = 9;
            this.btnAnioActual.Tag = "Secundario";
            this.btnAnioActual.Text = "Año actual";
            this.btnAnioActual.Click += new System.EventHandler(this.btnAnioActual_Click);

            // 
            // btnTodo
            // 
            this.btnTodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTodo.FlatAppearance.BorderSize = 0;
            this.btnTodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTodo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTodo.Location = new System.Drawing.Point(884, 50);
            this.btnTodo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnTodo.Name = "btnTodo";
            this.btnTodo.Size = new System.Drawing.Size(132, 35);
            this.btnTodo.TabIndex = 10;
            this.btnTodo.Tag = "Secundario";
            this.btnTodo.Text = "Todo el historial";
            this.btnTodo.Click += new System.EventHandler(this.btnTodo_Click);

            // 
            // tlpKpis
            // 
            this.tlpKpis.ColumnCount = 4;
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.Controls.Add(this.pnlKpi1, 0, 0);
            this.tlpKpis.Controls.Add(this.pnlKpi2, 1, 0);
            this.tlpKpis.Controls.Add(this.pnlKpi3, 2, 0);
            this.tlpKpis.Controls.Add(this.pnlKpi4, 3, 0);
            this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpis.Location = new System.Drawing.Point(14, 126);
            this.tlpKpis.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpKpis.Name = "tlpKpis";
            this.tlpKpis.RowCount = 1;
            this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpis.Size = new System.Drawing.Size(1272, 76);
            this.tlpKpis.TabIndex = 1;

            ConfigurarPanelKpi(this.pnlKpi1, this.lblKpi1Titulo, this.lblKpi1Valor, new System.Windows.Forms.Padding(0, 0, 6, 0));
            ConfigurarPanelKpi(this.pnlKpi2, this.lblKpi2Titulo, this.lblKpi2Valor, new System.Windows.Forms.Padding(4, 0, 4, 0));
            ConfigurarPanelKpi(this.pnlKpi3, this.lblKpi3Titulo, this.lblKpi3Valor, new System.Windows.Forms.Padding(4, 0, 4, 0));
            ConfigurarPanelKpi(this.pnlKpi4, this.lblKpi4Titulo, this.lblKpi4Valor, new System.Windows.Forms.Padding(6, 0, 0, 0));

            // 
            // tlpGraficos
            // 
            this.tlpGraficos.ColumnCount = 2;
            this.tlpGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpGraficos.Controls.Add(this.pnlGraficoIzq, 0, 0);
            this.tlpGraficos.Controls.Add(this.pnlGraficoDer, 1, 0);
            this.tlpGraficos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGraficos.Location = new System.Drawing.Point(14, 212);
            this.tlpGraficos.Margin = new System.Windows.Forms.Padding(0);
            this.tlpGraficos.Name = "tlpGraficos";
            this.tlpGraficos.RowCount = 1;
            this.tlpGraficos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGraficos.Size = new System.Drawing.Size(1272, 494);
            this.tlpGraficos.TabIndex = 2;

            // 
            // pnlGraficoIzq & chartPrincipal
            // 
            this.pnlGraficoIzq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGraficoIzq.Controls.Add(this.chartPrincipal);
            this.pnlGraficoIzq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGraficoIzq.Location = new System.Drawing.Point(0, 0);
            this.pnlGraficoIzq.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlGraficoIzq.Name = "pnlGraficoIzq";
            this.pnlGraficoIzq.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGraficoIzq.Size = new System.Drawing.Size(706, 494);
            this.pnlGraficoIzq.TabIndex = 0;
            this.pnlGraficoIzq.Tag = "FondoSecundario";

            chartArea1.Name = "MainArea";
            this.chartPrincipal.ChartAreas.Add(chartArea1);
            this.chartPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend1.Name = "MainLegend";
            this.chartPrincipal.Legends.Add(legend1);
            this.chartPrincipal.Location = new System.Drawing.Point(12, 12);
            this.chartPrincipal.Name = "chartPrincipal";
            this.chartPrincipal.Size = new System.Drawing.Size(680, 468);
            this.chartPrincipal.TabIndex = 0;
            title1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            title1.Name = "MainTitle";
            title1.Text = "Gráfico Principal";
            this.chartPrincipal.Titles.Add(title1);

            // 
            // pnlGraficoDer & chartSecundario
            // 
            this.pnlGraficoDer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGraficoDer.Controls.Add(this.chartSecundario);
            this.pnlGraficoDer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGraficoDer.Location = new System.Drawing.Point(718, 0);
            this.pnlGraficoDer.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlGraficoDer.Name = "pnlGraficoDer";
            this.pnlGraficoDer.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGraficoDer.Size = new System.Drawing.Size(554, 494);
            this.pnlGraficoDer.TabIndex = 1;
            this.pnlGraficoDer.Tag = "FondoSecundario";

            chartArea2.Name = "SecArea";
            this.chartSecundario.ChartAreas.Add(chartArea2);
            this.chartSecundario.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend2.Name = "SecLegend";
            this.chartSecundario.Legends.Add(legend2);
            this.chartSecundario.Location = new System.Drawing.Point(12, 12);
            this.chartSecundario.Name = "chartSecundario";
            this.chartSecundario.Size = new System.Drawing.Size(528, 468);
            this.chartSecundario.TabIndex = 0;
            title2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            title2.Name = "SecTitle";
            title2.Text = "Distribución Estadística";
            this.chartSecundario.Titles.Add(title2);

            // 
            // FrmInformesCaja
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1300, 720);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmInformesCaja";
            this.Text = "Informes Estadísticos de Caja";

            this.tlpPrincipal.ResumeLayout(false);
            this.pnlFiltros.ResumeLayout(false);
            this.tlpBarraFiltros.ResumeLayout(false);
            this.tlpKpis.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi4.ResumeLayout(false);
            this.tlpGraficos.ResumeLayout(false);
            this.pnlGraficoIzq.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPrincipal)).EndInit();
            this.pnlGraficoDer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSecundario)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigurarPanelKpi(System.Windows.Forms.Panel pnl, System.Windows.Forms.Label lblTitulo, System.Windows.Forms.Label lblValor, System.Windows.Forms.Padding margin)
        {
            pnl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnl.Controls.Add(lblValor);
            pnl.Controls.Add(lblTitulo);
            pnl.Dock = System.Windows.Forms.DockStyle.Fill;
            pnl.Margin = margin;
            pnl.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            pnl.Tag = "FondoSecundario";

            lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTitulo.Height = 20;
            lblTitulo.Text = "Indicador";
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            lblValor.Dock = System.Windows.Forms.DockStyle.Fill;
            lblValor.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            lblValor.Text = "$ 0";
            lblValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.TableLayoutPanel tlpBarraFiltros;
        private System.Windows.Forms.Label lblTipoInforme;
        private System.Windows.Forms.ComboBox cmbTipoInforme;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnHoy;
        private System.Windows.Forms.Button btnSemana;
        private System.Windows.Forms.Button btnMesActual;
        private System.Windows.Forms.Button btnAnioActual;
        private System.Windows.Forms.Button btnTodo;
        private System.Windows.Forms.Button btnExportarPng;
        private System.Windows.Forms.TableLayoutPanel tlpKpis;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpi1Titulo;
        private System.Windows.Forms.Label lblKpi1Valor;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpi2Titulo;
        private System.Windows.Forms.Label lblKpi2Valor;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpi3Titulo;
        private System.Windows.Forms.Label lblKpi3Valor;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpi4Titulo;
        private System.Windows.Forms.Label lblKpi4Valor;
        private System.Windows.Forms.TableLayoutPanel tlpGraficos;
        private System.Windows.Forms.Panel pnlGraficoIzq;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPrincipal;
        private System.Windows.Forms.Panel pnlGraficoDer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSecundario;
    }
}