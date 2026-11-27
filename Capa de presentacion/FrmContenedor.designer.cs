namespace Control_Gym
{
    partial class FrmContenedor
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmContenedor));
            this.MenuVertical = new System.Windows.Forms.Panel();
            this.tlpMenuLateral = new System.Windows.Forms.TableLayoutPanel();
            this.tlpBotonesMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnAcceso = new System.Windows.Forms.Button();
            this.btnSocios = new System.Windows.Forms.Button();
            this.btnMembresias = new System.Windows.Forms.Button();
            this.btnAsistencia = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnVentas = new System.Windows.Forms.Button();
            this.btnAdministracion = new System.Windows.Forms.Button();
            this.btnCaja = new System.Windows.Forms.Button();
            this.tlpPiePerfil = new System.Windows.Forms.TableLayoutPanel();
            this.lblMiPerfil = new System.Windows.Forms.Label();
            this.lblCambiarPerfil = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BarraTitulo = new System.Windows.Forms.Panel();
            this.flpDatosUsuario = new System.Windows.Forms.FlowLayoutPanel();
            this.lbluser = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelNombre = new System.Windows.Forms.Label();
            this.lblusuario = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.labelRol = new System.Windows.Forms.Label();
            this.lblFechaActual = new System.Windows.Forms.Label();
            this.lblMinimizar = new System.Windows.Forms.Label();
            this.lblCerrar = new System.Windows.Forms.Label();
            this.lblRestaurar = new System.Windows.Forms.Label();
            this.lblMaximizar = new System.Windows.Forms.Label();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.timerFechaHora = new System.Windows.Forms.Timer(this.components);
            this.roundedPictureBox1 = new Control_Gym.Capa_de_presentacion.RoundedPictureBox();
            this.MenuVertical.SuspendLayout();
            this.tlpMenuLateral.SuspendLayout();
            this.tlpBotonesMenu.SuspendLayout();
            this.tlpPiePerfil.SuspendLayout();
            this.BarraTitulo.SuspendLayout();
            this.flpDatosUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roundedPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // MenuVertical
            // 
            this.MenuVertical.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.MenuVertical.Controls.Add(this.tlpMenuLateral);
            this.MenuVertical.Dock = System.Windows.Forms.DockStyle.Left;
            this.MenuVertical.Location = new System.Drawing.Point(0, 0);
            this.MenuVertical.Name = "MenuVertical";
            this.MenuVertical.Size = new System.Drawing.Size(315, 768);
            this.MenuVertical.TabIndex = 0;
            // 
            // tlpMenuLateral
            // 
            this.tlpMenuLateral.BackColor = System.Drawing.Color.Transparent;
            this.tlpMenuLateral.ColumnCount = 1;
            this.tlpMenuLateral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMenuLateral.Controls.Add(this.roundedPictureBox1, 0, 0);
            this.tlpMenuLateral.Controls.Add(this.tlpBotonesMenu, 0, 2);
            this.tlpMenuLateral.Controls.Add(this.tlpPiePerfil, 0, 3);
            this.tlpMenuLateral.Controls.Add(this.label1, 0, 1);
            this.tlpMenuLateral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMenuLateral.Location = new System.Drawing.Point(0, 0);
            this.tlpMenuLateral.Margin = new System.Windows.Forms.Padding(2);
            this.tlpMenuLateral.Name = "tlpMenuLateral";
            this.tlpMenuLateral.RowCount = 4;
            this.tlpMenuLateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpMenuLateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tlpMenuLateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMenuLateral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpMenuLateral.Size = new System.Drawing.Size(315, 768);
            this.tlpMenuLateral.TabIndex = 30;
            // 
            // tlpBotonesMenu
            // 
            this.tlpBotonesMenu.ColumnCount = 1;
            this.tlpBotonesMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBotonesMenu.Controls.Add(this.btnAcceso, 0, 0);
            this.tlpBotonesMenu.Controls.Add(this.btnSocios, 0, 1);
            this.tlpBotonesMenu.Controls.Add(this.btnMembresias, 0, 2);
            this.tlpBotonesMenu.Controls.Add(this.btnAsistencia, 0, 3);
            this.tlpBotonesMenu.Controls.Add(this.btnConfiguracion, 0, 7);
            this.tlpBotonesMenu.Controls.Add(this.btnVentas, 0, 4);
            this.tlpBotonesMenu.Controls.Add(this.btnAdministracion, 0, 6);
            this.tlpBotonesMenu.Controls.Add(this.btnCaja, 0, 5);
            this.tlpBotonesMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBotonesMenu.Location = new System.Drawing.Point(2, 122);
            this.tlpBotonesMenu.Margin = new System.Windows.Forms.Padding(2);
            this.tlpBotonesMenu.Name = "tlpBotonesMenu";
            this.tlpBotonesMenu.RowCount = 8;
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tlpBotonesMenu.Size = new System.Drawing.Size(311, 552);
            this.tlpBotonesMenu.TabIndex = 22;
            // 
            // btnAcceso
            // 
            this.btnAcceso.BackColor = System.Drawing.Color.Transparent;
            this.btnAcceso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAcceso.FlatAppearance.BorderSize = 0;
            this.btnAcceso.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnAcceso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceso.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcceso.ForeColor = System.Drawing.Color.White;
            this.btnAcceso.Location = new System.Drawing.Point(3, 3);
            this.btnAcceso.Name = "btnAcceso";
            this.btnAcceso.Size = new System.Drawing.Size(305, 63);
            this.btnAcceso.TabIndex = 26;
            this.btnAcceso.Text = "   👆 ACCESO";
            this.btnAcceso.UseVisualStyleBackColor = false;
            this.btnAcceso.Click += new System.EventHandler(this.btnVerificacion_Click);
            // 
            // btnSocios
            // 
            this.btnSocios.BackColor = System.Drawing.Color.Transparent;
            this.btnSocios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSocios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSocios.FlatAppearance.BorderSize = 0;
            this.btnSocios.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSocios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnSocios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSocios.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSocios.ForeColor = System.Drawing.Color.White;
            this.btnSocios.Location = new System.Drawing.Point(3, 72);
            this.btnSocios.Name = "btnSocios";
            this.btnSocios.Size = new System.Drawing.Size(305, 63);
            this.btnSocios.TabIndex = 0;
            this.btnSocios.Text = "   👥 SOCIOS";
            this.btnSocios.UseVisualStyleBackColor = false;
            this.btnSocios.Click += new System.EventHandler(this.btnSocios_Click);
            // 
            // btnMembresias
            // 
            this.btnMembresias.BackColor = System.Drawing.Color.Transparent;
            this.btnMembresias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMembresias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMembresias.FlatAppearance.BorderSize = 0;
            this.btnMembresias.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnMembresias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembresias.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMembresias.ForeColor = System.Drawing.Color.White;
            this.btnMembresias.Location = new System.Drawing.Point(3, 141);
            this.btnMembresias.Name = "btnMembresias";
            this.btnMembresias.Size = new System.Drawing.Size(305, 63);
            this.btnMembresias.TabIndex = 1;
            this.btnMembresias.Text = "   🎫 MEMBRESÍAS";
            this.btnMembresias.UseVisualStyleBackColor = false;
            this.btnMembresias.Click += new System.EventHandler(this.btnMembresias_Click);
            // 
            // btnAsistencia
            // 
            this.btnAsistencia.BackColor = System.Drawing.Color.Transparent;
            this.btnAsistencia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAsistencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAsistencia.FlatAppearance.BorderSize = 0;
            this.btnAsistencia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnAsistencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAsistencia.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAsistencia.ForeColor = System.Drawing.Color.White;
            this.btnAsistencia.Location = new System.Drawing.Point(3, 210);
            this.btnAsistencia.Name = "btnAsistencia";
            this.btnAsistencia.Size = new System.Drawing.Size(305, 63);
            this.btnAsistencia.TabIndex = 27;
            this.btnAsistencia.Text = "   📅 ASISTENCIA";
            this.btnAsistencia.UseVisualStyleBackColor = false;
            this.btnAsistencia.Click += new System.EventHandler(this.btnAsistencia_Click);
            // 
            // btnConfiguracion
            // 
            this.btnConfiguracion.BackColor = System.Drawing.Color.Transparent;
            this.btnConfiguracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfiguracion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConfiguracion.FlatAppearance.BorderSize = 0;
            this.btnConfiguracion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfiguracion.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfiguracion.ForeColor = System.Drawing.Color.White;
            this.btnConfiguracion.Location = new System.Drawing.Point(3, 486);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(305, 63);
            this.btnConfiguracion.TabIndex = 28;
            this.btnConfiguracion.Text = "   ⚙️ CONFIGURACIÓN";
            this.btnConfiguracion.UseVisualStyleBackColor = false;
            this.btnConfiguracion.Click += new System.EventHandler(this.btnAjustes_Click);
            // 
            // btnVentas
            // 
            this.btnVentas.BackColor = System.Drawing.Color.Transparent;
            this.btnVentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVentas.FlatAppearance.BorderSize = 0;
            this.btnVentas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVentas.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVentas.ForeColor = System.Drawing.Color.White;
            this.btnVentas.Location = new System.Drawing.Point(3, 279);
            this.btnVentas.Name = "btnVentas";
            this.btnVentas.Size = new System.Drawing.Size(305, 63);
            this.btnVentas.TabIndex = 2;
            this.btnVentas.Text = "   🛒 VENTAS";
            this.btnVentas.UseVisualStyleBackColor = false;
            this.btnVentas.Click += new System.EventHandler(this.btnVentas_Click);
            // 
            // btnAdministracion
            // 
            this.btnAdministracion.BackColor = System.Drawing.Color.Transparent;
            this.btnAdministracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdministracion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdministracion.FlatAppearance.BorderSize = 0;
            this.btnAdministracion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnAdministracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministracion.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdministracion.ForeColor = System.Drawing.Color.White;
            this.btnAdministracion.Location = new System.Drawing.Point(3, 417);
            this.btnAdministracion.Name = "btnAdministracion";
            this.btnAdministracion.Size = new System.Drawing.Size(305, 63);
            this.btnAdministracion.TabIndex = 4;
            this.btnAdministracion.Text = "   💼 ADMINISTRACIÓN";
            this.btnAdministracion.UseVisualStyleBackColor = false;
            this.btnAdministracion.Click += new System.EventHandler(this.btnAdministracion_Click);
            // 
            // btnCaja
            // 
            this.btnCaja.BackColor = System.Drawing.Color.Transparent;
            this.btnCaja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCaja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaja.FlatAppearance.BorderSize = 0;
            this.btnCaja.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnCaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaja.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCaja.ForeColor = System.Drawing.Color.White;
            this.btnCaja.Location = new System.Drawing.Point(3, 348);
            this.btnCaja.Name = "btnCaja";
            this.btnCaja.Size = new System.Drawing.Size(305, 63);
            this.btnCaja.TabIndex = 3;
            this.btnCaja.Text = "   💰 CAJA";
            this.btnCaja.UseVisualStyleBackColor = false;
            this.btnCaja.Click += new System.EventHandler(this.btnCaja_Click);
            // 
            // tlpPiePerfil
            // 
            this.tlpPiePerfil.ColumnCount = 2;
            this.tlpPiePerfil.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPiePerfil.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPiePerfil.Controls.Add(this.lblMiPerfil, 0, 0);
            this.tlpPiePerfil.Controls.Add(this.lblCambiarPerfil, 1, 0);
            this.tlpPiePerfil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPiePerfil.Location = new System.Drawing.Point(2, 678);
            this.tlpPiePerfil.Margin = new System.Windows.Forms.Padding(2);
            this.tlpPiePerfil.Name = "tlpPiePerfil";
            this.tlpPiePerfil.RowCount = 1;
            this.tlpPiePerfil.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPiePerfil.Size = new System.Drawing.Size(311, 88);
            this.tlpPiePerfil.TabIndex = 23;
            // 
            // lblMiPerfil
            // 
            this.lblMiPerfil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMiPerfil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMiPerfil.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblMiPerfil.ForeColor = System.Drawing.Color.White;
            this.lblMiPerfil.Location = new System.Drawing.Point(3, 0);
            this.lblMiPerfil.Name = "lblMiPerfil";
            this.lblMiPerfil.Size = new System.Drawing.Size(149, 88);
            this.lblMiPerfil.TabIndex = 1;
            this.lblMiPerfil.Text = "Mi perfil";
            this.lblMiPerfil.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMiPerfil.Click += new System.EventHandler(this.lblMiPerfil_Click);
            // 
            // lblCambiarPerfil
            // 
            this.lblCambiarPerfil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCambiarPerfil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCambiarPerfil.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblCambiarPerfil.ForeColor = System.Drawing.Color.White;
            this.lblCambiarPerfil.Location = new System.Drawing.Point(158, 0);
            this.lblCambiarPerfil.Name = "lblCambiarPerfil";
            this.lblCambiarPerfil.Size = new System.Drawing.Size(150, 88);
            this.lblCambiarPerfil.TabIndex = 0;
            this.lblCambiarPerfil.Text = "Cambiar perfil";
            this.lblCambiarPerfil.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCambiarPerfil.Click += new System.EventHandler(this.lblCambiarPerfil_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 105);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(315, 15);
            this.label1.TabIndex = 21;
            this.label1.Text = "_____________________________________________________________";
            // 
            // BarraTitulo
            // 
            this.BarraTitulo.BackColor = System.Drawing.Color.OrangeRed;
            this.BarraTitulo.Controls.Add(this.flpDatosUsuario);
            this.BarraTitulo.Controls.Add(this.lblFechaActual);
            this.BarraTitulo.Controls.Add(this.lblMinimizar);
            this.BarraTitulo.Controls.Add(this.lblCerrar);
            this.BarraTitulo.Controls.Add(this.lblRestaurar);
            this.BarraTitulo.Controls.Add(this.lblMaximizar);
            this.BarraTitulo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BarraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.BarraTitulo.Location = new System.Drawing.Point(315, 0);
            this.BarraTitulo.Name = "BarraTitulo";
            this.BarraTitulo.Size = new System.Drawing.Size(1051, 45);
            this.BarraTitulo.TabIndex = 1;
            this.BarraTitulo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BarraTitulo_MouseDown);
            // 
            // flpDatosUsuario
            // 
            this.flpDatosUsuario.AutoSize = true;
            this.flpDatosUsuario.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpDatosUsuario.Controls.Add(this.lbluser);
            this.flpDatosUsuario.Controls.Add(this.label4);
            this.flpDatosUsuario.Controls.Add(this.labelNombre);
            this.flpDatosUsuario.Controls.Add(this.lblusuario);
            this.flpDatosUsuario.Controls.Add(this.label5);
            this.flpDatosUsuario.Controls.Add(this.labelRol);
            this.flpDatosUsuario.Cursor = System.Windows.Forms.Cursors.Default;
            this.flpDatosUsuario.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpDatosUsuario.Location = new System.Drawing.Point(540, 8);
            this.flpDatosUsuario.Margin = new System.Windows.Forms.Padding(0);
            this.flpDatosUsuario.Name = "flpDatosUsuario";
            this.flpDatosUsuario.Padding = new System.Windows.Forms.Padding(4, 5, 4, 2);
            this.flpDatosUsuario.Size = new System.Drawing.Size(390, 29);
            this.flpDatosUsuario.TabIndex = 30;
            this.flpDatosUsuario.WrapContents = false;
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbluser.ForeColor = System.Drawing.Color.White;
            this.lbluser.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(64, 17);
            this.lbluser.TabIndex = 16;
            this.lbluser.Text = "👤 Perfil";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(12, 17);
            this.label4.TabIndex = 24;
            this.label4.Text = ":";
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNombre.ForeColor = System.Drawing.Color.White;
            this.labelNombre.Margin = new System.Windows.Forms.Padding(0, 2, 18, 0);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(114, 17);
            this.labelNombre.TabIndex = 23;
            this.labelNombre.Text = "Nombre Apellido";
            // 
            // lblusuario
            // 
            this.lblusuario.AutoSize = true;
            this.lblusuario.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblusuario.ForeColor = System.Drawing.Color.White;
            this.lblusuario.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblusuario.Name = "lblusuario";
            this.lblusuario.Size = new System.Drawing.Size(51, 17);
            this.lblusuario.TabIndex = 14;
            this.lblusuario.Text = "🛡️ Rol";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(12, 17);
            this.label5.TabIndex = 25;
            this.label5.Text = ":";
            // 
            // labelRol
            // 
            this.labelRol.AutoSize = true;
            this.labelRol.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRol.ForeColor = System.Drawing.Color.White;
            this.labelRol.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this.labelRol.Name = "labelRol";
            this.labelRol.Size = new System.Drawing.Size(97, 17);
            this.labelRol.TabIndex = 22;
            this.labelRol.Text = "Administrador";
            // 
            // lblFechaActual
            // 
            this.lblFechaActual.AutoSize = true;
            this.lblFechaActual.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaActual.ForeColor = System.Drawing.Color.White;
            this.lblFechaActual.Location = new System.Drawing.Point(20, 8);
            this.lblFechaActual.Name = "lblFechaActual";
            this.lblFechaActual.Size = new System.Drawing.Size(284, 31);
            this.lblFechaActual.TabIndex = 5;
            this.lblFechaActual.Text = "Lunes 7 de agosto | 14:00";
            // 
            // lblMinimizar
            // 
            this.lblMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMinimizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMinimizar.ForeColor = System.Drawing.Color.White;
            this.lblMinimizar.Location = new System.Drawing.Point(945, 8);
            this.lblMinimizar.Name = "lblMinimizar";
            this.lblMinimizar.Size = new System.Drawing.Size(30, 30);
            this.lblMinimizar.TabIndex = 6;
            this.lblMinimizar.Text = "🗕";
            this.lblMinimizar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMinimizar.Click += new System.EventHandler(this.lblMinimizar_Click);
            // 
            // lblCerrar
            // 
            this.lblCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCerrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCerrar.ForeColor = System.Drawing.Color.White;
            this.lblCerrar.Location = new System.Drawing.Point(1015, 8);
            this.lblCerrar.Name = "lblCerrar";
            this.lblCerrar.Size = new System.Drawing.Size(30, 30);
            this.lblCerrar.TabIndex = 7;
            this.lblCerrar.Text = "❌";
            this.lblCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCerrar.Click += new System.EventHandler(this.lblCerrar_Click);
            // 
            // lblRestaurar
            // 
            this.lblRestaurar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblRestaurar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRestaurar.ForeColor = System.Drawing.Color.White;
            this.lblRestaurar.Location = new System.Drawing.Point(980, 8);
            this.lblRestaurar.Name = "lblRestaurar";
            this.lblRestaurar.Size = new System.Drawing.Size(30, 30);
            this.lblRestaurar.TabIndex = 8;
            this.lblRestaurar.Text = "🗗";
            this.lblRestaurar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRestaurar.Visible = false;
            this.lblRestaurar.Click += new System.EventHandler(this.lblRestaurar_Click);
            // 
            // lblMaximizar
            // 
            this.lblMaximizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMaximizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMaximizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMaximizar.ForeColor = System.Drawing.Color.White;
            this.lblMaximizar.Location = new System.Drawing.Point(980, 8);
            this.lblMaximizar.Name = "lblMaximizar";
            this.lblMaximizar.Size = new System.Drawing.Size(30, 30);
            this.lblMaximizar.TabIndex = 9;
            this.lblMaximizar.Text = "🗖";
            this.lblMaximizar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMaximizar.Click += new System.EventHandler(this.lblMaximizar_Click);
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(315, 45);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1051, 723);
            this.panelContenedor.TabIndex = 2;
            // 
            // timerFechaHora
            // 
            this.timerFechaHora.Enabled = true;
            this.timerFechaHora.Interval = 1000;
            this.timerFechaHora.Tick += new System.EventHandler(this.timerFechaHora_Tick);
            // 
            // roundedPictureBox1
            // 
            this.roundedPictureBox1.CornerRadius = 20;
            this.roundedPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("roundedPictureBox1.Image")));
            this.roundedPictureBox1.Location = new System.Drawing.Point(9, 10);
            this.roundedPictureBox1.Margin = new System.Windows.Forms.Padding(9, 10, 9, 3);
            this.roundedPictureBox1.Name = "roundedPictureBox1";
            this.roundedPictureBox1.Size = new System.Drawing.Size(297, 92);
            this.roundedPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.roundedPictureBox1.TabIndex = 20;
            this.roundedPictureBox1.TabStop = false;
            // 
            // FrmContenedor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.BarraTitulo);
            this.Controls.Add(this.MenuVertical);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmContenedor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administracion";
            this.MenuVertical.ResumeLayout(false);
            this.tlpMenuLateral.ResumeLayout(false);
            this.tlpBotonesMenu.ResumeLayout(false);
            this.tlpPiePerfil.ResumeLayout(false);
            this.BarraTitulo.ResumeLayout(false);
            this.BarraTitulo.PerformLayout();
            this.flpDatosUsuario.ResumeLayout(false);
            this.flpDatosUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roundedPictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel MenuVertical;
        private System.Windows.Forms.Panel BarraTitulo;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Label lblMinimizar;
        private System.Windows.Forms.Label lblRestaurar;
        private System.Windows.Forms.Label lblMaximizar;
        private System.Windows.Forms.Label lblCerrar;
        private System.Windows.Forms.Button btnMembresias;
        private System.Windows.Forms.Button btnSocios;
        private System.Windows.Forms.Button btnVentas;
        private System.Windows.Forms.Button btnAdministracion;
        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.Label lblusuario;
        private System.Windows.Forms.Button btnCaja;
        private Capa_de_presentacion.RoundedPictureBox roundedPictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label labelRol;
        private System.Windows.Forms.Button btnAcceso;
        private System.Windows.Forms.Button btnAsistencia;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Label lblMiPerfil;
        private System.Windows.Forms.Label lblCambiarPerfil;
        private System.Windows.Forms.TableLayoutPanel tlpMenuLateral;
        private System.Windows.Forms.TableLayoutPanel tlpBotonesMenu;
        private System.Windows.Forms.TableLayoutPanel tlpPiePerfil;
        private System.Windows.Forms.FlowLayoutPanel flpDatosUsuario;
        private System.Windows.Forms.Label lblFechaActual;
        private System.Windows.Forms.Timer timerFechaHora;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
    }
}