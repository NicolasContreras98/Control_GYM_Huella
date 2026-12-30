namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmSocio
    {
        private System.ComponentModel.IContainer components = null;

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
            this.tlpModalSocio = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTelSocio = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFotoSocio = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHuellaSocio = new System.Windows.Forms.TableLayoutPanel();
            this.flpBotonesHuella = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlFormulario.SuspendLayout();
            this.pnlModalHeader.SuspendLayout();
            this.pnlModalContenido.SuspendLayout();
            this.pnlModalFooter.SuspendLayout();
            this.pnlOverlay.SuspendLayout();
            this.pnlPaginacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHuella)).BeginInit();
            this.tlpModalSocio.SuspendLayout();
            this.pnlTelSocio.SuspendLayout();
            this.pnlFotoSocio.SuspendLayout();
            this.pnlHuellaSocio.SuspendLayout();
            this.flpBotonesHuella.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.Size = new System.Drawing.Size(240, 55);
            this.lblTituloModulo.Text = "👥 GESTIÓN DE SOCIOS";
            // 
            // pnlFormulario
            // 
            this.pnlFormulario.Location = new System.Drawing.Point(114, 75);
            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.tlpModalSocio);
            this.pnlModalContenido.Controls.Add(this.txtIdSocio);
            this.pnlModalContenido.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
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
            this.lblDni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDni.Location = new System.Drawing.Point(0, 0);
            this.lblDni.Margin = new System.Windows.Forms.Padding(0, 0, 6, 2);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(193, 19);
            this.lblDni.TabIndex = 0;
            this.lblDni.Text = "🪪 DNI / Doc.:";
            this.lblDni.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDni
            // 
            this.txtDni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDni.Location = new System.Drawing.Point(0, 24);
            this.txtDni.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.txtDni.MinimumSize = new System.Drawing.Size(4, 32);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(193, 32);
            this.txtDni.TabIndex = 1;
            this.txtDni.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.txtDni.Enter += new System.EventHandler(this.txtDni_Enter);
            this.txtDni.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDni_KeyPress);
            // 
            // lblNombre
            // 
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(202, 0);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(3, 0, 6, 2);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(149, 19);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "👤 Nombre:";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtNombre
            // 
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(202, 24);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.txtNombre.MinimumSize = new System.Drawing.Size(4, 27);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(149, 28);
            this.txtNombre.TabIndex = 3;
            this.txtNombre.Leave += new System.EventHandler(this.FormatearNombres_Leave);
            // 
            // lblApellido
            // 
            this.lblApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblApellido.Location = new System.Drawing.Point(360, 0);
            this.lblApellido.Margin = new System.Windows.Forms.Padding(3, 0, 0, 2);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(156, 19);
            this.lblApellido.TabIndex = 4;
            this.lblApellido.Text = "Apellido:";
            this.lblApellido.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtApellido
            // 
            this.txtApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellido.Location = new System.Drawing.Point(360, 24);
            this.txtApellido.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.txtApellido.MinimumSize = new System.Drawing.Size(4, 27);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(156, 28);
            this.txtApellido.TabIndex = 5;
            this.txtApellido.Leave += new System.EventHandler(this.FormatearNombres_Leave);
            // 
            // lblTelefono
            // 
            this.lblTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.Location = new System.Drawing.Point(0, 55);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(0, 0, 6, 2);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(193, 19);
            this.lblTelefono.TabIndex = 6;
            this.lblTelefono.Text = "📞 Teléfono:";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbPrefijoPais
            // 
            this.cmbPrefijoPais.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPrefijoPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefijoPais.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPrefijoPais.Location = new System.Drawing.Point(0, 0);
            this.cmbPrefijoPais.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.cmbPrefijoPais.Name = "cmbPrefijoPais";
            this.cmbPrefijoPais.Size = new System.Drawing.Size(69, 25);
            this.cmbPrefijoPais.TabIndex = 7;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelefono.Location = new System.Drawing.Point(72, 0);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(0);
            this.txtTelefono.MinimumSize = new System.Drawing.Size(4, 32);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(121, 32);
            this.txtTelefono.TabIndex = 8;
            this.txtTelefono.Enter += new System.EventHandler(this.txtTelefono_Enter);
            this.txtTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTelefono_KeyPress);
            // 
            // lblEmail
            // 
            this.tlpModalSocio.SetColumnSpan(this.lblEmail, 2);
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(202, 110);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(3, 0, 0, 2);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(314, 19);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "✉️ E-mail:";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtEmail
            // 
            this.tlpModalSocio.SetColumnSpan(this.txtEmail, 2);
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(202, 134);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.txtEmail.MinimumSize = new System.Drawing.Size(4, 27);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(314, 28);
            this.txtEmail.TabIndex = 13;
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDomicilio.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDomicilio.Location = new System.Drawing.Point(0, 110);
            this.lblDomicilio.Margin = new System.Windows.Forms.Padding(0, 0, 6, 2);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(193, 19);
            this.lblDomicilio.TabIndex = 10;
            this.lblDomicilio.Text = "🏠 Domicilio:";
            this.lblDomicilio.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDomicilio
            // 
            this.txtDomicilio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDomicilio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDomicilio.Location = new System.Drawing.Point(0, 134);
            this.txtDomicilio.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.txtDomicilio.MinimumSize = new System.Drawing.Size(4, 27);
            this.txtDomicilio.Name = "txtDomicilio";
            this.txtDomicilio.Size = new System.Drawing.Size(193, 28);
            this.txtDomicilio.TabIndex = 11;
            // 
            // lblFechaNacimiento
            // 
            this.tlpModalSocio.SetColumnSpan(this.lblFechaNacimiento, 2);
            this.lblFechaNacimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFechaNacimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFechaNacimiento.Location = new System.Drawing.Point(202, 55);
            this.lblFechaNacimiento.Margin = new System.Windows.Forms.Padding(3, 0, 0, 2);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(314, 19);
            this.lblFechaNacimiento.TabIndex = 8;
            this.lblFechaNacimiento.Text = "📅 Fecha Nacimiento:";
            this.lblFechaNacimiento.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dtpFechaNacimiento
            // 
            this.tlpModalSocio.SetColumnSpan(this.dtpFechaNacimiento, 2);
            this.dtpFechaNacimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFechaNacimiento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(202, 79);
            this.dtpFechaNacimiento.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(314, 25);
            this.dtpFechaNacimiento.TabIndex = 9;
            // 
            // lblFoto
            // 
            this.lblFoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFoto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFoto.Location = new System.Drawing.Point(0, 165);
            this.lblFoto.Margin = new System.Windows.Forms.Padding(0, 0, 6, 2);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(193, 19);
            this.lblFoto.TabIndex = 14;
            this.lblFoto.Text = "📷 Fotografía:";
            this.lblFoto.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // picFoto
            // 
            this.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFoto.Location = new System.Drawing.Point(0, 0);
            this.picFoto.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.picFoto.Name = "picFoto";
            this.picFoto.Size = new System.Drawing.Size(88, 101);
            this.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFoto.TabIndex = 15;
            this.picFoto.TabStop = false;
            // 
            // btnCargarFoto
            // 
            this.btnCargarFoto.Location = new System.Drawing.Point(94, 3);
            this.btnCargarFoto.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.btnCargarFoto.Name = "btnCargarFoto";
            this.btnCargarFoto.Size = new System.Drawing.Size(96, 29);
            this.btnCargarFoto.TabIndex = 16;
            this.btnCargarFoto.Tag = "Primario";
            this.btnCargarFoto.Text = "Cargar Foto";
            this.btnCargarFoto.Click += new System.EventHandler(this.BtnCargarFoto_Click);
            // 
            // lblHuella
            // 
            this.tlpModalSocio.SetColumnSpan(this.lblHuella, 2);
            this.lblHuella.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHuella.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHuella.Location = new System.Drawing.Point(202, 165);
            this.lblHuella.Margin = new System.Windows.Forms.Padding(3, 0, 0, 2);
            this.lblHuella.Name = "lblHuella";
            this.lblHuella.Size = new System.Drawing.Size(314, 19);
            this.lblHuella.TabIndex = 17;
            this.lblHuella.Text = "🖐️ Huella Digital:";
            this.lblHuella.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // picHuella
            // 
            this.picHuella.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picHuella.Location = new System.Drawing.Point(0, 0);
            this.picHuella.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.picHuella.Name = "picHuella";
            this.picHuella.Size = new System.Drawing.Size(76, 101);
            this.picHuella.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHuella.TabIndex = 18;
            this.picHuella.TabStop = false;
            // 
            // btnRegistrarHuella
            // 
            this.btnRegistrarHuella.Location = new System.Drawing.Point(0, 0);
            this.btnRegistrarHuella.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnRegistrarHuella.Name = "btnRegistrarHuella";
            this.btnRegistrarHuella.Size = new System.Drawing.Size(124, 28);
            this.btnRegistrarHuella.TabIndex = 19;
            this.btnRegistrarHuella.Tag = "Exito";
            this.btnRegistrarHuella.Text = "Registrar Huella";
            this.btnRegistrarHuella.Click += new System.EventHandler(this.BtnRegistrarHuella_Click);
            // 
            // btnBorrarHuella
            // 
            this.btnBorrarHuella.Location = new System.Drawing.Point(0, 33);
            this.btnBorrarHuella.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnBorrarHuella.Name = "btnBorrarHuella";
            this.btnBorrarHuella.Size = new System.Drawing.Size(124, 28);
            this.btnBorrarHuella.TabIndex = 20;
            this.btnBorrarHuella.Tag = "Peligro";
            this.btnBorrarHuella.Text = "Borrar Huella";
            this.btnBorrarHuella.Click += new System.EventHandler(this.BtnBorrarHuella_Click);
            // 
            // btnCancelarRegHuella
            // 
            this.btnCancelarRegHuella.Location = new System.Drawing.Point(0, 66);
            this.btnCancelarRegHuella.Margin = new System.Windows.Forms.Padding(0);
            this.btnCancelarRegHuella.Name = "btnCancelarRegHuella";
            this.btnCancelarRegHuella.Size = new System.Drawing.Size(124, 28);
            this.btnCancelarRegHuella.TabIndex = 21;
            this.btnCancelarRegHuella.Tag = "Secundario";
            this.btnCancelarRegHuella.Text = "Cancelar Registro";
            this.btnCancelarRegHuella.Visible = false;
            this.btnCancelarRegHuella.Click += new System.EventHandler(this.BtnCancelarRegHuella_Click);
            // 
            // lblResultadoHuella
            // 
            this.lblResultadoHuella.AutoSize = true;
            this.pnlHuellaSocio.SetColumnSpan(this.lblResultadoHuella, 2);
            this.lblResultadoHuella.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoHuella.ForeColor = System.Drawing.Color.Red;
            this.lblResultadoHuella.Location = new System.Drawing.Point(0, 110);
            this.lblResultadoHuella.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.lblResultadoHuella.Name = "lblResultadoHuella";
            this.lblResultadoHuella.Size = new System.Drawing.Size(0, 15);
            this.lblResultadoHuella.TabIndex = 22;
            // 
            // txtIdSocio
            // 
            this.txtIdSocio.Location = new System.Drawing.Point(0, 0);
            this.txtIdSocio.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtIdSocio.Name = "txtIdSocio";
            this.txtIdSocio.Size = new System.Drawing.Size(76, 20);
            this.txtIdSocio.TabIndex = 23;
            this.txtIdSocio.Visible = false;
            // 
            // tlpModalSocio
            // 
            this.tlpModalSocio.BackColor = System.Drawing.Color.Transparent;
            this.tlpModalSocio.ColumnCount = 3;
            this.tlpModalSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 199F));
            this.tlpModalSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpModalSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpModalSocio.Controls.Add(this.lblDni, 0, 0);
            this.tlpModalSocio.Controls.Add(this.lblNombre, 1, 0);
            this.tlpModalSocio.Controls.Add(this.lblApellido, 2, 0);
            this.tlpModalSocio.Controls.Add(this.txtDni, 0, 1);
            this.tlpModalSocio.Controls.Add(this.txtNombre, 1, 1);
            this.tlpModalSocio.Controls.Add(this.txtApellido, 2, 1);
            this.tlpModalSocio.Controls.Add(this.lblTelefono, 0, 2);
            this.tlpModalSocio.Controls.Add(this.lblFechaNacimiento, 1, 2);
            this.tlpModalSocio.Controls.Add(this.pnlTelSocio, 0, 3);
            this.tlpModalSocio.Controls.Add(this.dtpFechaNacimiento, 1, 3);
            this.tlpModalSocio.Controls.Add(this.lblDomicilio, 0, 4);
            this.tlpModalSocio.Controls.Add(this.lblEmail, 1, 4);
            this.tlpModalSocio.Controls.Add(this.txtDomicilio, 0, 5);
            this.tlpModalSocio.Controls.Add(this.txtEmail, 1, 5);
            this.tlpModalSocio.Controls.Add(this.lblFoto, 0, 6);
            this.tlpModalSocio.Controls.Add(this.lblHuella, 1, 6);
            this.tlpModalSocio.Controls.Add(this.pnlFotoSocio, 0, 7);
            this.tlpModalSocio.Controls.Add(this.pnlHuellaSocio, 1, 7);
            this.tlpModalSocio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpModalSocio.Location = new System.Drawing.Point(18, 12);
            this.tlpModalSocio.Margin = new System.Windows.Forms.Padding(0);
            this.tlpModalSocio.Name = "tlpModalSocio";
            this.tlpModalSocio.RowCount = 8;
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpModalSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpModalSocio.Size = new System.Drawing.Size(516, 309);
            this.tlpModalSocio.TabIndex = 0;
            // 
            // pnlTelSocio
            // 
            this.pnlTelSocio.BackColor = System.Drawing.Color.Transparent;
            this.pnlTelSocio.ColumnCount = 2;
            this.pnlTelSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.pnlTelSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTelSocio.Controls.Add(this.cmbPrefijoPais, 0, 0);
            this.pnlTelSocio.Controls.Add(this.txtTelefono, 1, 0);
            this.pnlTelSocio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTelSocio.Location = new System.Drawing.Point(0, 79);
            this.pnlTelSocio.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.pnlTelSocio.Name = "pnlTelSocio";
            this.pnlTelSocio.RowCount = 1;
            this.pnlTelSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlTelSocio.Size = new System.Drawing.Size(193, 28);
            this.pnlTelSocio.TabIndex = 9;
            // 
            // pnlFotoSocio
            // 
            this.pnlFotoSocio.BackColor = System.Drawing.Color.Transparent;
            this.pnlFotoSocio.Controls.Add(this.picFoto);
            this.pnlFotoSocio.Controls.Add(this.btnCargarFoto);
            this.pnlFotoSocio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFotoSocio.Location = new System.Drawing.Point(0, 189);
            this.pnlFotoSocio.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.pnlFotoSocio.Name = "pnlFotoSocio";
            this.pnlFotoSocio.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.pnlFotoSocio.Size = new System.Drawing.Size(193, 121);
            this.pnlFotoSocio.TabIndex = 18;
            this.pnlFotoSocio.WrapContents = false;
            // 
            // pnlHuellaSocio
            // 
            this.pnlHuellaSocio.BackColor = System.Drawing.Color.Transparent;
            this.pnlHuellaSocio.ColumnCount = 2;
            this.tlpModalSocio.SetColumnSpan(this.pnlHuellaSocio, 2);
            this.pnlHuellaSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.pnlHuellaSocio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlHuellaSocio.Controls.Add(this.picHuella, 0, 0);
            this.pnlHuellaSocio.Controls.Add(this.flpBotonesHuella, 1, 0);
            this.pnlHuellaSocio.Controls.Add(this.lblResultadoHuella, 0, 1);
            this.pnlHuellaSocio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHuellaSocio.Location = new System.Drawing.Point(202, 189);
            this.pnlHuellaSocio.Margin = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.pnlHuellaSocio.Name = "pnlHuellaSocio";
            this.pnlHuellaSocio.RowCount = 2;
            this.pnlHuellaSocio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.pnlHuellaSocio.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pnlHuellaSocio.Size = new System.Drawing.Size(314, 121);
            this.pnlHuellaSocio.TabIndex = 19;
            // 
            // flpBotonesHuella
            // 
            this.flpBotonesHuella.BackColor = System.Drawing.Color.Transparent;
            this.flpBotonesHuella.Controls.Add(this.btnRegistrarHuella);
            this.flpBotonesHuella.Controls.Add(this.btnBorrarHuella);
            this.flpBotonesHuella.Controls.Add(this.btnCancelarRegHuella);
            this.flpBotonesHuella.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBotonesHuella.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpBotonesHuella.Location = new System.Drawing.Point(86, 0);
            this.flpBotonesHuella.Margin = new System.Windows.Forms.Padding(0);
            this.flpBotonesHuella.Name = "flpBotonesHuella";
            this.flpBotonesHuella.Size = new System.Drawing.Size(228, 107);
            this.flpBotonesHuella.TabIndex = 19;
            this.flpBotonesHuella.WrapContents = false;
            // 
            // FrmSocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(783, 600);
            this.Name = "FrmSocio";
            this.Text = "Gestión de Socios";
            this.pnlFormulario.ResumeLayout(false);
            this.pnlModalHeader.ResumeLayout(false);
            this.pnlModalHeader.PerformLayout();
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.pnlModalFooter.ResumeLayout(false);
            this.pnlOverlay.ResumeLayout(false);
            this.pnlPaginacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHuella)).EndInit();
            this.tlpModalSocio.ResumeLayout(false);
            this.tlpModalSocio.PerformLayout();
            this.pnlTelSocio.ResumeLayout(false);
            this.pnlTelSocio.PerformLayout();
            this.pnlFotoSocio.ResumeLayout(false);
            this.pnlHuellaSocio.ResumeLayout(false);
            this.pnlHuellaSocio.PerformLayout();
            this.flpBotonesHuella.ResumeLayout(false);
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
        private System.Windows.Forms.TableLayoutPanel tlpModalSocio;
        private System.Windows.Forms.TableLayoutPanel pnlTelSocio;
        private System.Windows.Forms.FlowLayoutPanel pnlFotoSocio;
        private System.Windows.Forms.TableLayoutPanel pnlHuellaSocio;
        private System.Windows.Forms.FlowLayoutPanel flpBotonesHuella;
    }
}