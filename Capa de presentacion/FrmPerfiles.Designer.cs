namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmPerfiles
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

        // 🌟 Columnas
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerfil;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;

        protected System.Windows.Forms.MaskedTextBox txtDni;
        protected System.Windows.Forms.ComboBox cmbPrefijoPais;

        // 🌟 Controles de foto
        protected System.Windows.Forms.Label lblFoto;
        protected System.Windows.Forms.PictureBox picFoto;
        protected System.Windows.Forms.Button btnCargarFoto;

        // 🌟 Controles de seguridad para contraseña
        protected System.Windows.Forms.Button btnCambiarMiPass;
        protected System.Windows.Forms.Button btnVerPass;
        protected System.Windows.Forms.Label lblInfoSeguridadPass;
        protected System.Windows.Forms.Label lblEstadoCoincidenciaPass;
        protected System.Windows.Forms.Label lblContraseñaActual;
        protected System.Windows.Forms.TextBox txtContraseñaActual;
        protected System.Windows.Forms.Label lblConfirmarContraseña;
        protected System.Windows.Forms.TextBox txtConfirmarContraseña;

        private void InitializeComponent()
        {
            this.cmbPerfil = new System.Windows.Forms.ComboBox();
            this.cmbPrefijoPais = new System.Windows.Forms.ComboBox();
            this.txtDni = new System.Windows.Forms.MaskedTextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.dtpFechNacPerfil = new System.Windows.Forms.DateTimePicker();
            this.txtDomicilio = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtContraseñaActual = new System.Windows.Forms.TextBox();
            this.txtConfirmarContraseña = new System.Windows.Forms.TextBox();
            this.btnCambiarMiPass = new System.Windows.Forms.Button();
            this.btnVerPass = new System.Windows.Forms.Button();
            this.lblInfoSeguridadPass = new System.Windows.Forms.Label();
            this.lblEstadoCoincidenciaPass = new System.Windows.Forms.Label();
            this.lblContraseñaActual = new System.Windows.Forms.Label();
            this.lblConfirmarContraseña = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblDni = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblFechaNac = new System.Windows.Forms.Label();
            this.lblPerfil = new System.Windows.Forms.Label();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblFoto = new System.Windows.Forms.Label();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.btnCargarFoto = new System.Windows.Forms.Button();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerfil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFormulario.SuspendLayout();
            this.pnlModalHeader.SuspendLayout();
            this.pnlModalContenido.SuspendLayout();
            this.pnlModalFooter.SuspendLayout();
            this.pnlOverlay.SuspendLayout();
            this.pnlPaginacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.Size = new System.Drawing.Size(253, 55);
            this.lblTituloModulo.Text = "👤 GESTIÓN DE PERFILES";
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.Location = new System.Drawing.Point(114, 75);
            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.lblDni);
            this.pnlModalContenido.Controls.Add(this.txtDni);
            this.pnlModalContenido.Controls.Add(this.label10);
            this.pnlModalContenido.Controls.Add(this.lblNombre);
            this.pnlModalContenido.Controls.Add(this.txtNombre);
            this.pnlModalContenido.Controls.Add(this.lblApellido);
            this.pnlModalContenido.Controls.Add(this.txtApellido);
            this.pnlModalContenido.Controls.Add(this.lblTelefono);
            this.pnlModalContenido.Controls.Add(this.cmbPrefijoPais);
            this.pnlModalContenido.Controls.Add(this.txtTelefono);
            this.pnlModalContenido.Controls.Add(this.lblFechaNac);
            this.pnlModalContenido.Controls.Add(this.dtpFechNacPerfil);
            this.pnlModalContenido.Controls.Add(this.lblPerfil);
            this.pnlModalContenido.Controls.Add(this.cmbPerfil);
            this.pnlModalContenido.Controls.Add(this.lblDomicilio);
            this.pnlModalContenido.Controls.Add(this.txtDomicilio);
            this.pnlModalContenido.Controls.Add(this.lblEmail);
            this.pnlModalContenido.Controls.Add(this.txtEmail);
            this.pnlModalContenido.Controls.Add(this.btnCambiarMiPass);
            this.pnlModalContenido.Controls.Add(this.lblInfoSeguridadPass);
            this.pnlModalContenido.Controls.Add(this.lblContraseñaActual);
            this.pnlModalContenido.Controls.Add(this.txtContraseñaActual);
            this.pnlModalContenido.Controls.Add(this.lblContraseña);
            this.pnlModalContenido.Controls.Add(this.txtContraseña);
            this.pnlModalContenido.Controls.Add(this.btnVerPass);
            this.pnlModalContenido.Controls.Add(this.lblConfirmarContraseña);
            this.pnlModalContenido.Controls.Add(this.txtConfirmarContraseña);
            this.pnlModalContenido.Controls.Add(this.lblEstadoCoincidenciaPass);
            this.pnlModalContenido.Controls.Add(this.lblFoto);
            this.pnlModalContenido.Controls.Add(this.picFoto);
            this.pnlModalContenido.Controls.Add(this.btnCargarFoto);
            // 
            // pnlOverlay
            // 
            this.pnlOverlay.Size = new System.Drawing.Size(783, 600);
            // 
            // pnlPaginacion
            // 
            this.pnlPaginacion.Location = new System.Drawing.Point(0, 459);
            this.pnlPaginacion.Size = new System.Drawing.Size(505, 36);
            // 
            // cmbPerfil
            // 
            this.cmbPerfil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPerfil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPerfil.Location = new System.Drawing.Point(338, 102);
            this.cmbPerfil.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPerfil.Name = "cmbPerfil";
            this.cmbPerfil.Size = new System.Drawing.Size(136, 25);
            this.cmbPerfil.TabIndex = 12;
            // 
            // cmbPrefijoPais
            // 
            this.cmbPrefijoPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefijoPais.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPrefijoPais.Location = new System.Drawing.Point(15, 102);
            this.cmbPrefijoPais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPrefijoPais.Name = "cmbPrefijoPais";
            this.cmbPrefijoPais.Size = new System.Drawing.Size(73, 25);
            this.cmbPrefijoPais.TabIndex = 8;
            // 
            // txtDni
            // 
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDni.Location = new System.Drawing.Point(15, 37);
            this.txtDni.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(114, 25);
            this.txtDni.TabIndex = 1;
            this.txtDni.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.txtDni.Click += new System.EventHandler(this.TxtDni_Click);
            this.txtDni.Enter += new System.EventHandler(this.TxtDni_Enter);
            this.txtDni.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtDni_KeyPress);
            this.txtDni.Leave += new System.EventHandler(this.TxtDni_Leave);
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(142, 37);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(181, 25);
            this.txtNombre.TabIndex = 4;
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNombre_KeyPress);
            // 
            // txtApellido
            // 
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellido.Location = new System.Drawing.Point(338, 37);
            this.txtApellido.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(181, 25);
            this.txtApellido.TabIndex = 6;
            this.txtApellido.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtApellido_KeyPress);
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefono.Location = new System.Drawing.Point(90, 102);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTelefono.MaxLength = 13;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(91, 25);
            this.txtTelefono.TabIndex = 9;
            this.txtTelefono.Enter += new System.EventHandler(this.TxtTelefono_Enter);
            this.txtTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtTelefono_KeyPress);
            // 
            // dtpFechNacPerfil
            // 
            this.dtpFechNacPerfil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechNacPerfil.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechNacPerfil.Location = new System.Drawing.Point(189, 102);
            this.dtpFechNacPerfil.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpFechNacPerfil.Name = "dtpFechNacPerfil";
            this.dtpFechNacPerfil.Size = new System.Drawing.Size(140, 25);
            this.dtpFechNacPerfil.TabIndex = 10;
            // 
            // txtDomicilio
            // 
            this.txtDomicilio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDomicilio.Location = new System.Drawing.Point(15, 167);
            this.txtDomicilio.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDomicilio.Name = "txtDomicilio";
            this.txtDomicilio.Size = new System.Drawing.Size(241, 25);
            this.txtDomicilio.TabIndex = 15;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(270, 167);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(248, 25);
            this.txtEmail.TabIndex = 17;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContraseña.Location = new System.Drawing.Point(15, 228);
            this.txtContraseña.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(212, 25);
            this.txtContraseña.TabIndex = 23;
            this.txtContraseña.UseSystemPasswordChar = true;
            // 
            // txtContraseñaActual
            // 
            this.txtContraseñaActual.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContraseñaActual.Location = new System.Drawing.Point(15, 259);
            this.txtContraseñaActual.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtContraseñaActual.Name = "txtContraseñaActual";
            this.txtContraseñaActual.Size = new System.Drawing.Size(212, 25);
            this.txtContraseñaActual.TabIndex = 21;
            this.txtContraseñaActual.UseSystemPasswordChar = true;
            this.txtContraseñaActual.Visible = false;
            // 
            // txtConfirmarContraseña
            // 
            this.txtConfirmarContraseña.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmarContraseña.Location = new System.Drawing.Point(15, 280);
            this.txtConfirmarContraseña.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            this.txtConfirmarContraseña.Size = new System.Drawing.Size(241, 25);
            this.txtConfirmarContraseña.TabIndex = 26;
            this.txtConfirmarContraseña.UseSystemPasswordChar = true;
            // 
            // btnCambiarMiPass
            // 
            this.btnCambiarMiPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCambiarMiPass.FlatAppearance.BorderSize = 0;
            this.btnCambiarMiPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarMiPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCambiarMiPass.Location = new System.Drawing.Point(15, 207);
            this.btnCambiarMiPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCambiarMiPass.Name = "btnCambiarMiPass";
            this.btnCambiarMiPass.Size = new System.Drawing.Size(240, 28);
            this.btnCambiarMiPass.TabIndex = 18;
            this.btnCambiarMiPass.Tag = "Primario";
            this.btnCambiarMiPass.Text = "🔑 Cambiar mi contraseña";
            this.btnCambiarMiPass.UseVisualStyleBackColor = false;
            this.btnCambiarMiPass.Visible = false;
            this.btnCambiarMiPass.Click += new System.EventHandler(this.BtnCambiarMiPass_Click);
            // 
            // btnVerPass
            // 
            this.btnVerPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerPass.FlatAppearance.BorderSize = 0;
            this.btnVerPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnVerPass.Location = new System.Drawing.Point(230, 228);
            this.btnVerPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVerPass.Name = "btnVerPass";
            this.btnVerPass.Size = new System.Drawing.Size(26, 24);
            this.btnVerPass.TabIndex = 24;
            this.btnVerPass.Tag = "Secundario";
            this.btnVerPass.Text = "👁️";
            this.btnVerPass.UseVisualStyleBackColor = false;
            this.btnVerPass.Click += new System.EventHandler(this.BtnVerPass_Click);
            // 
            // lblInfoSeguridadPass
            // 
            this.lblInfoSeguridadPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblInfoSeguridadPass.Location = new System.Drawing.Point(15, 211);
            this.lblInfoSeguridadPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInfoSeguridadPass.Name = "lblInfoSeguridadPass";
            this.lblInfoSeguridadPass.Size = new System.Drawing.Size(240, 55);
            this.lblInfoSeguridadPass.TabIndex = 19;
            this.lblInfoSeguridadPass.Text = "🔒 Seguridad de acceso:";
            this.lblInfoSeguridadPass.Visible = false;
            // 
            // lblEstadoCoincidenciaPass
            // 
            this.lblEstadoCoincidenciaPass.AutoSize = true;
            this.lblEstadoCoincidenciaPass.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCoincidenciaPass.Location = new System.Drawing.Point(15, 307);
            this.lblEstadoCoincidenciaPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEstadoCoincidenciaPass.Name = "lblEstadoCoincidenciaPass";
            this.lblEstadoCoincidenciaPass.Size = new System.Drawing.Size(189, 15);
            this.lblEstadoCoincidenciaPass.TabIndex = 27;
            this.lblEstadoCoincidenciaPass.Text = "⚠️ Obligatorio: mín. 6 caracteres.";
            // 
            // lblContraseñaActual
            // 
            this.lblContraseñaActual.AutoSize = true;
            this.lblContraseñaActual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContraseñaActual.Location = new System.Drawing.Point(15, 240);
            this.lblContraseñaActual.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblContraseñaActual.Name = "lblContraseñaActual";
            this.lblContraseñaActual.Size = new System.Drawing.Size(145, 17);
            this.lblContraseñaActual.TabIndex = 20;
            this.lblContraseñaActual.Text = "🔒 Contraseña actual:";
            this.lblContraseñaActual.Visible = false;
            // 
            // lblConfirmarContraseña
            // 
            this.lblConfirmarContraseña.AutoSize = true;
            this.lblConfirmarContraseña.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmarContraseña.Location = new System.Drawing.Point(15, 260);
            this.lblConfirmarContraseña.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            this.lblConfirmarContraseña.Size = new System.Drawing.Size(168, 17);
            this.lblConfirmarContraseña.TabIndex = 25;
            this.lblConfirmarContraseña.Text = "✅ Confirmar contraseña:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.label10.ForeColor = System.Drawing.Color.Gray;
            this.label10.Location = new System.Drawing.Point(15, 61);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(184, 13);
            this.label10.TabIndex = 2;
            this.label10.Text = "Doc. sin puntos ni espacios (5-20 car.)";
            this.label10.Visible = false;
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDni.Location = new System.Drawing.Point(15, 16);
            this.lblDni.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(101, 17);
            this.lblDni.TabIndex = 0;
            this.lblDni.Text = "🪪 DNI / Doc.:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(142, 16);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(85, 17);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "👤 Nombre:";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblApellido.Location = new System.Drawing.Point(338, 16);
            this.lblApellido.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(64, 17);
            this.lblApellido.TabIndex = 5;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.Location = new System.Drawing.Point(15, 81);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(89, 17);
            this.lblTelefono.TabIndex = 7;
            this.lblTelefono.Text = "📞 Teléfono:";
            // 
            // lblFechaNac
            // 
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFechaNac.Location = new System.Drawing.Point(189, 81);
            this.lblFechaNac.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFechaNac.Name = "lblFechaNac";
            this.lblFechaNac.Size = new System.Drawing.Size(145, 17);
            this.lblFechaNac.TabIndex = 9;
            this.lblFechaNac.Text = "📅 Fecha Nacimiento:";
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPerfil.Location = new System.Drawing.Point(338, 81);
            this.lblPerfil.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(55, 17);
            this.lblPerfil.TabIndex = 11;
            this.lblPerfil.Text = "🛡️ Rol:";
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.AutoSize = true;
            this.lblDomicilio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDomicilio.Location = new System.Drawing.Point(15, 146);
            this.lblDomicilio.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(95, 17);
            this.lblDomicilio.TabIndex = 14;
            this.lblDomicilio.Text = "🏠 Domicilio:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(270, 146);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(74, 17);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "✉️ E-mail:";
            // 
            // lblContraseña
            // 
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContraseña.Location = new System.Drawing.Point(15, 207);
            this.lblContraseña.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(104, 17);
            this.lblContraseña.TabIndex = 22;
            this.lblContraseña.Text = "🔑 Contraseña:";
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFoto.Location = new System.Drawing.Point(270, 211);
            this.lblFoto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(183, 17);
            this.lblFoto.TabIndex = 28;
            this.lblFoto.Text = "📷 Fotografía (Obligatoria):";
            // 
            // picFoto
            // 
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(270, 232);
            this.picFoto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(76, 82);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 29;
            this.picFoto.TabStop = false;
            // 
            // btnCargarFoto
            // 
            this.btnCargarFoto.Location = new System.Drawing.Point(352, 232);
            this.btnCargarFoto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCargarFoto.Name = "btnCargarFoto";
            this.btnCargarFoto.Size = new System.Drawing.Size(90, 28);
            this.btnCargarFoto.TabIndex = 30;
            this.btnCargarFoto.Tag = "Primario";
            this.btnCargarFoto.Text = "Cargar Foto";
            this.btnCargarFoto.Click += new System.EventHandler(this.BtnCargarFoto_Click);
            // 
            // colDni
            // 
            this.colDni.DataPropertyName = "dni";
            this.colDni.HeaderText = "DNI / Doc.";
            this.colDni.MinimumWidth = 6;
            this.colDni.Name = "colDni";
            this.colDni.ReadOnly = true;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "nombre";
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.MinimumWidth = 6;
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colApellido
            // 
            this.colApellido.DataPropertyName = "apellido";
            this.colApellido.HeaderText = "Apellido";
            this.colApellido.MinimumWidth = 6;
            this.colApellido.Name = "colApellido";
            this.colApellido.ReadOnly = true;
            // 
            // colTelefono
            // 
            this.colTelefono.DataPropertyName = "telefono";
            this.colTelefono.HeaderText = "Teléfono";
            this.colTelefono.MinimumWidth = 6;
            this.colTelefono.Name = "colTelefono";
            this.colTelefono.ReadOnly = true;
            // 
            // colPerfil
            // 
            this.colPerfil.DataPropertyName = "perfil";
            this.colPerfil.HeaderText = "Rol";
            this.colPerfil.MinimumWidth = 6;
            this.colPerfil.Name = "colPerfil";
            this.colPerfil.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.DataPropertyName = "estado";
            this.colEstado.MinimumWidth = 6;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.Visible = false;
            // 
            // FrmPerfiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(783, 600);
            this.Name = "FrmPerfiles";
            this.Text = "Gestión de Perfiles";
            this.Disposed += new System.EventHandler(this.FrmPerfiles_Disposed);
            this.pnlFormulario.ResumeLayout(false);
            this.pnlModalHeader.ResumeLayout(false);
            this.pnlModalHeader.PerformLayout();
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.pnlModalFooter.ResumeLayout(false);
            this.pnlOverlay.ResumeLayout(false);
            this.pnlPaginacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            this.ResumeLayout(false);

        }

        // Declaraciones de controles exclusivos de este formulario
        protected System.Windows.Forms.ComboBox cmbPerfil;
        protected System.Windows.Forms.TextBox txtNombre;
        protected System.Windows.Forms.TextBox txtApellido;
        protected System.Windows.Forms.TextBox txtTelefono;
        protected System.Windows.Forms.DateTimePicker dtpFechNacPerfil;
        protected System.Windows.Forms.TextBox txtDomicilio;
        protected System.Windows.Forms.TextBox txtEmail;
        protected System.Windows.Forms.TextBox txtContraseña;
        protected System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblFechaNac;
        private System.Windows.Forms.Label lblPerfil;
        private System.Windows.Forms.Label lblDomicilio;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblContraseña;
    }
}