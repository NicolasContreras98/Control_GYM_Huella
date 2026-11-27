namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmLogin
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.BarraTitulo = new System.Windows.Forms.Panel();
            this.roundedPictureBox1 = new Control_Gym.Capa_de_presentacion.RoundedPictureBox();
            this.lblMinimizar = new System.Windows.Forms.Label();
            this.lblCerrar = new System.Windows.Forms.Label();
            this.pnlCarruselContenedor = new System.Windows.Forms.Panel();
            this.flpCarruselPerfiles = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTituloCarrusel = new System.Windows.Forms.Label();
            this.pnlDatosIngreso = new System.Windows.Forms.Panel();
            this.tlpDatosIngreso = new System.Windows.Forms.TableLayoutPanel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.lblOlvideContrasena = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlOverlayRecuperar = new System.Windows.Forms.Panel();
            this.pnlModalRecuperar = new System.Windows.Forms.Panel();
            this.pnlPaso2 = new System.Windows.Forms.Panel();
            this.btnRestablecerPass = new System.Windows.Forms.Button();
            this.txtConfirmarPass = new System.Windows.Forms.TextBox();
            this.lblConfirmarPass = new System.Windows.Forms.Label();
            this.txtNuevaPass = new System.Windows.Forms.TextBox();
            this.lblNuevaPass = new System.Windows.Forms.Label();
            this.txtCodigoVerificacion = new System.Windows.Forms.TextBox();
            this.lblCodigoRec = new System.Windows.Forms.Label();
            this.lblInfoCorreoEnviado = new System.Windows.Forms.Label();
            this.pnlPaso1 = new System.Windows.Forms.Panel();
            this.btnEnviarCodigo = new System.Windows.Forms.Button();
            this.txtDatoRecuperacion = new System.Windows.Forms.TextBox();
            this.lblDatoRec = new System.Windows.Forms.Label();
            this.lblSubtituloRecuperar = new System.Windows.Forms.Label();
            this.lblTituloRecuperar = new System.Windows.Forms.Label();
            this.lblCerrarModalRec = new System.Windows.Forms.Label();
            this.BarraTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roundedPictureBox1)).BeginInit();
            this.pnlCarruselContenedor.SuspendLayout();
            this.pnlDatosIngreso.SuspendLayout();
            this.tlpDatosIngreso.SuspendLayout();
            this.pnlOverlayRecuperar.SuspendLayout();
            this.pnlModalRecuperar.SuspendLayout();
            this.pnlPaso2.SuspendLayout();
            this.pnlPaso1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BarraTitulo
            // 
            this.BarraTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.BarraTitulo.Controls.Add(this.roundedPictureBox1);
            this.BarraTitulo.Controls.Add(this.lblMinimizar);
            this.BarraTitulo.Controls.Add(this.lblCerrar);
            this.BarraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.BarraTitulo.Location = new System.Drawing.Point(0, 0);
            this.BarraTitulo.Name = "BarraTitulo";
            this.BarraTitulo.Size = new System.Drawing.Size(1000, 63);
            this.BarraTitulo.TabIndex = 0;
            // 
            // roundedPictureBox1
            // 
            this.roundedPictureBox1.CornerRadius = 20;
            this.roundedPictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("roundedPictureBox1.ErrorImage")));
            this.roundedPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("roundedPictureBox1.Image")));
            this.roundedPictureBox1.Location = new System.Drawing.Point(35, 4);
            this.roundedPictureBox1.Name = "roundedPictureBox1";
            this.roundedPictureBox1.Size = new System.Drawing.Size(72, 54);
            this.roundedPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.roundedPictureBox1.TabIndex = 21;
            this.roundedPictureBox1.TabStop = false;
            // 
            // lblMinimizar
            // 
            this.lblMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMinimizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMinimizar.ForeColor = System.Drawing.Color.White;
            this.lblMinimizar.Location = new System.Drawing.Point(904, 15);
            this.lblMinimizar.Name = "lblMinimizar";
            this.lblMinimizar.Size = new System.Drawing.Size(35, 31);
            this.lblMinimizar.TabIndex = 22;
            this.lblMinimizar.Text = "🗕";
            this.lblMinimizar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMinimizar.Click += new System.EventHandler(this.iconminimizar_Click);
            // 
            // lblCerrar
            // 
            this.lblCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCerrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCerrar.ForeColor = System.Drawing.Color.White;
            this.lblCerrar.Location = new System.Drawing.Point(945, 15);
            this.lblCerrar.Name = "lblCerrar";
            this.lblCerrar.Size = new System.Drawing.Size(35, 31);
            this.lblCerrar.TabIndex = 23;
            this.lblCerrar.Text = "❌";
            this.lblCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCerrar.Click += new System.EventHandler(this.iconcerrar_Click);
            // 
            // pnlCarruselContenedor
            // 
            this.pnlCarruselContenedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCarruselContenedor.Controls.Add(this.flpCarruselPerfiles);
            this.pnlCarruselContenedor.Controls.Add(this.lblTituloCarrusel);
            this.pnlCarruselContenedor.Location = new System.Drawing.Point(130, 80);
            this.pnlCarruselContenedor.Name = "pnlCarruselContenedor";
            this.pnlCarruselContenedor.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlCarruselContenedor.Size = new System.Drawing.Size(740, 275);
            this.pnlCarruselContenedor.TabIndex = 1;
            // 
            // flpCarruselPerfiles
            // 
            this.flpCarruselPerfiles.AutoScroll = true;
            this.flpCarruselPerfiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCarruselPerfiles.Location = new System.Drawing.Point(12, 36);
            this.flpCarruselPerfiles.Name = "flpCarruselPerfiles";
            this.flpCarruselPerfiles.Padding = new System.Windows.Forms.Padding(4);
            this.flpCarruselPerfiles.Size = new System.Drawing.Size(714, 229);
            this.flpCarruselPerfiles.TabIndex = 1;
            this.flpCarruselPerfiles.WrapContents = false;
            // 
            // lblTituloCarrusel
            // 
            this.lblTituloCarrusel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCarrusel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloCarrusel.Location = new System.Drawing.Point(12, 8);
            this.lblTituloCarrusel.Name = "lblTituloCarrusel";
            this.lblTituloCarrusel.Size = new System.Drawing.Size(714, 28);
            this.lblTituloCarrusel.TabIndex = 0;
            this.lblTituloCarrusel.Text = "⚡ ACCESO RÁPIDO (Haz clic en tu perfil)";
            // 
            // pnlDatosIngreso
            // 
            this.pnlDatosIngreso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDatosIngreso.Controls.Add(this.tlpDatosIngreso);
            this.pnlDatosIngreso.Controls.Add(this.label1);
            this.pnlDatosIngreso.Location = new System.Drawing.Point(130, 375);
            this.pnlDatosIngreso.Name = "pnlDatosIngreso";
            this.pnlDatosIngreso.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlDatosIngreso.Size = new System.Drawing.Size(740, 295);
            this.pnlDatosIngreso.TabIndex = 2;
            // 
            // tlpDatosIngreso
            // 
            this.tlpDatosIngreso.BackColor = System.Drawing.Color.Transparent;
            this.tlpDatosIngreso.ColumnCount = 2;
            this.tlpDatosIngreso.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpDatosIngreso.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpDatosIngreso.Controls.Add(this.lblEmail, 0, 0);
            this.tlpDatosIngreso.Controls.Add(this.txtEmail, 1, 0);
            this.tlpDatosIngreso.Controls.Add(this.lblContraseña, 0, 1);
            this.tlpDatosIngreso.Controls.Add(this.txtContraseña, 1, 1);
            this.tlpDatosIngreso.Controls.Add(this.btnIniciarSesion, 1, 2);
            this.tlpDatosIngreso.Controls.Add(this.lblOlvideContrasena, 1, 3);
            this.tlpDatosIngreso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDatosIngreso.Location = new System.Drawing.Point(12, 36);
            this.tlpDatosIngreso.Name = "tlpDatosIngreso";
            this.tlpDatosIngreso.RowCount = 4;
            this.tlpDatosIngreso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpDatosIngreso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpDatosIngreso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpDatosIngreso.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpDatosIngreso.Size = new System.Drawing.Size(714, 249);
            this.tlpDatosIngreso.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(155, 26);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(70, 16);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "📧 Correo :";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Location = new System.Drawing.Point(231, 23);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 3, 25, 3);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(458, 22);
            this.txtEmail.TabIndex = 1;
            this.txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmail.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmail_KeyPress);
            // 
            // lblContraseña
            // 
            this.lblContraseña.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Location = new System.Drawing.Point(128, 95);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(97, 16);
            this.lblContraseña.TabIndex = 2;
            this.lblContraseña.Text = "🔑 Contraseña :";
            // 
            // txtContraseña
            // 
            this.txtContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContraseña.Location = new System.Drawing.Point(231, 92);
            this.txtContraseña.Margin = new System.Windows.Forms.Padding(3, 3, 25, 3);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.PasswordChar = '●';
            this.txtContraseña.Size = new System.Drawing.Size(458, 22);
            this.txtContraseña.TabIndex = 3;
            this.txtContraseña.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtContraseña.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContraseñaEmpleado_KeyPress);
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIniciarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIniciarSesion.FlatAppearance.BorderSize = 0;
            this.btnIniciarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciarSesion.Location = new System.Drawing.Point(231, 145);
            this.btnIniciarSesion.Margin = new System.Windows.Forms.Padding(3, 3, 25, 3);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(458, 50);
            this.btnIniciarSesion.TabIndex = 5;
            this.btnIniciarSesion.Text = "🚀 INICIAR SESIÓN";
            this.btnIniciarSesion.UseVisualStyleBackColor = false;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // lblOlvideContrasena
            // 
            this.lblOlvideContrasena.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblOlvideContrasena.AutoSize = true;
            this.lblOlvideContrasena.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblOlvideContrasena.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lblOlvideContrasena.Location = new System.Drawing.Point(477, 214);
            this.lblOlvideContrasena.Margin = new System.Windows.Forms.Padding(3, 0, 25, 0);
            this.lblOlvideContrasena.Name = "lblOlvideContrasena";
            this.lblOlvideContrasena.Size = new System.Drawing.Size(212, 23);
            this.lblOlvideContrasena.TabIndex = 4;
            this.lblOlvideContrasena.Text = "¿Olvidaste tu contraseña?";
            this.lblOlvideContrasena.Click += new System.EventHandler(this.lblOlvideContrasena_Click);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(714, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "🔐 INGRESAR AL SISTEMA";
            // 
            // pnlOverlayRecuperar
            // 
            this.pnlOverlayRecuperar.Controls.Add(this.pnlModalRecuperar);
            this.pnlOverlayRecuperar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverlayRecuperar.Location = new System.Drawing.Point(0, 63);
            this.pnlOverlayRecuperar.Name = "pnlOverlayRecuperar";
            this.pnlOverlayRecuperar.Size = new System.Drawing.Size(1000, 637);
            this.pnlOverlayRecuperar.TabIndex = 10;
            this.pnlOverlayRecuperar.Visible = false;
            // 
            // pnlModalRecuperar
            // 
            this.pnlModalRecuperar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModalRecuperar.Controls.Add(this.pnlPaso2);
            this.pnlModalRecuperar.Controls.Add(this.pnlPaso1);
            this.pnlModalRecuperar.Controls.Add(this.lblSubtituloRecuperar);
            this.pnlModalRecuperar.Controls.Add(this.lblTituloRecuperar);
            this.pnlModalRecuperar.Controls.Add(this.lblCerrarModalRec);
            this.pnlModalRecuperar.Location = new System.Drawing.Point(260, 75);
            this.pnlModalRecuperar.Name = "pnlModalRecuperar";
            this.pnlModalRecuperar.Padding = new System.Windows.Forms.Padding(25);
            this.pnlModalRecuperar.Size = new System.Drawing.Size(480, 460);
            this.pnlModalRecuperar.TabIndex = 0;
            // 
            // pnlPaso2
            // 
            this.pnlPaso2.Controls.Add(this.btnRestablecerPass);
            this.pnlPaso2.Controls.Add(this.txtConfirmarPass);
            this.pnlPaso2.Controls.Add(this.lblConfirmarPass);
            this.pnlPaso2.Controls.Add(this.txtNuevaPass);
            this.pnlPaso2.Controls.Add(this.lblNuevaPass);
            this.pnlPaso2.Controls.Add(this.txtCodigoVerificacion);
            this.pnlPaso2.Controls.Add(this.lblCodigoRec);
            this.pnlPaso2.Controls.Add(this.lblInfoCorreoEnviado);
            this.pnlPaso2.Location = new System.Drawing.Point(25, 108);
            this.pnlPaso2.Name = "pnlPaso2";
            this.pnlPaso2.Size = new System.Drawing.Size(428, 330);
            this.pnlPaso2.TabIndex = 4;
            this.pnlPaso2.Visible = false;
            // 
            // btnRestablecerPass
            // 
            this.btnRestablecerPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnRestablecerPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestablecerPass.FlatAppearance.BorderSize = 0;
            this.btnRestablecerPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestablecerPass.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRestablecerPass.ForeColor = System.Drawing.Color.White;
            this.btnRestablecerPass.Location = new System.Drawing.Point(3, 255);
            this.btnRestablecerPass.Name = "btnRestablecerPass";
            this.btnRestablecerPass.Size = new System.Drawing.Size(420, 48);
            this.btnRestablecerPass.TabIndex = 7;
            this.btnRestablecerPass.Text = "💾 Guardar Nueva Contraseña";
            this.btnRestablecerPass.UseVisualStyleBackColor = false;
            this.btnRestablecerPass.Click += new System.EventHandler(this.btnRestablecerPass_Click);
            // 
            // txtConfirmarPass
            // 
            this.txtConfirmarPass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtConfirmarPass.Location = new System.Drawing.Point(3, 206);
            this.txtConfirmarPass.Name = "txtConfirmarPass";
            this.txtConfirmarPass.PasswordChar = '●';
            this.txtConfirmarPass.Size = new System.Drawing.Size(420, 32);
            this.txtConfirmarPass.TabIndex = 6;
            // 
            // lblConfirmarPass
            // 
            this.lblConfirmarPass.AutoSize = true;
            this.lblConfirmarPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblConfirmarPass.Location = new System.Drawing.Point(3, 180);
            this.lblConfirmarPass.Name = "lblConfirmarPass";
            this.lblConfirmarPass.Size = new System.Drawing.Size(220, 23);
            this.lblConfirmarPass.TabIndex = 5;
            this.lblConfirmarPass.Text = "🔒 Confirmar Contraseña:";
            // 
            // txtNuevaPass
            // 
            this.txtNuevaPass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNuevaPass.Location = new System.Drawing.Point(3, 140);
            this.txtNuevaPass.Name = "txtNuevaPass";
            this.txtNuevaPass.PasswordChar = '●';
            this.txtNuevaPass.Size = new System.Drawing.Size(420, 32);
            this.txtNuevaPass.TabIndex = 4;
            // 
            // lblNuevaPass
            // 
            this.lblNuevaPass.AutoSize = true;
            this.lblNuevaPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNuevaPass.Location = new System.Drawing.Point(3, 114);
            this.lblNuevaPass.Name = "lblNuevaPass";
            this.lblNuevaPass.Size = new System.Drawing.Size(188, 23);
            this.lblNuevaPass.TabIndex = 3;
            this.lblNuevaPass.Text = "🔑 Nueva Contraseña:";
            // 
            // txtCodigoVerificacion
            // 
            this.txtCodigoVerificacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtCodigoVerificacion.Location = new System.Drawing.Point(3, 72);
            this.txtCodigoVerificacion.MaxLength = 6;
            this.txtCodigoVerificacion.Name = "txtCodigoVerificacion";
            this.txtCodigoVerificacion.Size = new System.Drawing.Size(420, 34);
            this.txtCodigoVerificacion.TabIndex = 2;
            this.txtCodigoVerificacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCodigoRec
            // 
            this.lblCodigoRec.AutoSize = true;
            this.lblCodigoRec.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCodigoRec.Location = new System.Drawing.Point(3, 46);
            this.lblCodigoRec.Name = "lblCodigoRec";
            this.lblCodigoRec.Size = new System.Drawing.Size(203, 23);
            this.lblCodigoRec.TabIndex = 1;
            this.lblCodigoRec.Text = "🔢 Código de 6 dígitos:";
            // 
            // lblInfoCorreoEnviado
            // 
            this.lblInfoCorreoEnviado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInfoCorreoEnviado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblInfoCorreoEnviado.Location = new System.Drawing.Point(3, 4);
            this.lblInfoCorreoEnviado.Name = "lblInfoCorreoEnviado";
            this.lblInfoCorreoEnviado.Size = new System.Drawing.Size(420, 36);
            this.lblInfoCorreoEnviado.TabIndex = 0;
            this.lblInfoCorreoEnviado.Text = "✅ Código enviado.";
            // 
            // pnlPaso1
            // 
            this.pnlPaso1.Controls.Add(this.btnEnviarCodigo);
            this.pnlPaso1.Controls.Add(this.txtDatoRecuperacion);
            this.pnlPaso1.Controls.Add(this.lblDatoRec);
            this.pnlPaso1.Location = new System.Drawing.Point(25, 115);
            this.pnlPaso1.Name = "pnlPaso1";
            this.pnlPaso1.Size = new System.Drawing.Size(428, 170);
            this.pnlPaso1.TabIndex = 3;
            // 
            // btnEnviarCodigo
            // 
            this.btnEnviarCodigo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviarCodigo.FlatAppearance.BorderSize = 0;
            this.btnEnviarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarCodigo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnEnviarCodigo.Location = new System.Drawing.Point(3, 95);
            this.btnEnviarCodigo.Name = "btnEnviarCodigo";
            this.btnEnviarCodigo.Size = new System.Drawing.Size(420, 46);
            this.btnEnviarCodigo.TabIndex = 2;
            this.btnEnviarCodigo.Text = "📨 Enviar Código al Correo";
            this.btnEnviarCodigo.Click += new System.EventHandler(this.btnEnviarCodigo_Click);
            // 
            // txtDatoRecuperacion
            // 
            this.txtDatoRecuperacion.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtDatoRecuperacion.Location = new System.Drawing.Point(3, 40);
            this.txtDatoRecuperacion.Name = "txtDatoRecuperacion";
            this.txtDatoRecuperacion.Size = new System.Drawing.Size(420, 34);
            this.txtDatoRecuperacion.TabIndex = 1;
            // 
            // lblDatoRec
            // 
            this.lblDatoRec.AutoSize = true;
            this.lblDatoRec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDatoRec.Location = new System.Drawing.Point(3, 10);
            this.lblDatoRec.Name = "lblDatoRec";
            this.lblDatoRec.Size = new System.Drawing.Size(191, 23);
            this.lblDatoRec.TabIndex = 0;
            this.lblDatoRec.Text = "📧 Correo Electrónico:";
            // 
            // lblSubtituloRecuperar
            // 
            this.lblSubtituloRecuperar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtituloRecuperar.Location = new System.Drawing.Point(25, 58);
            this.lblSubtituloRecuperar.Name = "lblSubtituloRecuperar";
            this.lblSubtituloRecuperar.Size = new System.Drawing.Size(425, 42);
            this.lblSubtituloRecuperar.TabIndex = 2;
            this.lblSubtituloRecuperar.Text = "Ingresa el correo electrónico registrado en tu perfil y te enviaremos un código d" +
    "e verificación.";
            // 
            // lblTituloRecuperar
            // 
            this.lblTituloRecuperar.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTituloRecuperar.Location = new System.Drawing.Point(25, 20);
            this.lblTituloRecuperar.Name = "lblTituloRecuperar";
            this.lblTituloRecuperar.Size = new System.Drawing.Size(400, 32);
            this.lblTituloRecuperar.TabIndex = 1;
            this.lblTituloRecuperar.Text = "🔐 Recuperar Contraseña";
            // 
            // lblCerrarModalRec
            // 
            this.lblCerrarModalRec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCerrarModalRec.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCerrarModalRec.Location = new System.Drawing.Point(435, 10);
            this.lblCerrarModalRec.Name = "lblCerrarModalRec";
            this.lblCerrarModalRec.Size = new System.Drawing.Size(32, 32);
            this.lblCerrarModalRec.TabIndex = 0;
            this.lblCerrarModalRec.Text = "✖";
            this.lblCerrarModalRec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCerrarModalRec.Click += new System.EventHandler(this.lblCerrarModalRec_Click);
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlOverlayRecuperar);
            this.Controls.Add(this.pnlDatosIngreso);
            this.Controls.Add(this.pnlCarruselContenedor);
            this.Controls.Add(this.BarraTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🔐 Acceso al Sistema";
            this.BarraTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roundedPictureBox1)).EndInit();
            this.pnlCarruselContenedor.ResumeLayout(false);
            this.pnlDatosIngreso.ResumeLayout(false);
            this.tlpDatosIngreso.ResumeLayout(false);
            this.tlpDatosIngreso.PerformLayout();
            this.pnlOverlayRecuperar.ResumeLayout(false);
            this.pnlModalRecuperar.ResumeLayout(false);
            this.pnlPaso2.ResumeLayout(false);
            this.pnlPaso2.PerformLayout();
            this.pnlPaso1.ResumeLayout(false);
            this.pnlPaso1.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel BarraTitulo;
        private RoundedPictureBox roundedPictureBox1;
        private System.Windows.Forms.Label lblMinimizar;
        private System.Windows.Forms.Label lblCerrar;
        private System.Windows.Forms.Panel pnlCarruselContenedor;
        private System.Windows.Forms.Label lblTituloCarrusel;
        private System.Windows.Forms.FlowLayoutPanel flpCarruselPerfiles;
        private System.Windows.Forms.TableLayoutPanel tlpDatosIngreso;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.Label lblOlvideContrasena;
        private System.Windows.Forms.Button btnIniciarSesion;
        private System.Windows.Forms.Panel pnlOverlayRecuperar;
        private System.Windows.Forms.Panel pnlModalRecuperar;
        private System.Windows.Forms.Label lblCerrarModalRec;
        private System.Windows.Forms.Label lblTituloRecuperar;
        private System.Windows.Forms.Label lblSubtituloRecuperar;
        private System.Windows.Forms.Panel pnlPaso1;
        private System.Windows.Forms.Label lblDatoRec;
        private System.Windows.Forms.TextBox txtDatoRecuperacion;
        private System.Windows.Forms.Button btnEnviarCodigo;
        private System.Windows.Forms.Panel pnlPaso2;
        private System.Windows.Forms.Label lblInfoCorreoEnviado;
        private System.Windows.Forms.Label lblCodigoRec;
        private System.Windows.Forms.TextBox txtCodigoVerificacion;
        private System.Windows.Forms.Label lblNuevaPass;
        private System.Windows.Forms.TextBox txtNuevaPass;
        private System.Windows.Forms.Label lblConfirmarPass;
        private System.Windows.Forms.TextBox txtConfirmarPass;
        private System.Windows.Forms.Button btnRestablecerPass;
        private System.Windows.Forms.Panel pnlDatosIngreso;
        private System.Windows.Forms.Label label1;
    }
}