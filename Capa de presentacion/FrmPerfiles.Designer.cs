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
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Text = "👤 GESTIÓN DE PERFILES";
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
            // txtDni
            // 
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDni.Location = new System.Drawing.Point(20, 45);
            this.txtDni.MaxLength = 20;
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(150, 30);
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
            this.txtNombre.Location = new System.Drawing.Point(190, 45);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(240, 30);
            this.txtNombre.TabIndex = 4;
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNombre_KeyPress);
            // 
            // txtApellido
            // 
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellido.Location = new System.Drawing.Point(450, 45);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(240, 30);
            this.txtApellido.TabIndex = 6;
            this.txtApellido.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtApellido_KeyPress);
            // 
            // cmbPrefijoPais
            // 
            this.cmbPrefijoPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefijoPais.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPrefijoPais.Location = new System.Drawing.Point(20, 125);
            this.cmbPrefijoPais.Name = "cmbPrefijoPais";
            this.cmbPrefijoPais.Size = new System.Drawing.Size(96, 31);
            this.cmbPrefijoPais.TabIndex = 8;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefono.Location = new System.Drawing.Point(120, 125);
            this.txtTelefono.MaxLength = 13;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(120, 30);
            this.txtTelefono.TabIndex = 9;
            this.txtTelefono.Enter += new System.EventHandler(this.TxtTelefono_Enter);
            this.txtTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtTelefono_KeyPress);
            // 
            // dtpFechNacPerfil
            // 
            this.dtpFechNacPerfil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechNacPerfil.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechNacPerfil.Location = new System.Drawing.Point(252, 125);
            this.dtpFechNacPerfil.Name = "dtpFechNacPerfil";
            this.dtpFechNacPerfil.Size = new System.Drawing.Size(185, 30);
            this.dtpFechNacPerfil.TabIndex = 10;
            // 
            // cmbPerfil
            // 
            this.cmbPerfil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPerfil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPerfil.Location = new System.Drawing.Point(450, 125);
            this.cmbPerfil.Name = "cmbPerfil";
            this.cmbPerfil.Size = new System.Drawing.Size(180, 31);
            this.cmbPerfil.TabIndex = 12;
            // 
            // txtDomicilio
            // 
            this.txtDomicilio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDomicilio.Location = new System.Drawing.Point(20, 205);
            this.txtDomicilio.Name = "txtDomicilio";
            this.txtDomicilio.Size = new System.Drawing.Size(320, 30);
            this.txtDomicilio.TabIndex = 15;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(360, 205);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(330, 30);
            this.txtEmail.TabIndex = 17;
            // 
            // btnCambiarMiPass
            // 
            this.btnCambiarMiPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCambiarMiPass.FlatAppearance.BorderSize = 0;
            this.btnCambiarMiPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarMiPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCambiarMiPass.Location = new System.Drawing.Point(20, 255);
            this.btnCambiarMiPass.Name = "btnCambiarMiPass";
            this.btnCambiarMiPass.Size = new System.Drawing.Size(320, 34);
            this.btnCambiarMiPass.TabIndex = 18;
            this.btnCambiarMiPass.Tag = "Primario";
            this.btnCambiarMiPass.Text = "🔑 Cambiar mi contraseña";
            this.btnCambiarMiPass.UseVisualStyleBackColor = false;
            this.btnCambiarMiPass.Visible = false;
            this.btnCambiarMiPass.Click += new System.EventHandler(this.BtnCambiarMiPass_Click);
            // 
            // lblInfoSeguridadPass
            // 
            this.lblInfoSeguridadPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblInfoSeguridadPass.Location = new System.Drawing.Point(20, 260);
            this.lblInfoSeguridadPass.Name = "lblInfoSeguridadPass";
            this.lblInfoSeguridadPass.Size = new System.Drawing.Size(320, 68);
            this.lblInfoSeguridadPass.TabIndex = 19;
            this.lblInfoSeguridadPass.Text = "🔒 Seguridad de acceso:";
            this.lblInfoSeguridadPass.Visible = false;
            // 
            // lblContraseñaActual
            // 
            this.lblContraseñaActual.AutoSize = true;
            this.lblContraseñaActual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContraseñaActual.Location = new System.Drawing.Point(20, 296);
            this.lblContraseñaActual.Name = "lblContraseñaActual";
            this.lblContraseñaActual.Size = new System.Drawing.Size(173, 21);
            this.lblContraseñaActual.TabIndex = 20;
            this.lblContraseñaActual.Text = "🔒 Contraseña actual:";
            this.lblContraseñaActual.Visible = false;
            // 
            // txtContraseñaActual
            // 
            this.txtContraseñaActual.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContraseñaActual.Location = new System.Drawing.Point(20, 319);
            this.txtContraseñaActual.Name = "txtContraseñaActual";
            this.txtContraseñaActual.Size = new System.Drawing.Size(282, 30);
            this.txtContraseñaActual.TabIndex = 21;
            this.txtContraseñaActual.UseSystemPasswordChar = true;
            this.txtContraseñaActual.Visible = false;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContraseña.Location = new System.Drawing.Point(20, 280);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(282, 30);
            this.txtContraseña.TabIndex = 23;
            this.txtContraseña.UseSystemPasswordChar = true;
            this.txtContraseña.Visible = true;
            // 
            // btnVerPass
            // 
            this.btnVerPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerPass.FlatAppearance.BorderSize = 0;
            this.btnVerPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnVerPass.Location = new System.Drawing.Point(306, 280);
            this.btnVerPass.Name = "btnVerPass";
            this.btnVerPass.Size = new System.Drawing.Size(34, 30);
            this.btnVerPass.TabIndex = 24;
            this.btnVerPass.Tag = "Secundario";
            this.btnVerPass.Text = "👁️";
            this.btnVerPass.UseVisualStyleBackColor = false;
            this.btnVerPass.Visible = true;
            this.btnVerPass.Click += new System.EventHandler(this.BtnVerPass_Click);
            // 
            // lblConfirmarContraseña
            // 
            this.lblConfirmarContraseña.AutoSize = true;
            this.lblConfirmarContraseña.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmarContraseña.Location = new System.Drawing.Point(20, 320);
            this.lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            this.lblConfirmarContraseña.Size = new System.Drawing.Size(193, 21);
            this.lblConfirmarContraseña.TabIndex = 25;
            this.lblConfirmarContraseña.Text = "✅ Confirmar contraseña:";
            this.lblConfirmarContraseña.Visible = true;
            // 
            // txtConfirmarContraseña
            // 
            this.txtConfirmarContraseña.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmarContraseña.Location = new System.Drawing.Point(20, 345);
            this.txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            this.txtConfirmarContraseña.Size = new System.Drawing.Size(320, 30);
            this.txtConfirmarContraseña.TabIndex = 26;
            this.txtConfirmarContraseña.UseSystemPasswordChar = true;
            this.txtConfirmarContraseña.Visible = true;
            // 
            // lblEstadoCoincidenciaPass
            // 
            this.lblEstadoCoincidenciaPass.AutoSize = true;
            this.lblEstadoCoincidenciaPass.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCoincidenciaPass.Location = new System.Drawing.Point(20, 378);
            this.lblEstadoCoincidenciaPass.Name = "lblEstadoCoincidenciaPass";
            this.lblEstadoCoincidenciaPass.Size = new System.Drawing.Size(268, 19);
            this.lblEstadoCoincidenciaPass.TabIndex = 27;
            this.lblEstadoCoincidenciaPass.Text = "⚠️ Obligatorio: mín. 6 caracteres.";
            this.lblEstadoCoincidenciaPass.Visible = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.label10.ForeColor = System.Drawing.Color.Gray;
            this.label10.Location = new System.Drawing.Point(20, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(166, 19);
            this.label10.TabIndex = 2;
            this.label10.Text = "Doc. sin puntos ni espacios (5-20 car.)";
            this.label10.Visible = false;
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDni.Location = new System.Drawing.Point(20, 20);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(115, 23);
            this.lblDni.TabIndex = 0;
            this.lblDni.Text = "🪪 DNI / Doc.:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(190, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(110, 23);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "👤 Nombre:";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblApellido.Location = new System.Drawing.Point(450, 20);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(83, 23);
            this.lblApellido.TabIndex = 5;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.Location = new System.Drawing.Point(20, 100);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(112, 23);
            this.lblTelefono.TabIndex = 7;
            this.lblTelefono.Text = "📞 Teléfono:";
            // 
            // lblFechaNac
            // 
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFechaNac.Location = new System.Drawing.Point(252, 100);
            this.lblFechaNac.Name = "lblFechaNac";
            this.lblFechaNac.Size = new System.Drawing.Size(172, 23);
            this.lblFechaNac.TabIndex = 9;
            this.lblFechaNac.Text = "📅 Fecha Nacimiento:";
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPerfil.Location = new System.Drawing.Point(450, 100);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(130, 23);
            this.lblPerfil.TabIndex = 11;
            this.lblPerfil.Text = "🛡️ Rol:";
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.AutoSize = true;
            this.lblDomicilio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDomicilio.Location = new System.Drawing.Point(20, 180);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(121, 23);
            this.lblDomicilio.TabIndex = 14;
            this.lblDomicilio.Text = "🏠 Domicilio:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(360, 180);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(95, 23);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "✉️ E-mail:";
            // 
            // lblContraseña
            // 
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContraseña.Location = new System.Drawing.Point(20, 255);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(133, 21);
            this.lblContraseña.TabIndex = 22;
            this.lblContraseña.Text = "🔑 Contraseña:";
            this.lblContraseña.Visible = true;
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFoto.Location = new System.Drawing.Point(360, 260);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(237, 23);
            this.lblFoto.TabIndex = 28;
            this.lblFoto.Text = "📷 Fotografía (Obligatoria):";
            // 
            // picFoto
            // 
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(360, 285);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(100, 100);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 29;
            this.picFoto.TabStop = false;
            // 
            // btnCargarFoto
            // 
            this.btnCargarFoto.Location = new System.Drawing.Point(470, 285);
            this.btnCargarFoto.Name = "btnCargarFoto";
            this.btnCargarFoto.Size = new System.Drawing.Size(120, 35);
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
            // dgvGrilla
            // 
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDni,
                this.colNombre,
                this.colApellido,
                this.colTelefono,
                this.colPerfil,
                this.colEstado
            });
            // 
            // FrmPerfiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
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