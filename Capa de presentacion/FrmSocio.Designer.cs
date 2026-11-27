namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmSocio
    {
        private System.ComponentModel.IContainer components = null;

        // Declaración estática de las columnas de la Grilla para la vista de Socios
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdSocio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaNac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDomicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaCreacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFoto;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.id_socio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dni_socio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.apellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_nac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.domicilio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_creacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.foto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDni = new System.Windows.Forms.Label();
            this.txtDni = new System.Windows.Forms.MaskedTextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.cmbPrefijoPais = new System.Windows.Forms.ComboBox();
            this.txtTelefono = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.txtDomicilio = new System.Windows.Forms.TextBox();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.lblFoto = new System.Windows.Forms.Label();
            this.picFoto = new System.Windows.Forms.PictureBox();
            this.btnCargarFoto = new System.Windows.Forms.Button();
            this.lblHuella = new System.Windows.Forms.Label();
            this.picHuella = new System.Windows.Forms.PictureBox();
            this.btnRegistrarHuella = new System.Windows.Forms.Button();
            this.btnBorrarHuella = new System.Windows.Forms.Button();
            this.btnCancelarRegHuella = new System.Windows.Forms.Button();
            this.lblResultadoHuella = new System.Windows.Forms.Label();
            this.txtIdSocio = new System.Windows.Forms.TextBox();
            this.pnlFormulario.SuspendLayout();
            this.pnlModalHeader.SuspendLayout();
            this.pnlModalContenido.SuspendLayout();
            this.pnlModalFooter.SuspendLayout();
            this.pnlOverlay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHuella)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Text = "👥 GESTIÓN DE SOCIOS";
            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.lblDni);
            this.pnlModalContenido.Controls.Add(this.txtDni);
            this.pnlModalContenido.Controls.Add(this.lblNombre);
            this.pnlModalContenido.Controls.Add(this.txtNombre);
            this.pnlModalContenido.Controls.Add(this.lblApellido);
            this.pnlModalContenido.Controls.Add(this.txtApellido);
            this.pnlModalContenido.Controls.Add(this.lblTelefono);
            this.pnlModalContenido.Controls.Add(this.cmbPrefijoPais);
            this.pnlModalContenido.Controls.Add(this.txtTelefono);
            this.pnlModalContenido.Controls.Add(this.lblFechaNacimiento);
            this.pnlModalContenido.Controls.Add(this.dtpFechaNacimiento);
            this.pnlModalContenido.Controls.Add(this.lblDomicilio);
            this.pnlModalContenido.Controls.Add(this.txtDomicilio);
            this.pnlModalContenido.Controls.Add(this.lblEmail);
            this.pnlModalContenido.Controls.Add(this.txtEmail);
            this.pnlModalContenido.Controls.Add(this.lblFoto);
            this.pnlModalContenido.Controls.Add(this.picFoto);
            this.pnlModalContenido.Controls.Add(this.btnCargarFoto);
            this.pnlModalContenido.Controls.Add(this.lblHuella);
            this.pnlModalContenido.Controls.Add(this.picHuella);
            this.pnlModalContenido.Controls.Add(this.btnRegistrarHuella);
            this.pnlModalContenido.Controls.Add(this.btnBorrarHuella);
            this.pnlModalContenido.Controls.Add(this.btnCancelarRegHuella);
            this.pnlModalContenido.Controls.Add(this.lblResultadoHuella);
            this.pnlModalContenido.Controls.Add(this.txtIdSocio);
            // 
            // dgvGrilla (Configuración de columnas para Socios)
            // 
            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_socio,
            this.dni_socio,
            this.nombre,
            this.apellido,
            this.telefono,
            this.fecha_nac,
            this.domicilio,
            this.email,
            this.fecha_creacion,
            this.foto});
            // 
            // id_socio
            // 
            this.id_socio.DataPropertyName = "id_socio";
            this.id_socio.MinimumWidth = 6;
            this.id_socio.Name = "id_socio";
            this.id_socio.ReadOnly = true;
            this.id_socio.Visible = false;
            // 
            // dni_socio
            // 
            this.dni_socio.DataPropertyName = "dni_socio";
            this.dni_socio.HeaderText = "DNI / Doc.";
            this.dni_socio.MinimumWidth = 6;
            this.dni_socio.Name = "dni_socio";
            this.dni_socio.ReadOnly = true;
            // 
            // nombre
            // 
            this.nombre.DataPropertyName = "nombre";
            this.nombre.HeaderText = "Nombre";
            this.nombre.MinimumWidth = 6;
            this.nombre.Name = "nombre";
            this.nombre.ReadOnly = true;
            // 
            // apellido
            // 
            this.apellido.DataPropertyName = "apellido";
            this.apellido.HeaderText = "Apellido";
            this.apellido.MinimumWidth = 6;
            this.apellido.Name = "apellido";
            this.apellido.ReadOnly = true;
            // 
            // telefono
            // 
            this.telefono.DataPropertyName = "telefono";
            this.telefono.HeaderText = "Teléfono";
            this.telefono.MinimumWidth = 6;
            this.telefono.Name = "telefono";
            this.telefono.ReadOnly = true;
            // 
            // fecha_nac
            // 
            this.fecha_nac.DataPropertyName = "fecha_nac";
            this.fecha_nac.HeaderText = "Fecha Nacimiento";
            this.fecha_nac.MinimumWidth = 6;
            this.fecha_nac.Name = "fecha_nac";
            this.fecha_nac.ReadOnly = true;
            // 
            // domicilio
            // 
            this.domicilio.DataPropertyName = "domicilio";
            this.domicilio.HeaderText = "Domicilio";
            this.domicilio.MinimumWidth = 6;
            this.domicilio.Name = "domicilio";
            this.domicilio.ReadOnly = true;
            // 
            // email
            // 
            this.email.DataPropertyName = "email";
            this.email.HeaderText = "E-mail";
            this.email.MinimumWidth = 6;
            this.email.Name = "email";
            this.email.ReadOnly = true;
            // 
            // fecha_creacion
            // 
            this.fecha_creacion.DataPropertyName = "fecha_creacion";
            this.fecha_creacion.HeaderText = "Fecha de Creación";
            this.fecha_creacion.MinimumWidth = 6;
            this.fecha_creacion.Name = "fecha_creacion";
            this.fecha_creacion.ReadOnly = true;
            // 
            // foto
            // 
            this.foto.DataPropertyName = "foto";
            this.foto.MinimumWidth = 6;
            this.foto.Name = "foto";
            this.foto.ReadOnly = true;
            this.foto.Visible = false;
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
            // txtDni
            // 
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDni.Location = new System.Drawing.Point(20, 45);
            this.txtDni.MaxLength = 20;
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(150, 30);
            this.txtDni.TabIndex = 1;
            this.txtDni.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.txtDni.Enter += new System.EventHandler(this.txtDni_Enter);
            this.txtDni.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDni_KeyPress);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(190, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(110, 23);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "👤 Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(190, 45);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(240, 30);
            this.txtNombre.TabIndex = 3;
            this.txtNombre.Leave += new System.EventHandler(this.FormatearNombres_Leave);
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblApellido.Location = new System.Drawing.Point(450, 20);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(83, 23);
            this.lblApellido.TabIndex = 4;
            this.lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellido.Location = new System.Drawing.Point(450, 45);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(240, 30);
            this.txtApellido.TabIndex = 5;
            this.txtApellido.Leave += new System.EventHandler(this.FormatearNombres_Leave);
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.Location = new System.Drawing.Point(20, 85);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(112, 23);
            this.lblTelefono.TabIndex = 6;
            this.lblTelefono.Text = "📞 Teléfono:";
            // 
            // cmbPrefijoPais
            // 
            this.cmbPrefijoPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefijoPais.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPrefijoPais.Location = new System.Drawing.Point(20, 110);
            this.cmbPrefijoPais.Name = "cmbPrefijoPais";
            this.cmbPrefijoPais.Size = new System.Drawing.Size(96, 31);
            this.cmbPrefijoPais.TabIndex = 7;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefono.Location = new System.Drawing.Point(120, 110);
            this.txtTelefono.MaxLength = 13;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(140, 30);
            this.txtTelefono.TabIndex = 8;
            this.txtTelefono.Enter += new System.EventHandler(this.txtTelefono_Enter);
            this.txtTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelefono_KeyPress);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(360, 150);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(95, 23);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "✉️ E-mail:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(360, 175);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(330, 30);
            this.txtEmail.TabIndex = 13;
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.AutoSize = true;
            this.lblDomicilio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDomicilio.Location = new System.Drawing.Point(20, 150);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(121, 23);
            this.lblDomicilio.TabIndex = 10;
            this.lblDomicilio.Text = "🏠 Domicilio:";
            // 
            // txtDomicilio
            // 
            this.txtDomicilio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDomicilio.Location = new System.Drawing.Point(20, 175);
            this.txtDomicilio.Name = "txtDomicilio";
            this.txtDomicilio.Size = new System.Drawing.Size(320, 30);
            this.txtDomicilio.TabIndex = 11;
            // 
            // lblFechaNacimiento
            // 
            this.lblFechaNacimiento.AutoSize = true;
            this.lblFechaNacimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFechaNacimiento.Location = new System.Drawing.Point(280, 85);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(186, 23);
            this.lblFechaNacimiento.TabIndex = 8;
            this.lblFechaNacimiento.Text = "📅 Fecha Nacimiento:";
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(280, 110);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(240, 30);
            this.dtpFechaNacimiento.TabIndex = 9;
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFoto.Location = new System.Drawing.Point(20, 220);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(206, 23);
            this.lblFoto.TabIndex = 14;
            this.lblFoto.Text = "📷 Fotografía del Socio:";
            // 
            // picFoto
            // 
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(20, 245);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(120, 120);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 15;
            this.picFoto.TabStop = false;
            // 
            // btnCargarFoto
            // 
            this.btnCargarFoto.Location = new System.Drawing.Point(155, 245);
            this.btnCargarFoto.Name = "btnCargarFoto";
            this.btnCargarFoto.Size = new System.Drawing.Size(140, 35);
            this.btnCargarFoto.TabIndex = 16;
            this.btnCargarFoto.Tag = "Primario";
            this.btnCargarFoto.Text = "Cargar Foto";
            this.btnCargarFoto.Click += new System.EventHandler(this.BtnCargarFoto_Click);
            // 
            // lblHuella
            // 
            this.lblHuella.AutoSize = true;
            this.lblHuella.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHuella.Location = new System.Drawing.Point(360, 220);
            this.lblHuella.Name = "lblHuella";
            this.lblHuella.Size = new System.Drawing.Size(155, 23);
            this.lblHuella.TabIndex = 17;
            this.lblHuella.Text = "🖐️ Huella Digital:";
            // 
            // picHuella
            // 
            this.picHuella.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHuella.Location = new System.Drawing.Point(360, 245);
            this.picHuella.Name = "picHuella";
            this.picHuella.Size = new System.Drawing.Size(100, 120);
            this.picHuella.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHuella.TabIndex = 18;
            this.picHuella.TabStop = false;
            // 
            // btnRegistrarHuella
            // 
            this.btnRegistrarHuella.Location = new System.Drawing.Point(475, 245);
            this.btnRegistrarHuella.Name = "btnRegistrarHuella";
            this.btnRegistrarHuella.Size = new System.Drawing.Size(160, 35);
            this.btnRegistrarHuella.TabIndex = 19;
            this.btnRegistrarHuella.Tag = "Exito";
            this.btnRegistrarHuella.Text = "Registrar Huella";
            this.btnRegistrarHuella.Click += new System.EventHandler(this.BtnRegistrarHuella_Click);
            // 
            // btnBorrarHuella
            // 
            this.btnBorrarHuella.Location = new System.Drawing.Point(475, 285);
            this.btnBorrarHuella.Name = "btnBorrarHuella";
            this.btnBorrarHuella.Size = new System.Drawing.Size(160, 35);
            this.btnBorrarHuella.TabIndex = 20;
            this.btnBorrarHuella.Tag = "Peligro";
            this.btnBorrarHuella.Text = "Borrar Huella";
            this.btnBorrarHuella.Click += new System.EventHandler(this.BtnBorrarHuella_Click);
            // 
            // btnCancelarRegHuella
            // 
            this.btnCancelarRegHuella.Location = new System.Drawing.Point(475, 330);
            this.btnCancelarRegHuella.Name = "btnCancelarRegHuella";
            this.btnCancelarRegHuella.Size = new System.Drawing.Size(160, 35);
            this.btnCancelarRegHuella.TabIndex = 21;
            this.btnCancelarRegHuella.Tag = "Secundario";
            this.btnCancelarRegHuella.Text = "Cancelar Registro";
            this.btnCancelarRegHuella.Visible = false;
            this.btnCancelarRegHuella.Click += new System.EventHandler(this.BtnCancelarRegHuella_Click);
            // 
            // lblResultadoHuella
            // 
            this.lblResultadoHuella.AutoSize = true;
            this.lblResultadoHuella.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoHuella.ForeColor = System.Drawing.Color.Red;
            this.lblResultadoHuella.Location = new System.Drawing.Point(360, 375);
            this.lblResultadoHuella.Name = "lblResultadoHuella";
            this.lblResultadoHuella.Size = new System.Drawing.Size(0, 20);
            this.lblResultadoHuella.TabIndex = 22;
            // 
            // txtIdSocio
            // 
            this.txtIdSocio.Location = new System.Drawing.Point(0, 0);
            this.txtIdSocio.Name = "txtIdSocio";
            this.txtIdSocio.Size = new System.Drawing.Size(100, 22);
            this.txtIdSocio.TabIndex = 23;
            this.txtIdSocio.Visible = false;
            // 
            // FrmSocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmSocio";
            this.Text = "Gestión de Socios";
            this.pnlFormulario.ResumeLayout(false);
            this.pnlModalHeader.ResumeLayout(false);
            this.pnlModalHeader.PerformLayout();
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.pnlModalFooter.ResumeLayout(false);
            this.pnlOverlay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHuella)).EndInit();
            this.ResumeLayout(false);

        }

        public System.Windows.Forms.Label lblDni;
        public System.Windows.Forms.MaskedTextBox txtDni;
        public System.Windows.Forms.Label lblNombre;
        public System.Windows.Forms.TextBox txtNombre;
        public System.Windows.Forms.Label lblApellido;
        public System.Windows.Forms.TextBox txtApellido;
        public System.Windows.Forms.Label lblTelefono;
        public System.Windows.Forms.ComboBox cmbPrefijoPais;
        public System.Windows.Forms.MaskedTextBox txtTelefono;
        public System.Windows.Forms.Label lblEmail;
        public System.Windows.Forms.TextBox txtEmail;
        public System.Windows.Forms.Label lblDomicilio;
        public System.Windows.Forms.TextBox txtDomicilio;
        public System.Windows.Forms.Label lblFechaNacimiento;
        public System.Windows.Forms.DateTimePicker dtpFechaNacimiento;

        public System.Windows.Forms.Label lblFoto;
        public System.Windows.Forms.PictureBox picFoto;
        public System.Windows.Forms.Button btnCargarFoto;

        public System.Windows.Forms.Label lblHuella;
        public System.Windows.Forms.PictureBox picHuella;
        public System.Windows.Forms.Button btnRegistrarHuella;
        public System.Windows.Forms.Button btnBorrarHuella;
        public System.Windows.Forms.Button btnCancelarRegHuella;
        public System.Windows.Forms.Label lblResultadoHuella;
        public System.Windows.Forms.TextBox txtIdSocio;
        private System.Windows.Forms.DataGridViewTextBoxColumn id_socio;
        private System.Windows.Forms.DataGridViewTextBoxColumn dni_socio;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn apellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_nac;
        private System.Windows.Forms.DataGridViewTextBoxColumn domicilio;
        private System.Windows.Forms.DataGridViewTextBoxColumn email;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_creacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn foto;
    }
}