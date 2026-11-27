namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmMembresias
    {
        private System.ComponentModel.IContainer components = null;

        // Columnas del DataGridView predefinidas
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodMembresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodTipoMembresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdSocio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDniSocio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombreCompleto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipoMembresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidadDias;

        // Controles del Selector de Fechas
        private System.Windows.Forms.TableLayoutPanel tlpFechasModal;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Button btnDiaInicioAnt;
        private System.Windows.Forms.Label lblDiaInicio;
        private System.Windows.Forms.Button btnDiaInicioSig;
        private System.Windows.Forms.Label lblDe1;
        private System.Windows.Forms.Button btnMesInicioAnt;
        private System.Windows.Forms.Label lblMesInicio;
        private System.Windows.Forms.Button btnMesInicioSig;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblDiaFin;
        private System.Windows.Forms.Label lblDe2;
        private System.Windows.Forms.Label lblMesFin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cod_membresia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cod_tipo_membresia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_socio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dni_socio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre_completo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_inicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tipo_membresia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cantidad_dias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTipoFiltro = new System.Windows.Forms.Label();
            this.cboFiltro = new System.Windows.Forms.ComboBox();
            this.lblDniMembresia = new System.Windows.Forms.Label();
            this.txtDniMembresia = new System.Windows.Forms.MaskedTextBox();
            this.lblTipoMembresia = new System.Windows.Forms.Label();
            this.cbTipoMembresia = new System.Windows.Forms.ComboBox();
            this.lblMedioPago = new System.Windows.Forms.Label();
            this.cbMedioPago = new System.Windows.Forms.ComboBox();
            this.txtCodMembresia = new System.Windows.Forms.TextBox();
            this.tlpFechasModal = new System.Windows.Forms.TableLayoutPanel();
            this.lblDesde = new System.Windows.Forms.Label();
            this.btnDiaInicioAnt = new System.Windows.Forms.Button();
            this.lblDiaInicio = new System.Windows.Forms.Label();
            this.btnDiaInicioSig = new System.Windows.Forms.Button();
            this.lblDe1 = new System.Windows.Forms.Label();
            this.btnMesInicioAnt = new System.Windows.Forms.Button();
            this.lblMesInicio = new System.Windows.Forms.Label();
            this.btnMesInicioSig = new System.Windows.Forms.Button();
            this.lblHasta = new System.Windows.Forms.Label();
            this.lblDiaFin = new System.Windows.Forms.Label();
            this.lblDe2 = new System.Windows.Forms.Label();
            this.lblMesFin = new System.Windows.Forms.Label();
            this.tlpControlesModal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFormulario.SuspendLayout();
            this.pnlModalHeader.SuspendLayout();
            this.pnlModalContenido.SuspendLayout();
            this.pnlModalFooter.SuspendLayout();
            this.pnlOverlay.SuspendLayout();
            this.tlpFechasModal.SuspendLayout();
            this.tlpControlesModal.SuspendLayout(); // NUEVO
            this.SuspendLayout();

            this.dgvGrilla.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvGrilla_CellFormatting);
            this.cboFiltro.SelectedIndexChanged += new System.EventHandler(this.cboFiltro_SelectedIndexChanged);
            this.txtDniMembresia.Enter += new System.EventHandler(this.txtDniMembresia_Enter);
            this.txtDniMembresia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDniMembresia_KeyPress);
            this.txtDniMembresia.Click += new System.EventHandler(this.txtDniMembresia_Click);
            this.cbTipoMembresia.SelectedIndexChanged += new System.EventHandler(this.CbTipoMembresia_SelectedIndexChanged);

            // 🌟 REGLA 2: Botón Renovar aprovechando el btnEspecial base
            this.btnEspecial.Text = "🔄 RENOVAR";
            this.btnEspecial.Tag = "Renovar"; // El TemaManager sabrá pintarlo
            this.btnEspecial.Click += new System.EventHandler(this.BtnRenovar_Click);
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Text = "📅 MEMBRESÍAS";
            // 🌟 AGREGAR COLUMNAS A LA GRILLA
            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cod_membresia,
            this.cod_tipo_membresia,
            this.id_socio,
            this.dni_socio,
            this.nombre_completo,
            this.fecha_inicio,
            this.fecha_fin,
            this.tipo_membresia,
            this.cantidad_dias});
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.Location = new System.Drawing.Point(389, 119);
            this.pnlFormulario.Size = new System.Drawing.Size(776, 555);
            // 
            // pnlModalHeader
            // 
            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.tlpControlesModal);
            this.pnlModalContenido.Size = new System.Drawing.Size(774, 411);
            //
            // tlpControlesModal
            //
            this.tlpControlesModal.ColumnCount = 2;
            this.tlpControlesModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpControlesModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpControlesModal.Controls.Add(this.lblDniMembresia, 0, 0);
            this.tlpControlesModal.Controls.Add(this.txtDniMembresia, 0, 1);
            this.tlpControlesModal.Controls.Add(this.lblTipoMembresia, 1, 0);
            this.tlpControlesModal.Controls.Add(this.cbTipoMembresia, 1, 1);
            this.tlpControlesModal.Controls.Add(this.tlpFechasModal, 0, 2);
            this.tlpControlesModal.Controls.Add(this.lblMedioPago, 0, 3);
            this.tlpControlesModal.Controls.Add(this.cbMedioPago, 0, 4);
            this.tlpControlesModal.Controls.Add(this.txtCodMembresia, 1, 4); // Oculto
            this.tlpControlesModal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpControlesModal.Location = new System.Drawing.Point(20, 18);
            this.tlpControlesModal.Name = "tlpControlesModal";
            this.tlpControlesModal.RowCount = 6;
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F)); // Fila para fechas
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpControlesModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F)); // Espacio restante
            this.tlpControlesModal.Size = new System.Drawing.Size(734, 375);
            this.tlpControlesModal.TabIndex = 0;
            // Para que las fechas ocupen las dos columnas:
            this.tlpControlesModal.SetColumnSpan(this.tlpFechasModal, 2);
            // 
            // pnlModalFooter
            // 
            this.pnlModalFooter.Location = new System.Drawing.Point(0, 479);
            this.pnlModalFooter.Size = new System.Drawing.Size(774, 74);
            // 
            // btnGuardarModal
            // 
            this.btnGuardarModal.Location = new System.Drawing.Point(403, 15);
            // 
            // btnCancelarModal
            // 
            this.btnCancelarModal.Location = new System.Drawing.Point(603, 15);
            // 
            // cod_membresia
            // 
            this.cod_membresia.DataPropertyName = "cod_membresia";
            this.cod_membresia.HeaderText = "ID";
            this.cod_membresia.MinimumWidth = 6;
            this.cod_membresia.Name = "cod_membresia";
            this.cod_membresia.ReadOnly = true;
            this.cod_membresia.Width = 125;
            // 
            // cod_tipo_membresia
            // 
            this.cod_tipo_membresia.DataPropertyName = "cod_tipo_membresia";
            this.cod_tipo_membresia.MinimumWidth = 6;
            this.cod_tipo_membresia.Name = "cod_tipo_membresia";
            this.cod_tipo_membresia.ReadOnly = true;
            this.cod_tipo_membresia.Visible = false;
            this.cod_tipo_membresia.Width = 125;
            // 
            // id_socio
            // 
            this.id_socio.DataPropertyName = "id_socio";
            this.id_socio.MinimumWidth = 6;
            this.id_socio.Name = "id_socio";
            this.id_socio.ReadOnly = true;
            this.id_socio.Visible = false;
            this.id_socio.Width = 125;
            // 
            // dni_socio
            // 
            this.dni_socio.DataPropertyName = "dni_socio";
            this.dni_socio.HeaderText = "DNI";
            this.dni_socio.MinimumWidth = 6;
            this.dni_socio.Name = "dni_socio";
            this.dni_socio.ReadOnly = true;
            this.dni_socio.Width = 125;
            // 
            // nombre_completo
            // 
            this.nombre_completo.DataPropertyName = "nombre_completo";
            this.nombre_completo.HeaderText = "Socio";
            this.nombre_completo.MinimumWidth = 6;
            this.nombre_completo.Name = "nombre_completo";
            this.nombre_completo.ReadOnly = true;
            this.nombre_completo.Width = 125;
            // 
            // fecha_inicio
            // 
            this.fecha_inicio.DataPropertyName = "fecha_inicio";
            this.fecha_inicio.HeaderText = "Inicio";
            this.fecha_inicio.MinimumWidth = 6;
            this.fecha_inicio.Name = "fecha_inicio";
            this.fecha_inicio.ReadOnly = true;
            this.fecha_inicio.Width = 125;
            // 
            // fecha_fin
            // 
            this.fecha_fin.DataPropertyName = "fecha_fin";
            this.fecha_fin.HeaderText = "Vencimiento";
            this.fecha_fin.MinimumWidth = 6;
            this.fecha_fin.Name = "fecha_fin";
            this.fecha_fin.ReadOnly = true;
            this.fecha_fin.Width = 125;
            // 
            // tipo_membresia
            // 
            this.tipo_membresia.DataPropertyName = "tipo_membresia";
            this.tipo_membresia.HeaderText = "Tipo";
            this.tipo_membresia.MinimumWidth = 6;
            this.tipo_membresia.Name = "tipo_membresia";
            this.tipo_membresia.ReadOnly = true;
            this.tipo_membresia.Width = 125;
            // 
            // cantidad_dias
            // 
            this.cantidad_dias.DataPropertyName = "cantidad_dias";
            this.cantidad_dias.HeaderText = "Días restantes";
            this.cantidad_dias.MinimumWidth = 6;
            this.cantidad_dias.Name = "cantidad_dias";
            this.cantidad_dias.ReadOnly = true;
            this.cantidad_dias.Width = 125;
            // 
            // lblTipoFiltro
            // 
            this.lblTipoFiltro.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTipoFiltro.AutoSize = true;
            this.lblTipoFiltro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoFiltro.Location = new System.Drawing.Point(32, 113);
            this.lblTipoFiltro.Margin = new System.Windows.Forms.Padding(3, 8, 10, 8);
            this.lblTipoFiltro.Name = "lblTipoFiltro";
            this.lblTipoFiltro.Size = new System.Drawing.Size(91, 40);
            this.lblTipoFiltro.TabIndex = 3;
            this.lblTipoFiltro.Text = "🏷️ Tipo de Membresía:";
            // 
            // cboFiltro
            // 
            this.cboFiltro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboFiltro.Location = new System.Drawing.Point(136, 119);
            this.cboFiltro.Margin = new System.Windows.Forms.Padding(3, 5, 15, 5);
            this.cboFiltro.Name = "cboFiltro";
            this.cboFiltro.Size = new System.Drawing.Size(127, 28);
            this.cboFiltro.TabIndex = 4;
            this.cboFiltro.SelectedIndexChanged += new System.EventHandler(this.cboFiltro_SelectedIndexChanged);
            // 
            // lblDniMembresia
            // 
            this.lblDniMembresia.AutoSize = true;
            this.lblDniMembresia.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDniMembresia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDniMembresia.Location = new System.Drawing.Point(3, 10);
            this.lblDniMembresia.Name = "lblDniMembresia";
            this.lblDniMembresia.Size = new System.Drawing.Size(361, 20);
            this.lblDniMembresia.TabIndex = 0;
            this.lblDniMembresia.Text = "🪪 DNI Socio:";
            // 
            // txtDniMembresia
            // 
            this.txtDniMembresia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDniMembresia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtDniMembresia.Location = new System.Drawing.Point(3, 40);
            this.txtDniMembresia.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.txtDniMembresia.Mask = " 00.000.000";
            this.txtDniMembresia.Name = "txtDniMembresia";
            this.txtDniMembresia.Size = new System.Drawing.Size(344, 30);
            this.txtDniMembresia.TabIndex = 1;
            this.txtDniMembresia.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.txtDniMembresia.Click += new System.EventHandler(this.txtDniMembresia_Click);
            this.txtDniMembresia.Enter += new System.EventHandler(this.txtDniMembresia_Enter);
            this.txtDniMembresia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDniMembresia_KeyPress);
            // 
            // lblTipoMembresia
            // 
            this.lblTipoMembresia.AutoSize = true;
            this.lblTipoMembresia.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTipoMembresia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoMembresia.Location = new System.Drawing.Point(370, 10);
            this.lblTipoMembresia.Name = "lblTipoMembresia";
            this.lblTipoMembresia.Size = new System.Drawing.Size(361, 20);
            this.lblTipoMembresia.TabIndex = 2;
            this.lblTipoMembresia.Text = "🏷️ Tipo:";
            // 
            // cbTipoMembresia
            // 
            this.cbTipoMembresia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbTipoMembresia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipoMembresia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTipoMembresia.Location = new System.Drawing.Point(370, 39);
            this.cbTipoMembresia.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.cbTipoMembresia.Name = "cbTipoMembresia";
            this.cbTipoMembresia.Size = new System.Drawing.Size(344, 31);
            this.cbTipoMembresia.TabIndex = 3;
            this.cbTipoMembresia.SelectedIndexChanged += new System.EventHandler(this.CbTipoMembresia_SelectedIndexChanged);
            // 
            // lblMedioPago
            // 
            this.lblMedioPago.AutoSize = true;
            this.lblMedioPago.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMedioPago.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMedioPago.Location = new System.Drawing.Point(3, 190);
            this.lblMedioPago.Name = "lblMedioPago";
            this.lblMedioPago.Size = new System.Drawing.Size(361, 20);
            this.lblMedioPago.TabIndex = 4;
            this.lblMedioPago.Text = "💳 Pago con:";
            // 
            // cbMedioPago
            // 
            this.cbMedioPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbMedioPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMedioPago.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbMedioPago.Items.AddRange(new object[] {
            "Efectivo",
            "Transferencia"});
            this.cbMedioPago.Location = new System.Drawing.Point(3, 219);
            this.cbMedioPago.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            this.cbMedioPago.Name = "cbMedioPago";
            this.cbMedioPago.Size = new System.Drawing.Size(344, 31);
            this.cbMedioPago.TabIndex = 5;
            // 
            // txtCodMembresia
            // 
            this.txtCodMembresia.Location = new System.Drawing.Point(0, 0);
            this.txtCodMembresia.Name = "txtCodMembresia";
            this.txtCodMembresia.Size = new System.Drawing.Size(132, 22);
            this.txtCodMembresia.TabIndex = 8;
            this.txtCodMembresia.Visible = false;
            // 
            // tlpFechasModal
            // 
            this.tlpFechasModal.BackColor = System.Drawing.Color.Transparent;
            this.tlpFechasModal.ColumnCount = 9; // 🌟 9 Columnas para incluir el espacio comodín
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));  // 0: Desde/Hasta
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));  // 1: < Día
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));  // 2: Día
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));  // 3: > Día
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));  // 4: "de"
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));  // 5: < Mes
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F)); // 6: Mes
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));  // 7: > Mes (Fijo)
            this.tlpFechasModal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F)); // 🌟 8: COMODÍN (Absorbe todo el sobrante)

            // Fila 0: Desde
            this.tlpFechasModal.Controls.Add(this.lblDesde, 0, 0);
            this.tlpFechasModal.Controls.Add(this.btnDiaInicioAnt, 1, 0);
            this.tlpFechasModal.Controls.Add(this.lblDiaInicio, 2, 0);
            this.tlpFechasModal.Controls.Add(this.btnDiaInicioSig, 3, 0);
            this.tlpFechasModal.Controls.Add(this.lblDe1, 4, 0);
            this.tlpFechasModal.Controls.Add(this.btnMesInicioAnt, 5, 0);
            this.tlpFechasModal.Controls.Add(this.lblMesInicio, 6, 0);
            this.tlpFechasModal.Controls.Add(this.btnMesInicioSig, 7, 0);

            // Fila 1: Hasta
            this.tlpFechasModal.Controls.Add(this.lblHasta, 0, 1);
            this.tlpFechasModal.Controls.Add(this.lblDiaFin, 2, 1);
            this.tlpFechasModal.Controls.Add(this.lblDe2, 4, 1);
            this.tlpFechasModal.Controls.Add(this.lblMesFin, 6, 1);

            this.tlpFechasModal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFechasModal.Location = new System.Drawing.Point(3, 83);
            this.tlpFechasModal.Name = "tlpFechasModal";
            this.tlpFechasModal.RowCount = 2;
            this.tlpFechasModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFechasModal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpFechasModal.Size = new System.Drawing.Size(728, 94);
            this.tlpFechasModal.TabIndex = 6;
            // 
            // lblDesde
            // 
            this.lblDesde.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDesde.Location = new System.Drawing.Point(0, 0);
            this.lblDesde.Margin = new System.Windows.Forms.Padding(0);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(60, 47);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde:";
            this.lblDesde.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDiaInicioAnt
            // 
            this.btnDiaInicioAnt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDiaInicioAnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDiaInicioAnt.FlatAppearance.BorderSize = 0;
            this.btnDiaInicioAnt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiaInicioAnt.Location = new System.Drawing.Point(71, 1);
            this.btnDiaInicioAnt.Margin = new System.Windows.Forms.Padding(1);
            this.btnDiaInicioAnt.Name = "btnDiaInicioAnt";
            this.btnDiaInicioAnt.Size = new System.Drawing.Size(28, 40);
            this.btnDiaInicioAnt.TabIndex = 1;
            this.btnDiaInicioAnt.Tag = "Navegacion";
            this.btnDiaInicioAnt.Text = "◀";
            this.btnDiaInicioAnt.UseVisualStyleBackColor = true;
            this.btnDiaInicioAnt.Click += new System.EventHandler(this.BtnFecha_Click);
            // 
            // lblDiaInicio
            // 
            this.lblDiaInicio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDiaInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDiaInicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiaInicio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiaInicio.Location = new System.Drawing.Point(103, 2);
            this.lblDiaInicio.Margin = new System.Windows.Forms.Padding(2);
            this.lblDiaInicio.Name = "lblDiaInicio";
            this.lblDiaInicio.Size = new System.Drawing.Size(36, 38);
            this.lblDiaInicio.TabIndex = 2;
            this.lblDiaInicio.Tag = "FondoElemento"; // 🌟 Aplicado FondoElemento
            this.lblDiaInicio.Text = "15";
            this.lblDiaInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDiaInicioSig
            // 
            this.btnDiaInicioSig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDiaInicioSig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDiaInicioSig.FlatAppearance.BorderSize = 0;
            this.btnDiaInicioSig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiaInicioSig.Location = new System.Drawing.Point(142, 1);
            this.btnDiaInicioSig.Margin = new System.Windows.Forms.Padding(1);
            this.btnDiaInicioSig.Name = "btnDiaInicioSig";
            this.btnDiaInicioSig.Size = new System.Drawing.Size(28, 40);
            this.btnDiaInicioSig.TabIndex = 3;
            this.btnDiaInicioSig.Tag = "Navegacion";
            this.btnDiaInicioSig.Text = "▶";
            this.btnDiaInicioSig.UseVisualStyleBackColor = true;
            this.btnDiaInicioSig.Click += new System.EventHandler(this.BtnFecha_Click);
            // 
            // lblDe1
            // 
            this.lblDe1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDe1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDe1.Location = new System.Drawing.Point(174, 0);
            this.lblDe1.Name = "lblDe1";
            this.lblDe1.Size = new System.Drawing.Size(45, 42);
            this.lblDe1.TabIndex = 4;
            this.lblDe1.Text = "de";
            this.lblDe1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMesInicioAnt
            // 
            this.btnMesInicioAnt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesInicioAnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMesInicioAnt.FlatAppearance.BorderSize = 0;
            this.btnMesInicioAnt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesInicioAnt.Location = new System.Drawing.Point(220, 1);
            this.btnMesInicioAnt.Margin = new System.Windows.Forms.Padding(1);
            this.btnMesInicioAnt.Name = "btnMesInicioAnt";
            this.btnMesInicioAnt.Size = new System.Drawing.Size(28, 40);
            this.btnMesInicioAnt.TabIndex = 5;
            this.btnMesInicioAnt.Tag = "Navegacion";
            this.btnMesInicioAnt.Text = "◀";
            this.btnMesInicioAnt.UseVisualStyleBackColor = true;
            this.btnMesInicioAnt.Click += new System.EventHandler(this.BtnFecha_Click);
            // 
            // lblMesInicio
            // 
            this.lblMesInicio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMesInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMesInicio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMesInicio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMesInicio.Location = new System.Drawing.Point(252, 2);
            this.lblMesInicio.Margin = new System.Windows.Forms.Padding(2);
            this.lblMesInicio.Name = "lblMesInicio";
            this.lblMesInicio.Size = new System.Drawing.Size(106, 43);
            this.lblMesInicio.TabIndex = 6;
            this.lblMesInicio.Tag = "FondoElemento";
            this.lblMesInicio.Text = "Noviembre";
            this.lblMesInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMesInicio.AutoEllipsis = true; // 🌟 CORTA EL TEXTO SI ES LARGO
            // 
            // btnMesInicioSig
            // 
            this.btnMesInicioSig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesInicioSig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMesInicioSig.FlatAppearance.BorderSize = 0;
            this.btnMesInicioSig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesInicioSig.Location = new System.Drawing.Point(360, 1);
            this.btnMesInicioSig.Margin = new System.Windows.Forms.Padding(1);
            this.btnMesInicioSig.Name = "btnMesInicioSig";
            this.btnMesInicioSig.Size = new System.Drawing.Size(28, 40);
            this.btnMesInicioSig.TabIndex = 7;
            this.btnMesInicioSig.Tag = "Navegacion";
            this.btnMesInicioSig.Text = "▶";
            this.btnMesInicioSig.UseVisualStyleBackColor = true;
            this.btnMesInicioSig.Click += new System.EventHandler(this.BtnFecha_Click);
            // 
            // lblHasta
            // 
            this.lblHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHasta.Location = new System.Drawing.Point(0, 47);
            this.lblHasta.Margin = new System.Windows.Forms.Padding(0);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(60, 47);
            this.lblHasta.TabIndex = 8;
            this.lblHasta.Text = "Hasta:";
            this.lblHasta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiaFin
            // 
            this.lblDiaFin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDiaFin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiaFin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiaFin.Location = new System.Drawing.Point(92, 49);
            this.lblDiaFin.Margin = new System.Windows.Forms.Padding(2);
            this.lblDiaFin.Name = "lblDiaFin";
            this.lblDiaFin.Size = new System.Drawing.Size(41, 43);
            this.lblDiaFin.TabIndex = 10;
            this.lblDiaFin.Tag = "FondoElemento";
            this.lblDiaFin.Text = "15";
            this.lblDiaFin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDe2
            // 
            this.lblDe2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDe2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDe2.Location = new System.Drawing.Point(174, 42);
            this.lblDe2.Name = "lblDe2";
            this.lblDe2.Size = new System.Drawing.Size(45, 43);
            this.lblDe2.TabIndex = 12;
            this.lblDe2.Text = "de";
            this.lblDe2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMesFin
            // 
            this.lblMesFin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMesFin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMesFin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMesFin.Location = new System.Drawing.Point(237, 49);
            this.lblMesFin.Margin = new System.Windows.Forms.Padding(2);
            this.lblMesFin.Name = "lblMesFin";
            this.lblMesFin.Size = new System.Drawing.Size(106, 43);
            this.lblMesFin.TabIndex = 14;
            this.lblMesFin.Tag = "FondoElemento";
            this.lblMesFin.Text = "Diciembre";
            this.lblMesFin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMesFin.AutoEllipsis = true;
            // 
            // FrmMembresias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmMembresias";
            this.Text = "Gestión de Membresías";
            this.pnlFormulario.ResumeLayout(false);
            this.pnlModalHeader.ResumeLayout(false);
            this.pnlModalHeader.PerformLayout();
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.pnlModalFooter.ResumeLayout(false);
            this.pnlOverlay.ResumeLayout(false);
            this.tlpFechasModal.ResumeLayout(false);
            this.tlpControlesModal.ResumeLayout(false);
            this.tlpControlesModal.PerformLayout(); // NUEVO
            this.ResumeLayout(false);

        }
    
        private System.Windows.Forms.Label lblTipoFiltro;
        private System.Windows.Forms.ComboBox cboFiltro;
        private System.Windows.Forms.Label lblDniMembresia;
        private System.Windows.Forms.MaskedTextBox txtDniMembresia;
        private System.Windows.Forms.Label lblTipoMembresia;
        private System.Windows.Forms.ComboBox cbTipoMembresia;
        private System.Windows.Forms.Label lblMedioPago;
        private System.Windows.Forms.ComboBox cbMedioPago;
        private System.Windows.Forms.TextBox txtCodMembresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn dni_socio;
        private System.Windows.Forms.DataGridViewTextBoxColumn cod_membresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn cod_tipo_membresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_socio;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre_completo;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_inicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_fin;
        private System.Windows.Forms.DataGridViewTextBoxColumn tipo_membresia;
        private System.Windows.Forms.DataGridViewTextBoxColumn cantidad_dias;
        private System.Windows.Forms.TableLayoutPanel tlpControlesModal;
    }
}