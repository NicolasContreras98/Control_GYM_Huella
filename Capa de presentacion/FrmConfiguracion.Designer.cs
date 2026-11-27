namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmConfiguracion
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnRestablecer = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tlpTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.pnlApariencia = new System.Windows.Forms.Panel();
            this.tlpApariencia = new System.Windows.Forms.TableLayoutPanel();
            this.lblAparienciaTitulo = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.pnlRbModo = new System.Windows.Forms.Panel();
            this.rbModoClaro = new System.Windows.Forms.RadioButton();
            this.rbModoOscuro = new System.Windows.Forms.RadioButton();
            this.lblEnfasis = new System.Windows.Forms.Label();
            this.cbEnfasis = new System.Windows.Forms.ComboBox();
            this.lblFuente = new System.Windows.Forms.Label();
            this.cbFuente = new System.Windows.Forms.ComboBox();
            this.lblTamanio = new System.Windows.Forms.Label();
            this.cbTamanio = new System.Windows.Forms.ComboBox();
            this.lblIniciarEn = new System.Windows.Forms.Label();
            this.cbIniciarEn = new System.Windows.Forms.ComboBox();

            // Modal Recorte de Logo
            this.pnlOverlayRecorte = new System.Windows.Forms.Panel();
            this.pnlModalRecorte = new System.Windows.Forms.Panel();
            this.lblTituloModalRecorte = new System.Windows.Forms.Label();
            this.lblAyudaModalRecorte = new System.Windows.Forms.Label();
            this.visorRecorte = new Control_Gym.Capa_de_presentacion.VisorRecorteLogo();
            this.btnAplicarRecorte = new System.Windows.Forms.Button();
            this.btnCancelarRecorte = new System.Windows.Forms.Button();

            this.lblSonidosAlertas = new System.Windows.Forms.Label();

            this.pnlOverlayRecorte.SuspendLayout();
            this.pnlModalRecorte.SuspendLayout();

            this.Controls.Add(this.pnlOverlayRecorte);

            // Tarjeta Preferencias
            this.pnlPreferencias = new System.Windows.Forms.Panel();
            this.tlpPreferencias = new System.Windows.Forms.TableLayoutPanel();
            this.lblPreferenciasTitulo = new System.Windows.Forms.Label();
            this.lblNombreGimnasio = new System.Windows.Forms.Label();
            this.txtNombreGimnasio = new System.Windows.Forms.TextBox();
            this.lblLogoGimnasio = new System.Windows.Forms.Label();
            this.pnlLogoControles = new System.Windows.Forms.Panel();
            this.pbLogoPreview = new System.Windows.Forms.PictureBox();
            this.btnSeleccionarLogo = new System.Windows.Forms.Button();
            this.btnQuitarLogo = new System.Windows.Forms.Button();
            this.chkActivarSonidos = new System.Windows.Forms.CheckBox();
            this.chkActivarVoz = new System.Windows.Forms.CheckBox();
            this.lblBackupTelegram = new System.Windows.Forms.Label();
            this.pnlBackupBotones = new System.Windows.Forms.Panel();
            this.btnConfigurarTelegram = new System.Windows.Forms.Button();
            this.btnBackupAhora = new System.Windows.Forms.Button();
            this.lblEstadoBackup = new System.Windows.Forms.Label();

            // Tarjeta Seguridad
            this.pnlSeguridad = new System.Windows.Forms.Panel();
            this.tlpSeguridad = new System.Windows.Forms.TableLayoutPanel();
            this.lblSeguridadTitulo = new System.Windows.Forms.Label();
            this.lblVerificacion = new System.Windows.Forms.Label();
            this.pnlRbSeguridad = new System.Windows.Forms.Panel();
            this.rbTeclado = new System.Windows.Forms.RadioButton();
            this.rbHuella = new System.Windows.Forms.RadioButton();
            this.lblLimiteAcceso = new System.Windows.Forms.Label();
            this.cbLimiteAcceso = new System.Windows.Forms.ComboBox();

            // Tarjeta Licencia
            this.pnlLicencia = new System.Windows.Forms.Panel();
            this.tlpLicencia = new System.Windows.Forms.TableLayoutPanel();
            this.lblLicenciaTitulo = new System.Windows.Forms.Label();
            this.lblLicenciaDesc = new System.Windows.Forms.Label();
            this.btnVerEstadoLicencia = new System.Windows.Forms.Button();

            // Modal Licencia
            this.pnlOverlayLicencia = new System.Windows.Forms.Panel();
            this.pnlModalLicencia = new System.Windows.Forms.Panel();
            this.btnCerrarModalLic = new System.Windows.Forms.Button();
            this.btnActivarLicenciaModal = new System.Windows.Forms.Button();
            this.txtNuevaClaveModal = new System.Windows.Forms.TextBox();
            this.lblNuevaClaveModal = new System.Windows.Forms.Label();
            this.btnCopiarHwidModal = new System.Windows.Forms.Button();
            this.txtHwidModal = new System.Windows.Forms.TextBox();
            this.lblHwidModal = new System.Windows.Forms.Label();
            this.lblDiasRestantesModal = new System.Windows.Forms.Label();
            this.lblVencimientoModal = new System.Windows.Forms.Label();
            this.lblPlanModal = new System.Windows.Forms.Label();
            this.lblEstadoLicModal = new System.Windows.Forms.Label();
            this.lblTituloModalLic = new System.Windows.Forms.Label();

            // Modal Telegram
            this.pnlOverlayTelegram = new System.Windows.Forms.Panel();
            this.pnlModalTelegram = new System.Windows.Forms.Panel();
            this.tlpModalTelegram = new System.Windows.Forms.TableLayoutPanel();
            this.lblTituloModalTg = new System.Windows.Forms.Label();
            this.lblGuiaModalTg = new System.Windows.Forms.Label();
            this.btnTutorialTelegram = new System.Windows.Forms.Button();
            this.lblBotToken = new System.Windows.Forms.Label();
            this.txtBotToken = new System.Windows.Forms.TextBox();
            this.lblChatId = new System.Windows.Forms.Label();
            this.txtChatId = new System.Windows.Forms.TextBox();
            this.pnlBotConfigurado = new System.Windows.Forms.Panel();
            this.tlpBotConfigurado = new System.Windows.Forms.TableLayoutPanel();
            this.lblBotConfiguradoTitulo = new System.Windows.Forms.Label();
            this.lblBotConfiguradoDetalle = new System.Windows.Forms.Label();
            this.flpFrecuenciaTelegram = new System.Windows.Forms.FlowLayoutPanel();
            this.chkBackupAutoTg = new System.Windows.Forms.CheckBox();
            this.cbFrecuenciaTelegram = new System.Windows.Forms.ComboBox();
            this.btnProbarTelegram = new System.Windows.Forms.Button();
            this.flpBotonesTelegram = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGuardarTelegram = new System.Windows.Forms.Button();
            this.btnReconfigurarTelegram = new System.Windows.Forms.Button();
            this.btnBorrarTelegram = new System.Windows.Forms.Button();
            this.btnCerrarTelegram = new System.Windows.Forms.Button();

            this.pnlModalTutorialTg = new System.Windows.Forms.Panel();
            this.tlpModalTutorialTg = new System.Windows.Forms.TableLayoutPanel();
            this.lblTituloTutorialTg = new System.Windows.Forms.Label();
            this.lblPasosTutorialTg = new System.Windows.Forms.Label();
            this.btnVolverTutorialTg = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.tlpTarjetas.SuspendLayout();
            this.pnlApariencia.SuspendLayout();
            this.tlpApariencia.SuspendLayout();
            this.pnlRbModo.SuspendLayout();
            this.pnlPreferencias.SuspendLayout();
            this.tlpPreferencias.SuspendLayout();
            this.pnlLogoControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoPreview)).BeginInit();
            this.pnlBackupBotones.SuspendLayout();
            this.pnlSeguridad.SuspendLayout();
            this.tlpSeguridad.SuspendLayout();
            this.pnlRbSeguridad.SuspendLayout();
            this.pnlLicencia.SuspendLayout();
            this.tlpLicencia.SuspendLayout();
            this.pnlOverlayLicencia.SuspendLayout();
            this.pnlModalLicencia.SuspendLayout();
            this.pnlOverlayTelegram.SuspendLayout();
            this.pnlModalTelegram.SuspendLayout();
            this.tlpModalTelegram.SuspendLayout();
            this.pnlBotConfigurado.SuspendLayout();
            this.tlpBotConfigurado.SuspendLayout();
            this.flpFrecuenciaTelegram.SuspendLayout();
            this.flpBotonesTelegram.SuspendLayout();
            this.pnlModalTutorialTg.SuspendLayout();
            this.tlpModalTutorialTg.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.btnRestablecer);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1126, 100);
            this.pnlHeader.TabIndex = 0;

            // 
            // btnRestablecer
            // 
            this.btnRestablecer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRestablecer.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.btnRestablecer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestablecer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestablecer.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnRestablecer.ForeColor = System.Drawing.Color.White;
            this.btnRestablecer.Location = new System.Drawing.Point(663, 15);
            this.btnRestablecer.Name = "btnRestablecer";
            this.btnRestablecer.Size = new System.Drawing.Size(438, 69);
            this.btnRestablecer.TabIndex = 2;
            this.btnRestablecer.Tag = "Peligro";
            this.btnRestablecer.Text = "🔄 RESTABLECER VALORES PREDETERMINADOS";
            this.btnRestablecer.UseVisualStyleBackColor = false;
            this.btnRestablecer.Click += new System.EventHandler(this.btnRestablecer_Click);

            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblSubtitulo.Location = new System.Drawing.Point(26, 55);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(468, 23);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Tag = "TextoSecundario";
            this.lblSubtitulo.Text = "Configura y personaliza el comportamiento de Control_Gym";

            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitulo.Location = new System.Drawing.Point(23, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(365, 38);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "TituloModulo";
            this.lblTitulo.Text = "⚙️ AJUSTES DEL SISTEMA";

            // 
            // tlpTarjetas
            // 
            this.tlpTarjetas.ColumnCount = 2;
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.Controls.Add(this.pnlApariencia, 0, 0);
            this.tlpTarjetas.Controls.Add(this.pnlPreferencias, 1, 0);
            this.tlpTarjetas.Controls.Add(this.pnlSeguridad, 0, 1);
            this.tlpTarjetas.Controls.Add(this.pnlLicencia, 1, 1);
            this.tlpTarjetas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTarjetas.Location = new System.Drawing.Point(0, 100);
            this.tlpTarjetas.Name = "tlpTarjetas";
            this.tlpTarjetas.Padding = new System.Windows.Forms.Padding(15);
            this.tlpTarjetas.RowCount = 2;
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpTarjetas.Size = new System.Drawing.Size(1126, 623);
            this.tlpTarjetas.TabIndex = 1;

            // 
            // pnlApariencia
            // 
            this.pnlApariencia.AutoScroll = true;
            this.pnlApariencia.AutoSize = true;
            this.pnlApariencia.BackColor = System.Drawing.Color.White;
            this.pnlApariencia.Controls.Add(this.tlpApariencia);
            this.pnlApariencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlApariencia.Location = new System.Drawing.Point(25, 25);
            this.pnlApariencia.Margin = new System.Windows.Forms.Padding(10);
            this.pnlApariencia.Name = "pnlApariencia";
            this.pnlApariencia.Padding = new System.Windows.Forms.Padding(15);
            this.pnlApariencia.Size = new System.Drawing.Size(528, 365);
            this.pnlApariencia.TabIndex = 0;
            this.pnlApariencia.Tag = "Superficie";

            // 
            // tlpApariencia
            // 
            this.tlpApariencia.AutoSize = true;
            this.tlpApariencia.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpApariencia.ColumnCount = 1;
            this.tlpApariencia.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpApariencia.Controls.Add(this.lblAparienciaTitulo, 0, 0);
            this.tlpApariencia.Controls.Add(this.lblModo, 0, 1);
            this.tlpApariencia.Controls.Add(this.pnlRbModo, 0, 2);
            this.tlpApariencia.Controls.Add(this.lblEnfasis, 0, 3);
            this.tlpApariencia.Controls.Add(this.cbEnfasis, 0, 4);
            this.tlpApariencia.Controls.Add(this.lblFuente, 0, 5);
            this.tlpApariencia.Controls.Add(this.cbFuente, 0, 6);
            this.tlpApariencia.Controls.Add(this.lblTamanio, 0, 7);
            this.tlpApariencia.Controls.Add(this.cbTamanio, 0, 8);
            this.tlpApariencia.Controls.Add(this.lblIniciarEn, 0, 9);
            this.tlpApariencia.Controls.Add(this.cbIniciarEn, 0, 10);
            this.tlpApariencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpApariencia.Location = new System.Drawing.Point(15, 15);
            this.tlpApariencia.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.tlpApariencia.Name = "tlpApariencia";
            this.tlpApariencia.RowCount = 11;
            for (int i = 0; i < 11; i++)
                this.tlpApariencia.RowStyles.Add(i == 2 ? new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F) : new System.Windows.Forms.RowStyle());
            this.tlpApariencia.Size = new System.Drawing.Size(498, 470);
            this.tlpApariencia.TabIndex = 0;

            this.lblAparienciaTitulo.AutoSize = true;
            this.lblAparienciaTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAparienciaTitulo.Location = new System.Drawing.Point(3, 8);
            this.lblAparienciaTitulo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblAparienciaTitulo.Name = "lblAparienciaTitulo";
            this.lblAparienciaTitulo.Tag = "TituloModal";
            this.lblAparienciaTitulo.Text = "🎨 APARIENCIA Y TEMA";

            this.lblModo.AutoSize = true;
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblModo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblModo.Name = "lblModo";
            this.lblModo.Tag = "Texto";
            this.lblModo.Text = "🌓 Modo de Aplicación:";

            this.pnlRbModo.Controls.Add(this.rbModoClaro);
            this.pnlRbModo.Controls.Add(this.rbModoOscuro);
            this.pnlRbModo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRbModo.Name = "pnlRbModo";
            this.pnlRbModo.Tag = "Superficie";

            this.rbModoClaro.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbModoClaro.Checked = true;
            this.rbModoClaro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbModoClaro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbModoClaro.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.rbModoClaro.Location = new System.Drawing.Point(0, 3);
            this.rbModoClaro.Name = "rbModoClaro";
            this.rbModoClaro.Size = new System.Drawing.Size(209, 48);
            this.rbModoClaro.Text = "☀️ Tema Claro";
            this.rbModoClaro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbModoClaro.UseVisualStyleBackColor = true;

            this.rbModoOscuro.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbModoOscuro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbModoOscuro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbModoOscuro.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.rbModoOscuro.Location = new System.Drawing.Point(220, 3);
            this.rbModoOscuro.Name = "rbModoOscuro";
            this.rbModoOscuro.Size = new System.Drawing.Size(244, 48);
            this.rbModoOscuro.Text = "🌙 Tema Oscuro";
            this.rbModoOscuro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbModoOscuro.UseVisualStyleBackColor = true;

            this.lblEnfasis.AutoSize = true;
            this.lblEnfasis.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblEnfasis.Margin = new System.Windows.Forms.Padding(3, 8, 3, 4);
            this.lblEnfasis.Name = "lblEnfasis";
            this.lblEnfasis.Tag = "Texto";
            this.lblEnfasis.Text = "🎯 Color de Énfasis:";

            // Combos a ~mitad de ancho con márgenes laterales
            this.cbEnfasis.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbEnfasis.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbEnfasis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEnfasis.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cbEnfasis.Margin = new System.Windows.Forms.Padding(8, 4, 120, 8);
            this.cbEnfasis.Name = "cbEnfasis";
            this.cbEnfasis.Size = new System.Drawing.Size(240, 31);
            this.cbEnfasis.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.ComboBoxColor_DrawItem);

            this.lblFuente.AutoSize = true;
            this.lblFuente.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblFuente.Margin = new System.Windows.Forms.Padding(3, 8, 3, 4);
            this.lblFuente.Name = "lblFuente";
            this.lblFuente.Tag = "Texto";
            this.lblFuente.Text = "📝 Familia de Fuente:";

            this.cbFuente.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbFuente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFuente.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cbFuente.Items.AddRange(new object[] {
            "Segoe UI", "Tahoma", "Verdana", "Century Gothic", "Arial", "Calibri", "Trebuchet MS", "Corbel", "Candara",
            "Franklin Gothic Medium", "Microsoft Sans Serif", "Lucida Sans Unicode", "Georgia", "Times New Roman",
            "Palatino Linotype", "Garamond", "Cambria", "Constantia", "Baskerville Old Face", "Book Antiqua",
            "Consolas", "Courier New", "Lucida Console", "Cascadia Code", "Cascadia Mono", "Impact", "Arial Black", "Comic Sans MS", "Rockwell"});
            this.cbFuente.Margin = new System.Windows.Forms.Padding(8, 4, 120, 8);
            this.cbFuente.Name = "cbFuente";
            this.cbFuente.Size = new System.Drawing.Size(240, 31);

            this.lblTamanio.AutoSize = true;
            this.lblTamanio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblTamanio.Margin = new System.Windows.Forms.Padding(3, 8, 3, 4);
            this.lblTamanio.Name = "lblTamanio";
            this.lblTamanio.Tag = "Texto";
            this.lblTamanio.Text = "📏 Tamaño de fuente:";

            this.cbTamanio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbTamanio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTamanio.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cbTamanio.Items.AddRange(new object[] { "Muy Pequeño", "Pequeño", "Normal", "Grande", "Muy Grande" });
            this.cbTamanio.Margin = new System.Windows.Forms.Padding(8, 4, 120, 8);
            this.cbTamanio.Name = "cbTamanio";
            this.cbTamanio.Size = new System.Drawing.Size(240, 31);

            this.lblIniciarEn.AutoSize = true;
            this.lblIniciarEn.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblIniciarEn.Margin = new System.Windows.Forms.Padding(3, 8, 3, 4);
            this.lblIniciarEn.Name = "lblIniciarEn";
            this.lblIniciarEn.Tag = "Texto";
            this.lblIniciarEn.Text = "🖥️ Modo de Arranque:";

            this.cbIniciarEn.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbIniciarEn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIniciarEn.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cbIniciarEn.Items.AddRange(new object[] { "Modo Ventana", "Pantalla Completa" });
            this.cbIniciarEn.Margin = new System.Windows.Forms.Padding(8, 4, 120, 8);
            this.cbIniciarEn.Name = "cbIniciarEn";
            this.cbIniciarEn.Size = new System.Drawing.Size(240, 31);

            // 
            // pnlPreferencias
            // 
            this.pnlPreferencias.AutoScroll = true;
            this.pnlPreferencias.BackColor = System.Drawing.Color.White;
            this.pnlPreferencias.Controls.Add(this.tlpPreferencias);
            this.pnlPreferencias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreferencias.Location = new System.Drawing.Point(573, 25);
            this.pnlPreferencias.Margin = new System.Windows.Forms.Padding(10);
            this.pnlPreferencias.Name = "pnlPreferencias";
            this.pnlPreferencias.Padding = new System.Windows.Forms.Padding(15);
            this.pnlPreferencias.Size = new System.Drawing.Size(528, 365);
            this.pnlPreferencias.TabIndex = 1;
            this.pnlPreferencias.Tag = "Superficie";

            // 
            // tlpPreferencias
            // 
            this.tlpPreferencias.AutoSize = true;
            this.tlpPreferencias.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpPreferencias.ColumnCount = 1;
            this.tlpPreferencias.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPreferencias.Controls.Add(this.lblPreferenciasTitulo, 0, 0);
            this.tlpPreferencias.Controls.Add(this.lblNombreGimnasio, 0, 1);
            this.tlpPreferencias.Controls.Add(this.txtNombreGimnasio, 0, 2);
            this.tlpPreferencias.Controls.Add(this.lblLogoGimnasio, 0, 3);
            this.tlpPreferencias.Controls.Add(this.pnlLogoControles, 0, 4);
            this.tlpPreferencias.Controls.Add(this.lblSonidosAlertas, 0, 5);
            this.tlpPreferencias.Controls.Add(this.chkActivarSonidos, 0, 6);
            this.tlpPreferencias.Controls.Add(this.chkActivarVoz, 0, 7);
            this.tlpPreferencias.Controls.Add(this.lblBackupTelegram, 0, 8);
            this.tlpPreferencias.Controls.Add(this.pnlBackupBotones, 0, 9);
            this.tlpPreferencias.Controls.Add(this.lblEstadoBackup, 0, 10);
            this.tlpPreferencias.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpPreferencias.Location = new System.Drawing.Point(15, 15);
            this.tlpPreferencias.Name = "tlpPreferencias";
            this.tlpPreferencias.RowCount = 11;
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPreferencias.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPreferencias.Size = new System.Drawing.Size(498, 430);
            this.tlpPreferencias.TabIndex = 0;

            this.lblPreferenciasTitulo.AutoSize = true;
            this.lblPreferenciasTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPreferenciasTitulo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblPreferenciasTitulo.Name = "lblPreferenciasTitulo";
            this.lblPreferenciasTitulo.Tag = "TituloModal";
            this.lblPreferenciasTitulo.Text = "⚙️ PREFERENCIAS GENERALES";

            this.lblNombreGimnasio.AutoSize = true;
            this.lblNombreGimnasio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblNombreGimnasio.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.lblNombreGimnasio.Name = "lblNombreGimnasio";
            this.lblNombreGimnasio.Text = "🏋️ Nombre del Gimnasio:";

            this.txtNombreGimnasio.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtNombreGimnasio.Margin = new System.Windows.Forms.Padding(8, 4, 3, 8);
            this.txtNombreGimnasio.MaxLength = 40;
            this.txtNombreGimnasio.Name = "txtNombreGimnasio";
            this.txtNombreGimnasio.Size = new System.Drawing.Size(260, 30);

            this.lblLogoGimnasio.AutoSize = true;
            this.lblLogoGimnasio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblLogoGimnasio.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.lblLogoGimnasio.Name = "lblLogoGimnasio";
            this.lblLogoGimnasio.Text = "🖼️ Logo del Gimnasio:";

            this.pnlLogoControles.Controls.Add(this.pbLogoPreview);
            this.pnlLogoControles.Controls.Add(this.btnSeleccionarLogo);
            this.pnlLogoControles.Controls.Add(this.btnQuitarLogo);
            this.pnlLogoControles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogoControles.Name = "pnlLogoControles";
            this.pnlLogoControles.Tag = "Superficie";

            this.pbLogoPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbLogoPreview.Location = new System.Drawing.Point(8, 6);
            this.pbLogoPreview.Name = "pbLogoPreview";
            this.pbLogoPreview.Size = new System.Drawing.Size(104, 64);
            this.pbLogoPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSeleccionarLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSeleccionarLogo.FlatAppearance.BorderSize = 0;
            this.btnSeleccionarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionarLogo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSeleccionarLogo.Location = new System.Drawing.Point(122, 19);
            this.btnSeleccionarLogo.Name = "btnSeleccionarLogo";
            this.btnSeleccionarLogo.Size = new System.Drawing.Size(155, 38);
            this.btnSeleccionarLogo.Tag = "Primario";
            this.btnSeleccionarLogo.Text = "📁 Elegir Logo...";

            this.btnQuitarLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarLogo.FlatAppearance.BorderSize = 0;
            this.btnQuitarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarLogo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuitarLogo.Location = new System.Drawing.Point(287, 19);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Size = new System.Drawing.Size(100, 38);
            this.btnQuitarLogo.Tag = "Secundario";
            this.btnQuitarLogo.Text = "Quitar";

            this.lblSonidosAlertas.AutoSize = true;
            this.lblSonidosAlertas.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblSonidosAlertas.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.lblSonidosAlertas.Name = "lblSonidosAlertas";
            this.lblSonidosAlertas.Text = "🔔 Sonidos y Alertas de Voz:";

            this.chkActivarSonidos.AutoSize = true;
            this.chkActivarSonidos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActivarSonidos.Margin = new System.Windows.Forms.Padding(8, 4, 3, 6);
            this.chkActivarSonidos.Name = "chkActivarSonidos";
            this.chkActivarSonidos.Tag = "Texto";
            this.chkActivarSonidos.Text = "🔊 Activar Sonidos (Éxito/Error)";
            this.chkActivarSonidos.UseVisualStyleBackColor = true;

            this.chkActivarVoz.AutoSize = true;
            this.chkActivarVoz.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkActivarVoz.Margin = new System.Windows.Forms.Padding(8, 6, 3, 10);
            this.chkActivarVoz.Name = "chkActivarVoz";
            this.chkActivarVoz.Tag = "Texto";
            this.chkActivarVoz.Text = "🗣️ Activar Alertas de Voz (Asistente)";
            this.chkActivarVoz.UseVisualStyleBackColor = true;

            this.lblBackupTelegram.AutoSize = true;
            this.lblBackupTelegram.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblBackupTelegram.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.lblBackupTelegram.Name = "lblBackupTelegram";
            this.lblBackupTelegram.Text = "☁️ Respaldo de la Base de Datos en la Nube (Telegram):";

            this.pnlBackupBotones.Controls.Add(this.btnConfigurarTelegram);
            this.pnlBackupBotones.Controls.Add(this.btnBackupAhora);
            this.pnlBackupBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackupBotones.Name = "pnlBackupBotones";
            this.pnlBackupBotones.Tag = "Superficie";

            this.btnConfigurarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfigurarTelegram.FlatAppearance.BorderSize = 0;
            this.btnConfigurarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigurarTelegram.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConfigurarTelegram.Location = new System.Drawing.Point(8, 4);
            this.btnConfigurarTelegram.Name = "btnConfigurarTelegram";
            this.btnConfigurarTelegram.Size = new System.Drawing.Size(200, 40);
            this.btnConfigurarTelegram.Tag = "Primario";
            this.btnConfigurarTelegram.Text = "🤖 Configurar Bot";

            this.btnBackupAhora.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackupAhora.FlatAppearance.BorderSize = 0;
            this.btnBackupAhora.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackupAhora.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBackupAhora.Location = new System.Drawing.Point(218, 4);
            this.btnBackupAhora.Name = "btnBackupAhora";
            this.btnBackupAhora.Size = new System.Drawing.Size(200, 40);
            this.btnBackupAhora.Tag = "Secundario";
            this.btnBackupAhora.Text = "📤 Respaldar";

            this.lblEstadoBackup.AutoSize = true;
            this.lblEstadoBackup.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            this.lblEstadoBackup.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblEstadoBackup.Margin = new System.Windows.Forms.Padding(8, 6, 3, 6);
            this.lblEstadoBackup.Name = "lblEstadoBackup";
            this.lblEstadoBackup.Tag = "NoTema";
            this.lblEstadoBackup.Text = "Estado: Sin configurar";

            // 
            // pnlSeguridad
            // 
            this.pnlSeguridad.AutoScroll = true;
            this.pnlSeguridad.BackColor = System.Drawing.Color.White;
            this.pnlSeguridad.Controls.Add(this.tlpSeguridad);
            this.pnlSeguridad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeguridad.Location = new System.Drawing.Point(25, 410);
            this.pnlSeguridad.Margin = new System.Windows.Forms.Padding(10);
            this.pnlSeguridad.Name = "pnlSeguridad";
            this.pnlSeguridad.Padding = new System.Windows.Forms.Padding(15);
            this.pnlSeguridad.Size = new System.Drawing.Size(528, 188);
            this.pnlSeguridad.TabIndex = 2;
            this.pnlSeguridad.Tag = "Superficie";

            this.tlpSeguridad.ColumnCount = 1;
            this.tlpSeguridad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSeguridad.Controls.Add(this.lblSeguridadTitulo, 0, 0);
            this.tlpSeguridad.Controls.Add(this.lblVerificacion, 0, 1);
            this.tlpSeguridad.Controls.Add(this.pnlRbSeguridad, 0, 2);
            this.tlpSeguridad.Controls.Add(this.lblLimiteAcceso, 0, 3);
            this.tlpSeguridad.Controls.Add(this.cbLimiteAcceso, 0, 4);
            this.tlpSeguridad.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSeguridad.Location = new System.Drawing.Point(15, 15);
            this.tlpSeguridad.Name = "tlpSeguridad";
            this.tlpSeguridad.RowCount = 6;
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSeguridad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSeguridad.Size = new System.Drawing.Size(498, 250);

            this.lblLimiteAcceso.AutoSize = true;
            this.lblLimiteAcceso.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblLimiteAcceso.Margin = new System.Windows.Forms.Padding(3, 10, 3, 4);
            this.lblLimiteAcceso.Name = "lblLimiteAcceso";
            this.lblLimiteAcceso.Tag = "Texto";
            this.lblLimiteAcceso.Text = "🚦 Límite de Acceso Diario:";

            this.cbLimiteAcceso.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cbLimiteAcceso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLimiteAcceso.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cbLimiteAcceso.Items.AddRange(new object[] { "1 vez al día", "Sin límite" });
            this.cbLimiteAcceso.Margin = new System.Windows.Forms.Padding(8, 4, 120, 8);
            this.cbLimiteAcceso.Name = "cbLimiteAcceso";
            this.cbLimiteAcceso.Size = new System.Drawing.Size(240, 31);

            this.lblSeguridadTitulo.AutoSize = true;
            this.lblSeguridadTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSeguridadTitulo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblSeguridadTitulo.Name = "lblSeguridadTitulo";
            this.lblSeguridadTitulo.Tag = "TituloModal";
            this.lblSeguridadTitulo.Text = "🔒 SEGURIDAD Y ACCESO";

            this.lblVerificacion.AutoSize = true;
            this.lblVerificacion.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblVerificacion.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.lblVerificacion.Name = "lblVerificacion";
            this.lblVerificacion.Tag = "Texto";
            this.lblVerificacion.Text = "Método de Verificación por Defecto:";

            this.pnlRbSeguridad.Controls.Add(this.rbTeclado);
            this.pnlRbSeguridad.Controls.Add(this.rbHuella);
            this.pnlRbSeguridad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRbSeguridad.Name = "pnlRbSeguridad";
            this.pnlRbSeguridad.Tag = "Superficie";

            this.rbTeclado.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbTeclado.Checked = true;
            this.rbTeclado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTeclado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbTeclado.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.rbTeclado.Location = new System.Drawing.Point(0, 3);
            this.rbTeclado.Name = "rbTeclado";
            this.rbTeclado.Size = new System.Drawing.Size(209, 48);
            this.rbTeclado.Text = "⌨️ Teclado (DNI)";
            this.rbTeclado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbTeclado.UseVisualStyleBackColor = true;

            this.rbHuella.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbHuella.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbHuella.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbHuella.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.rbHuella.Location = new System.Drawing.Point(220, 3);
            this.rbHuella.Name = "rbHuella";
            this.rbHuella.Size = new System.Drawing.Size(244, 48);
            this.rbHuella.Text = "👆 Lector de Huellas";
            this.rbHuella.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbHuella.UseVisualStyleBackColor = true;

            // 
            // pnlLicencia
            // 
            this.pnlLicencia.AutoScroll = true;
            this.pnlLicencia.BackColor = System.Drawing.Color.White;
            this.pnlLicencia.Controls.Add(this.tlpLicencia);
            this.pnlLicencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLicencia.Location = new System.Drawing.Point(573, 410);
            this.pnlLicencia.Margin = new System.Windows.Forms.Padding(10);
            this.pnlLicencia.Name = "pnlLicencia";
            this.pnlLicencia.Padding = new System.Windows.Forms.Padding(15);
            this.pnlLicencia.Size = new System.Drawing.Size(528, 188);
            this.pnlLicencia.TabIndex = 3;
            this.pnlLicencia.Tag = "Superficie";

            this.tlpLicencia.ColumnCount = 1;
            this.tlpLicencia.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLicencia.Controls.Add(this.lblLicenciaTitulo, 0, 0);
            this.tlpLicencia.Controls.Add(this.lblLicenciaDesc, 0, 1);
            this.tlpLicencia.Controls.Add(this.btnVerEstadoLicencia, 0, 2);
            this.tlpLicencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpLicencia.Location = new System.Drawing.Point(15, 15);
            this.tlpLicencia.Name = "tlpLicencia";
            this.tlpLicencia.RowCount = 3;
            this.tlpLicencia.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLicencia.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLicencia.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLicencia.Size = new System.Drawing.Size(498, 165);

            this.lblLicenciaTitulo.AutoSize = true;
            this.lblLicenciaTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLicenciaTitulo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 6);
            this.lblLicenciaTitulo.Name = "lblLicenciaTitulo";
            this.lblLicenciaTitulo.Tag = "TituloModal";
            this.lblLicenciaTitulo.Text = "🔑 LICENCIA DEL SISTEMA";

            this.lblLicenciaDesc.AutoSize = true;
            this.lblLicenciaDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLicenciaDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 10);
            this.lblLicenciaDesc.Name = "lblLicenciaDesc";
            this.lblLicenciaDesc.Tag = "TextoSecundario";
            this.lblLicenciaDesc.Text = "Consulta el estado actual de tu suscripción, fecha de vencimiento, ID de este equipo o ingresa una clave de renovación.";

            this.btnVerEstadoLicencia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerEstadoLicencia.FlatAppearance.BorderSize = 0;
            this.btnVerEstadoLicencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerEstadoLicencia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVerEstadoLicencia.Location = new System.Drawing.Point(3, 101);
            this.btnVerEstadoLicencia.Name = "btnVerEstadoLicencia";
            this.btnVerEstadoLicencia.Size = new System.Drawing.Size(270, 44);
            this.btnVerEstadoLicencia.Tag = "Primario";
            this.btnVerEstadoLicencia.Text = "🔍 Ver Estado de Licencia";
            this.btnVerEstadoLicencia.UseVisualStyleBackColor = true;
            this.btnVerEstadoLicencia.Click += new System.EventHandler(this.btnVerEstadoLicencia_Click);

            // 
            // pnlOverlayLicencia & pnlModalLicencia
            // 
            this.pnlOverlayLicencia.Controls.Add(this.pnlModalLicencia);
            this.pnlOverlayLicencia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverlayLicencia.Name = "pnlOverlayLicencia";
            this.pnlOverlayLicencia.Visible = false;

            this.pnlModalLicencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModalLicencia.Controls.Add(this.btnCerrarModalLic);
            this.pnlModalLicencia.Controls.Add(this.btnActivarLicenciaModal);
            this.pnlModalLicencia.Controls.Add(this.txtNuevaClaveModal);
            this.pnlModalLicencia.Controls.Add(this.lblNuevaClaveModal);
            this.pnlModalLicencia.Controls.Add(this.btnCopiarHwidModal);
            this.pnlModalLicencia.Controls.Add(this.txtHwidModal);
            this.pnlModalLicencia.Controls.Add(this.lblHwidModal);
            this.pnlModalLicencia.Controls.Add(this.lblDiasRestantesModal);
            this.pnlModalLicencia.Controls.Add(this.lblVencimientoModal);
            this.pnlModalLicencia.Controls.Add(this.lblPlanModal);
            this.pnlModalLicencia.Controls.Add(this.lblEstadoLicModal);
            this.pnlModalLicencia.Controls.Add(this.lblTituloModalLic);
            this.pnlModalLicencia.Location = new System.Drawing.Point(223, 120);
            this.pnlModalLicencia.Name = "pnlModalLicencia";
            this.pnlModalLicencia.Size = new System.Drawing.Size(680, 475);

            this.lblTituloModalLic.AutoSize = false;
            this.lblTituloModalLic.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloModalLic.Location = new System.Drawing.Point(24, 18);
            this.lblTituloModalLic.Name = "lblTituloModalLic";
            this.lblTituloModalLic.Size = new System.Drawing.Size(632, 36);
            this.lblTituloModalLic.Text = "🔑 Estado de Licencia — Control Gym";
            this.lblTituloModalLic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblEstadoLicModal.AutoSize = true;
            this.lblEstadoLicModal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEstadoLicModal.Location = new System.Drawing.Point(24, 68);
            this.lblEstadoLicModal.MaximumSize = new System.Drawing.Size(632, 0);
            this.lblEstadoLicModal.Name = "lblEstadoLicModal";
            this.lblEstadoLicModal.Text = "Estado: Verificando...";

            this.lblPlanModal.AutoSize = true;
            this.lblPlanModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPlanModal.Location = new System.Drawing.Point(24, 104);
            this.lblPlanModal.Name = "lblPlanModal";
            this.lblPlanModal.Text = "📦 Plan: --";

            this.lblVencimientoModal.AutoSize = true;
            this.lblVencimientoModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVencimientoModal.Location = new System.Drawing.Point(24, 134);
            this.lblVencimientoModal.Name = "lblVencimientoModal";
            this.lblVencimientoModal.Text = "📅 Vencimiento: --/--/----";

            this.lblDiasRestantesModal.AutoSize = true;
            this.lblDiasRestantesModal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiasRestantesModal.Location = new System.Drawing.Point(24, 164);
            this.lblDiasRestantesModal.Name = "lblDiasRestantesModal";
            this.lblDiasRestantesModal.Text = "⏳ Días restantes: --";

            this.lblHwidModal.AutoSize = true;
            this.lblHwidModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHwidModal.Location = new System.Drawing.Point(24, 204);
            this.lblHwidModal.Name = "lblHwidModal";
            this.lblHwidModal.Text = "🖥️ ID de este Equipo (Hardware ID):";

            this.txtHwidModal.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtHwidModal.Location = new System.Drawing.Point(24, 232);
            this.txtHwidModal.Name = "txtHwidModal";
            this.txtHwidModal.ReadOnly = true;
            this.txtHwidModal.Size = new System.Drawing.Size(475, 28);

            this.btnCopiarHwidModal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopiarHwidModal.FlatAppearance.BorderSize = 0;
            this.btnCopiarHwidModal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopiarHwidModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCopiarHwidModal.Location = new System.Drawing.Point(509, 228);
            this.btnCopiarHwidModal.Name = "btnCopiarHwidModal";
            this.btnCopiarHwidModal.Size = new System.Drawing.Size(145, 36);
            this.btnCopiarHwidModal.Tag = "Primario";
            this.btnCopiarHwidModal.Text = "📋 Copiar ID";
            this.btnCopiarHwidModal.Click += new System.EventHandler(this.btnCopiarHwidModal_Click);

            this.lblNuevaClaveModal.AutoSize = true;
            this.lblNuevaClaveModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNuevaClaveModal.Location = new System.Drawing.Point(24, 282);
            this.lblNuevaClaveModal.Name = "lblNuevaClaveModal";
            this.lblNuevaClaveModal.Text = "🔄 Renovar Licencia (CGYM-...):";

            this.txtNuevaClaveModal.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtNuevaClaveModal.Location = new System.Drawing.Point(24, 310);
            this.txtNuevaClaveModal.Multiline = true;
            this.txtNuevaClaveModal.Name = "txtNuevaClaveModal";
            this.txtNuevaClaveModal.Size = new System.Drawing.Size(630, 68);

            this.btnActivarLicenciaModal.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnActivarLicenciaModal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivarLicenciaModal.FlatAppearance.BorderSize = 0;
            this.btnActivarLicenciaModal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivarLicenciaModal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnActivarLicenciaModal.ForeColor = System.Drawing.Color.White;
            this.btnActivarLicenciaModal.Location = new System.Drawing.Point(24, 396);
            this.btnActivarLicenciaModal.Name = "btnActivarLicenciaModal";
            this.btnActivarLicenciaModal.Size = new System.Drawing.Size(450, 48);
            this.btnActivarLicenciaModal.Text = "✅ Aplicar y Renovar Licencia";
            this.btnActivarLicenciaModal.UseVisualStyleBackColor = false;
            this.btnActivarLicenciaModal.Click += new System.EventHandler(this.btnActivarLicenciaModal_Click);

            this.btnCerrarModalLic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarModalLic.FlatAppearance.BorderSize = 0;
            this.btnCerrarModalLic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarModalLic.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrarModalLic.Location = new System.Drawing.Point(490, 396);
            this.btnCerrarModalLic.Name = "btnCerrarModalLic";
            this.btnCerrarModalLic.Size = new System.Drawing.Size(164, 48);
            this.btnCerrarModalLic.Tag = "Secundario";
            this.btnCerrarModalLic.Text = "Cerrar";
            this.btnCerrarModalLic.Click += new System.EventHandler(this.btnCerrarModalLic_Click);

            // 
            // pnlOverlayTelegram & pnlModalTelegram & pnlModalTutorialTg
            // 
            this.pnlOverlayTelegram.Controls.Add(this.pnlModalTutorialTg);
            this.pnlOverlayTelegram.Controls.Add(this.pnlModalTelegram);
            this.pnlOverlayTelegram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverlayTelegram.Name = "pnlOverlayTelegram";
            this.pnlOverlayTelegram.Visible = false;

            this.pnlModalTelegram.AutoSize = true;
            this.pnlModalTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlModalTelegram.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModalTelegram.Controls.Add(this.tlpModalTelegram);
            this.pnlModalTelegram.Location = new System.Drawing.Point(200, 90);
            this.pnlModalTelegram.MinimumSize = new System.Drawing.Size(700, 0);
            this.pnlModalTelegram.Name = "pnlModalTelegram";

            this.tlpModalTelegram.AutoSize = true;
            this.tlpModalTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpModalTelegram.BackColor = System.Drawing.Color.Transparent;
            this.tlpModalTelegram.ColumnCount = 1;
            this.tlpModalTelegram.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpModalTelegram.Controls.Add(this.lblTituloModalTg, 0, 0);
            this.tlpModalTelegram.Controls.Add(this.lblGuiaModalTg, 0, 1);
            this.tlpModalTelegram.Controls.Add(this.btnTutorialTelegram, 0, 2);
            this.tlpModalTelegram.Controls.Add(this.pnlBotConfigurado, 0, 3);
            this.tlpModalTelegram.Controls.Add(this.lblBotToken, 0, 4);
            this.tlpModalTelegram.Controls.Add(this.txtBotToken, 0, 5);
            this.tlpModalTelegram.Controls.Add(this.lblChatId, 0, 6);
            this.tlpModalTelegram.Controls.Add(this.txtChatId, 0, 7);
            this.tlpModalTelegram.Controls.Add(this.flpFrecuenciaTelegram, 0, 8);
            this.tlpModalTelegram.Controls.Add(this.btnProbarTelegram, 0, 9);
            this.tlpModalTelegram.Controls.Add(this.flpBotonesTelegram, 0, 10);
            this.tlpModalTelegram.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpModalTelegram.Name = "tlpModalTelegram";
            this.tlpModalTelegram.Padding = new System.Windows.Forms.Padding(24, 20, 24, 22);
            this.tlpModalTelegram.RowCount = 11;
            for (int i = 0; i < 11; i++)
                this.tlpModalTelegram.RowStyles.Add(new System.Windows.Forms.RowStyle());

            this.lblTituloModalTg.AutoSize = true;
            this.lblTituloModalTg.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloModalTg.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblTituloModalTg.MaximumSize = new System.Drawing.Size(660, 0);
            this.lblTituloModalTg.Name = "lblTituloModalTg";
            this.lblTituloModalTg.Text = "🤖 Respaldo Automático vía Telegram";

            this.lblGuiaModalTg.AutoSize = true;
            this.lblGuiaModalTg.Font = new System.Drawing.Font("Segoe UI", 9.2F);
            this.lblGuiaModalTg.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblGuiaModalTg.MaximumSize = new System.Drawing.Size(660, 0);
            this.lblGuiaModalTg.Name = "lblGuiaModalTg";
            this.lblGuiaModalTg.Tag = "TextoSecundario";
            this.lblGuiaModalTg.Text = "1. Crea un bot en Telegram con @BotFather y copia el Token.\r\n2. Envía /start a tu bot, consulta tu ID en @userinfobot y pégalo abajo.";

            this.btnTutorialTelegram.AutoSize = true;
            this.btnTutorialTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnTutorialTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTutorialTelegram.FlatAppearance.BorderSize = 0;
            this.btnTutorialTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTutorialTelegram.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            this.btnTutorialTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.btnTutorialTelegram.MinimumSize = new System.Drawing.Size(250, 38);
            this.btnTutorialTelegram.Name = "btnTutorialTelegram";
            this.btnTutorialTelegram.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.btnTutorialTelegram.Tag = "Secundario";
            this.btnTutorialTelegram.Text = "📖 Ver Tutorial Paso a Paso";

            this.pnlBotConfigurado.AutoSize = true;
            this.pnlBotConfigurado.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlBotConfigurado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBotConfigurado.Controls.Add(this.tlpBotConfigurado);
            this.pnlBotConfigurado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBotConfigurado.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlBotConfigurado.Name = "pnlBotConfigurado";
            this.pnlBotConfigurado.Visible = false;

            this.tlpBotConfigurado.AutoSize = true;
            this.tlpBotConfigurado.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBotConfigurado.BackColor = System.Drawing.Color.Transparent;
            this.tlpBotConfigurado.ColumnCount = 1;
            this.tlpBotConfigurado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBotConfigurado.Controls.Add(this.lblBotConfiguradoTitulo, 0, 0);
            this.tlpBotConfigurado.Controls.Add(this.lblBotConfiguradoDetalle, 0, 1);
            this.tlpBotConfigurado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBotConfigurado.Name = "tlpBotConfigurado";
            this.tlpBotConfigurado.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.tlpBotConfigurado.RowCount = 2;
            this.tlpBotConfigurado.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBotConfigurado.RowStyles.Add(new System.Windows.Forms.RowStyle());

            this.lblBotConfiguradoTitulo.AutoSize = true;
            this.lblBotConfiguradoTitulo.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBotConfiguradoTitulo.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBotConfiguradoTitulo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblBotConfiguradoTitulo.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblBotConfiguradoTitulo.Name = "lblBotConfiguradoTitulo";
            this.lblBotConfiguradoTitulo.Tag = "NoTema";
            this.lblBotConfiguradoTitulo.Text = "✅ Bot Configurado Correctamente";

            this.lblBotConfiguradoDetalle.AutoSize = true;
            this.lblBotConfiguradoDetalle.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.lblBotConfiguradoDetalle.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBotConfiguradoDetalle.Margin = new System.Windows.Forms.Padding(0);
            this.lblBotConfiguradoDetalle.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblBotConfiguradoDetalle.Name = "lblBotConfiguradoDetalle";
            this.lblBotConfiguradoDetalle.Tag = "NoTema";
            this.lblBotConfiguradoDetalle.Text = "Tu bot de Telegram está vinculado y verificado.";

            this.lblBotToken.AutoSize = true;
            this.lblBotToken.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBotToken.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.lblBotToken.Name = "lblBotToken";
            this.lblBotToken.Text = "🔑 Token del Bot (HTTP API):";

            this.txtBotToken.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBotToken.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtBotToken.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtBotToken.Name = "txtBotToken";
            this.txtBotToken.Size = new System.Drawing.Size(650, 27);

            this.lblChatId.AutoSize = true;
            this.lblChatId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChatId.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblChatId.Name = "lblChatId";
            this.lblChatId.Text = "💬 Chat ID de destino:";

            this.txtChatId.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtChatId.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtChatId.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.txtChatId.Name = "txtChatId";
            this.txtChatId.Size = new System.Drawing.Size(650, 27);

            this.flpFrecuenciaTelegram.AutoSize = true;
            this.flpFrecuenciaTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpFrecuenciaTelegram.BackColor = System.Drawing.Color.Transparent;
            this.flpFrecuenciaTelegram.Controls.Add(this.chkBackupAutoTg);
            this.flpFrecuenciaTelegram.Controls.Add(this.cbFrecuenciaTelegram);
            this.flpFrecuenciaTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.flpFrecuenciaTelegram.Name = "flpFrecuenciaTelegram";
            this.flpFrecuenciaTelegram.WrapContents = true;

            this.chkBackupAutoTg.AutoSize = true;
            this.chkBackupAutoTg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkBackupAutoTg.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.chkBackupAutoTg.Name = "chkBackupAutoTg";
            this.chkBackupAutoTg.Text = "Enviar copia de seguridad automáticamente:";
            this.chkBackupAutoTg.UseVisualStyleBackColor = true;

            this.cbFrecuenciaTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbFrecuenciaTelegram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFrecuenciaTelegram.Enabled = true;
            this.cbFrecuenciaTelegram.Font = new System.Drawing.Font("Segoe UI", 9.8F, System.Drawing.FontStyle.Bold);
            this.cbFrecuenciaTelegram.FormattingEnabled = true;
            this.cbFrecuenciaTelegram.Items.AddRange(new object[] {
            "1 vez al día",
            "1 vez a la semana",
            "1 vez al mes"});
            this.cbFrecuenciaTelegram.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cbFrecuenciaTelegram.Name = "cbFrecuenciaTelegram";
            this.cbFrecuenciaTelegram.Size = new System.Drawing.Size(210, 30);

            this.btnProbarTelegram.AutoSize = true;
            this.btnProbarTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnProbarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProbarTelegram.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProbarTelegram.FlatAppearance.BorderSize = 0;
            this.btnProbarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProbarTelegram.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnProbarTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnProbarTelegram.MinimumSize = new System.Drawing.Size(0, 44);
            this.btnProbarTelegram.Name = "btnProbarTelegram";
            this.btnProbarTelegram.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.btnProbarTelegram.Tag = "Primario";
            this.btnProbarTelegram.Text = "📨 Enviar Mensaje de Prueba y Verificar";

            this.flpBotonesTelegram.AutoSize = true;
            this.flpBotonesTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBotonesTelegram.BackColor = System.Drawing.Color.Transparent;
            this.flpBotonesTelegram.Controls.Add(this.btnGuardarTelegram);
            this.flpBotonesTelegram.Controls.Add(this.btnReconfigurarTelegram);
            this.flpBotonesTelegram.Controls.Add(this.btnBorrarTelegram);
            this.flpBotonesTelegram.Controls.Add(this.btnCerrarTelegram);
            this.flpBotonesTelegram.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpBotonesTelegram.Margin = new System.Windows.Forms.Padding(0);
            this.flpBotonesTelegram.Name = "flpBotonesTelegram";
            this.flpBotonesTelegram.WrapContents = false;

            this.btnGuardarTelegram.AutoSize = true;
            this.btnGuardarTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGuardarTelegram.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnGuardarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarTelegram.FlatAppearance.BorderSize = 0;
            this.btnGuardarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarTelegram.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardarTelegram.ForeColor = System.Drawing.Color.White;
            this.btnGuardarTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnGuardarTelegram.MinimumSize = new System.Drawing.Size(260, 46);
            this.btnGuardarTelegram.Name = "btnGuardarTelegram";
            this.btnGuardarTelegram.Padding = new System.Windows.Forms.Padding(18, 8, 18, 8);
            this.btnGuardarTelegram.Text = "💾 Guardar Configuración";
            this.btnGuardarTelegram.UseVisualStyleBackColor = false;

            this.btnReconfigurarTelegram.AutoSize = true;
            this.btnReconfigurarTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReconfigurarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReconfigurarTelegram.FlatAppearance.BorderSize = 0;
            this.btnReconfigurarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReconfigurarTelegram.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReconfigurarTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnReconfigurarTelegram.MinimumSize = new System.Drawing.Size(220, 46);
            this.btnReconfigurarTelegram.Name = "btnReconfigurarTelegram";
            this.btnReconfigurarTelegram.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.btnReconfigurarTelegram.Tag = "Primario";
            this.btnReconfigurarTelegram.Text = "🔄 Volver a Configurar";
            this.btnReconfigurarTelegram.Visible = false;

            this.btnBorrarTelegram.AutoSize = true;
            this.btnBorrarTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBorrarTelegram.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnBorrarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrarTelegram.FlatAppearance.BorderSize = 0;
            this.btnBorrarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrarTelegram.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBorrarTelegram.ForeColor = System.Drawing.Color.White;
            this.btnBorrarTelegram.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnBorrarTelegram.MinimumSize = new System.Drawing.Size(160, 46);
            this.btnBorrarTelegram.Name = "btnBorrarTelegram";
            this.btnBorrarTelegram.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.btnBorrarTelegram.Tag = "NoTema";
            this.btnBorrarTelegram.Text = "🗑️ Borrar Bot";
            this.btnBorrarTelegram.UseVisualStyleBackColor = false;
            this.btnBorrarTelegram.Visible = false;

            this.btnCerrarTelegram.AutoSize = true;
            this.btnCerrarTelegram.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCerrarTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarTelegram.FlatAppearance.BorderSize = 0;
            this.btnCerrarTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarTelegram.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrarTelegram.Margin = new System.Windows.Forms.Padding(0);
            this.btnCerrarTelegram.MinimumSize = new System.Drawing.Size(130, 46);
            this.btnCerrarTelegram.Name = "btnCerrarTelegram";
            this.btnCerrarTelegram.Padding = new System.Windows.Forms.Padding(18, 8, 18, 8);
            this.btnCerrarTelegram.Tag = "Secundario";
            this.btnCerrarTelegram.Text = "Cerrar";

            // 
            // pnlModalTutorialTg
            // 
            this.pnlModalTutorialTg.AutoSize = true;
            this.pnlModalTutorialTg.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlModalTutorialTg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModalTutorialTg.Controls.Add(this.tlpModalTutorialTg);
            this.pnlModalTutorialTg.Location = new System.Drawing.Point(200, 80);
            this.pnlModalTutorialTg.MinimumSize = new System.Drawing.Size(700, 0);
            this.pnlModalTutorialTg.Name = "pnlModalTutorialTg";
            this.pnlModalTutorialTg.Visible = false;

            this.tlpModalTutorialTg.AutoSize = true;
            this.tlpModalTutorialTg.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpModalTutorialTg.BackColor = System.Drawing.Color.Transparent;
            this.tlpModalTutorialTg.ColumnCount = 1;
            this.tlpModalTutorialTg.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpModalTutorialTg.Controls.Add(this.lblTituloTutorialTg, 0, 0);
            this.tlpModalTutorialTg.Controls.Add(this.lblPasosTutorialTg, 0, 1);
            this.tlpModalTutorialTg.Controls.Add(this.btnVolverTutorialTg, 0, 2);
            this.tlpModalTutorialTg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpModalTutorialTg.Name = "tlpModalTutorialTg";
            this.tlpModalTutorialTg.Padding = new System.Windows.Forms.Padding(24, 20, 24, 22);
            this.tlpModalTutorialTg.RowCount = 3;
            this.tlpModalTutorialTg.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpModalTutorialTg.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpModalTutorialTg.RowStyles.Add(new System.Windows.Forms.RowStyle());

            this.lblTituloTutorialTg.AutoSize = true;
            this.lblTituloTutorialTg.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTituloTutorialTg.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblTituloTutorialTg.MaximumSize = new System.Drawing.Size(660, 0);
            this.lblTituloTutorialTg.Name = "lblTituloTutorialTg";
            this.lblTituloTutorialTg.Text = "📖 Tutorial: Cómo Configurar tu Bot de Respaldos";

            this.lblPasosTutorialTg.AutoSize = true;
            this.lblPasosTutorialTg.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            this.lblPasosTutorialTg.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.lblPasosTutorialTg.MaximumSize = new System.Drawing.Size(660, 0);
            this.lblPasosTutorialTg.Name = "lblPasosTutorialTg";
            this.lblPasosTutorialTg.Text =
                "PASO 1 — Crear el Bot en Telegram:\r\n" +
                "• Abre Telegram en tu celular o computadora, busca @BotFather (verificado con tilde azul) y presiona Iniciar.\r\n" +
                "• Escribe y envía el comando:  /newbot\r\n\r\n" +
                "PASO 2 — Obtener el Token del Bot:\r\n" +
                "• @BotFather te pedirá un nombre (ej: Respaldos Gimnasio) y luego un usuario terminado en 'bot' (ej: ControlGymBackup_bot).\r\n" +
                "• Al finalizar te entregará un código llamado HTTP API Token. Cópialo completo.\r\n\r\n" +
                "PASO 3 — Activar el chat con tu Bot (¡Muy importante!):\r\n" +
                "• Busca el usuario de tu bot recién creado en Telegram, ábrelo y presiona Iniciar (o envíale /start).\r\n" +
                "• Si omites este paso, Telegram bloqueará el envío de archivos por seguridad.\r\n\r\n" +
                "PASO 4 — Obtener tu Chat ID personal:\r\n" +
                "• Busca @userinfobot en Telegram, presiona Iniciar y copia el número que aparece junto a 'Id'.\r\n\r\n" +
                "PASO 5 — Vincular en Control Gym:\r\n" +
                "• Pega ambos datos en el formulario anterior y presiona «Enviar Mensaje de Prueba y Verificar».";

            this.btnVolverTutorialTg.AutoSize = true;
            this.btnVolverTutorialTg.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnVolverTutorialTg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVolverTutorialTg.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnVolverTutorialTg.FlatAppearance.BorderSize = 0;
            this.btnVolverTutorialTg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolverTutorialTg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVolverTutorialTg.Margin = new System.Windows.Forms.Padding(0);
            this.btnVolverTutorialTg.MinimumSize = new System.Drawing.Size(0, 44);
            this.btnVolverTutorialTg.Name = "btnVolverTutorialTg";
            this.btnVolverTutorialTg.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.btnVolverTutorialTg.Tag = "Primario";
            this.btnVolverTutorialTg.Text = "⬅️ Entendido, volver a la configuración";

            // 
            // pnlOverlayRecorte & pnlModalRecorte
            // 
            this.pnlOverlayRecorte.Controls.Add(this.pnlModalRecorte);
            this.pnlOverlayRecorte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverlayRecorte.Name = "pnlOverlayRecorte";
            this.pnlOverlayRecorte.Visible = false;

            this.pnlModalRecorte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModalRecorte.Controls.Add(this.btnCancelarRecorte);
            this.pnlModalRecorte.Controls.Add(this.btnAplicarRecorte);
            this.pnlModalRecorte.Controls.Add(this.visorRecorte);
            this.pnlModalRecorte.Controls.Add(this.lblAyudaModalRecorte);
            this.pnlModalRecorte.Controls.Add(this.lblTituloModalRecorte);
            this.pnlModalRecorte.Location = new System.Drawing.Point(213, 100);
            this.pnlModalRecorte.Name = "pnlModalRecorte";
            this.pnlModalRecorte.Size = new System.Drawing.Size(700, 490);

            this.lblTituloModalRecorte.AutoSize = true;
            this.lblTituloModalRecorte.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloModalRecorte.Location = new System.Drawing.Point(24, 18);
            this.lblTituloModalRecorte.Name = "lblTituloModalRecorte";
            this.lblTituloModalRecorte.Text = "✂️ Ajustar y Recortar Logo";

            this.lblAyudaModalRecorte.AutoSize = true;
            this.lblAyudaModalRecorte.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAyudaModalRecorte.Location = new System.Drawing.Point(24, 54);
            this.lblAyudaModalRecorte.Name = "lblAyudaModalRecorte";
            this.lblAyudaModalRecorte.Tag = "TextoSecundario";
            this.lblAyudaModalRecorte.Text = "Arrastrá el recuadro para encuadrar o tirá de las esquinas para cambiar el tamaño.";

            this.visorRecorte.ColorAcento = System.Drawing.Color.FromArgb(37, 99, 235);
            this.visorRecorte.Location = new System.Drawing.Point(24, 86);
            this.visorRecorte.Name = "visorRecorte";
            this.visorRecorte.Size = new System.Drawing.Size(650, 320);

            this.btnAplicarRecorte.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAplicarRecorte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicarRecorte.FlatAppearance.BorderSize = 0;
            this.btnAplicarRecorte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicarRecorte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAplicarRecorte.ForeColor = System.Drawing.Color.White;
            this.btnAplicarRecorte.Location = new System.Drawing.Point(24, 424);
            this.btnAplicarRecorte.Name = "btnAplicarRecorte";
            this.btnAplicarRecorte.Size = new System.Drawing.Size(450, 44);
            this.btnAplicarRecorte.Text = "✅ Aplicar Recorte";
            this.btnAplicarRecorte.UseVisualStyleBackColor = false;

            this.btnCancelarRecorte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarRecorte.FlatAppearance.BorderSize = 0;
            this.btnCancelarRecorte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarRecorte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelarRecorte.Location = new System.Drawing.Point(490, 424);
            this.btnCancelarRecorte.Name = "btnCancelarRecorte";
            this.btnCancelarRecorte.Size = new System.Drawing.Size(184, 44);
            this.btnCancelarRecorte.Tag = "Secundario";
            this.btnCancelarRecorte.Text = "Cancelar";

            // 
            // FrmConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1126, 723);
            this.Controls.Add(this.pnlOverlayTelegram);
            this.Controls.Add(this.pnlOverlayLicencia);
            this.Controls.Add(this.tlpTarjetas);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmConfiguracion";
            this.Text = "Ajustes";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpTarjetas.ResumeLayout(false);
            this.pnlApariencia.ResumeLayout(false);
            this.pnlApariencia.PerformLayout();
            this.tlpApariencia.ResumeLayout(false);
            this.tlpApariencia.PerformLayout();
            this.pnlRbModo.ResumeLayout(false);
            this.pnlPreferencias.ResumeLayout(false);
            this.pnlPreferencias.PerformLayout();
            this.tlpPreferencias.ResumeLayout(false);
            this.tlpPreferencias.PerformLayout();
            this.pnlLogoControles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoPreview)).EndInit();
            this.pnlBackupBotones.ResumeLayout(false);
            this.pnlSeguridad.ResumeLayout(false);
            this.tlpSeguridad.ResumeLayout(false);
            this.tlpSeguridad.PerformLayout();
            this.pnlRbSeguridad.ResumeLayout(false);
            this.pnlLicencia.ResumeLayout(false);
            this.tlpLicencia.ResumeLayout(false);
            this.tlpLicencia.PerformLayout();
            this.pnlOverlayLicencia.ResumeLayout(false);
            this.pnlModalLicencia.ResumeLayout(false);
            this.pnlModalLicencia.PerformLayout();
            this.pnlOverlayTelegram.ResumeLayout(false);
            this.pnlModalTelegram.ResumeLayout(false);
            this.tlpModalTelegram.ResumeLayout(false);
            this.tlpModalTelegram.PerformLayout();
            this.pnlBotConfigurado.ResumeLayout(false);
            this.pnlBotConfigurado.PerformLayout();
            this.tlpBotConfigurado.ResumeLayout(false);
            this.tlpBotConfigurado.PerformLayout();
            this.flpFrecuenciaTelegram.ResumeLayout(false);
            this.flpFrecuenciaTelegram.PerformLayout();
            this.flpBotonesTelegram.ResumeLayout(false);
            this.flpBotonesTelegram.PerformLayout();
            this.pnlModalTutorialTg.ResumeLayout(false);
            this.pnlModalTutorialTg.PerformLayout();
            this.tlpModalTutorialTg.ResumeLayout(false);
            this.tlpModalTutorialTg.PerformLayout();
            this.pnlOverlayRecorte.ResumeLayout(false);
            this.pnlModalRecorte.ResumeLayout(false);
            this.pnlModalRecorte.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.TableLayoutPanel tlpTarjetas;

        private System.Windows.Forms.Panel pnlApariencia;
        private System.Windows.Forms.TableLayoutPanel tlpApariencia;
        private System.Windows.Forms.Label lblAparienciaTitulo;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Panel pnlRbModo;
        private System.Windows.Forms.RadioButton rbModoClaro;
        private System.Windows.Forms.RadioButton rbModoOscuro;
        private System.Windows.Forms.Label lblEnfasis;
        private System.Windows.Forms.ComboBox cbEnfasis;
        private System.Windows.Forms.Label lblFuente;
        private System.Windows.Forms.ComboBox cbFuente;
        private System.Windows.Forms.Label lblTamanio;
        private System.Windows.Forms.ComboBox cbTamanio;
        private System.Windows.Forms.Label lblIniciarEn;
        private System.Windows.Forms.ComboBox cbIniciarEn;

        private System.Windows.Forms.Panel pnlPreferencias;
        private System.Windows.Forms.TableLayoutPanel tlpPreferencias;
        private System.Windows.Forms.Label lblPreferenciasTitulo;
        private System.Windows.Forms.Label lblNombreGimnasio;
        private System.Windows.Forms.TextBox txtNombreGimnasio;
        private System.Windows.Forms.Label lblLogoGimnasio;
        private System.Windows.Forms.Panel pnlLogoControles;
        private System.Windows.Forms.PictureBox pbLogoPreview;
        private System.Windows.Forms.Button btnSeleccionarLogo;
        private System.Windows.Forms.Button btnQuitarLogo;
        private System.Windows.Forms.CheckBox chkActivarSonidos;
        private System.Windows.Forms.CheckBox chkActivarVoz;
        private System.Windows.Forms.Label lblBackupTelegram;
        private System.Windows.Forms.Panel pnlBackupBotones;
        private System.Windows.Forms.Button btnConfigurarTelegram;
        private System.Windows.Forms.Button btnBackupAhora;
        private System.Windows.Forms.Label lblEstadoBackup;

        private System.Windows.Forms.Panel pnlSeguridad;
        private System.Windows.Forms.TableLayoutPanel tlpSeguridad;
        private System.Windows.Forms.Label lblSeguridadTitulo;
        private System.Windows.Forms.Label lblVerificacion;
        private System.Windows.Forms.Panel pnlRbSeguridad;
        private System.Windows.Forms.RadioButton rbTeclado;
        private System.Windows.Forms.RadioButton rbHuella;

        private System.Windows.Forms.Panel pnlLicencia;
        private System.Windows.Forms.TableLayoutPanel tlpLicencia;
        private System.Windows.Forms.Label lblLicenciaTitulo;
        private System.Windows.Forms.Label lblLicenciaDesc;
        private System.Windows.Forms.Button btnVerEstadoLicencia;

        private System.Windows.Forms.Panel pnlOverlayLicencia;
        private System.Windows.Forms.Panel pnlModalLicencia;
        private System.Windows.Forms.Label lblTituloModalLic;
        private System.Windows.Forms.Label lblEstadoLicModal;
        private System.Windows.Forms.Label lblPlanModal;
        private System.Windows.Forms.Label lblVencimientoModal;
        private System.Windows.Forms.Label lblDiasRestantesModal;
        private System.Windows.Forms.Label lblHwidModal;
        private System.Windows.Forms.TextBox txtHwidModal;
        private System.Windows.Forms.Button btnCopiarHwidModal;
        private System.Windows.Forms.Label lblNuevaClaveModal;
        private System.Windows.Forms.TextBox txtNuevaClaveModal;
        private System.Windows.Forms.Button btnActivarLicenciaModal;
        private System.Windows.Forms.Button btnCerrarModalLic;

        private System.Windows.Forms.Panel pnlOverlayTelegram;
        private System.Windows.Forms.Panel pnlModalTelegram;
        private System.Windows.Forms.TableLayoutPanel tlpModalTelegram;
        private System.Windows.Forms.Label lblTituloModalTg;
        private System.Windows.Forms.Label lblGuiaModalTg;
        private System.Windows.Forms.Button btnTutorialTelegram;
        private System.Windows.Forms.Label lblBotToken;
        private System.Windows.Forms.TextBox txtBotToken;
        private System.Windows.Forms.Label lblChatId;
        private System.Windows.Forms.TextBox txtChatId;
        private System.Windows.Forms.Panel pnlBotConfigurado;
        private System.Windows.Forms.TableLayoutPanel tlpBotConfigurado;
        private System.Windows.Forms.Label lblBotConfiguradoTitulo;
        private System.Windows.Forms.Label lblBotConfiguradoDetalle;
        private System.Windows.Forms.FlowLayoutPanel flpFrecuenciaTelegram;
        private System.Windows.Forms.CheckBox chkBackupAutoTg;
        private System.Windows.Forms.ComboBox cbFrecuenciaTelegram;
        private System.Windows.Forms.Button btnProbarTelegram;
        private System.Windows.Forms.FlowLayoutPanel flpBotonesTelegram;
        private System.Windows.Forms.Button btnGuardarTelegram;
        private System.Windows.Forms.Button btnReconfigurarTelegram;
        private System.Windows.Forms.Button btnBorrarTelegram;
        private System.Windows.Forms.Button btnCerrarTelegram;

        private System.Windows.Forms.Panel pnlModalTutorialTg;
        private System.Windows.Forms.TableLayoutPanel tlpModalTutorialTg;
        private System.Windows.Forms.Label lblTituloTutorialTg;
        private System.Windows.Forms.Label lblPasosTutorialTg;
        private System.Windows.Forms.Button btnVolverTutorialTg;

        private System.Windows.Forms.Button btnRestablecer;
        private System.Windows.Forms.Label lblLimiteAcceso;
        private System.Windows.Forms.ComboBox cbLimiteAcceso;
        private System.Windows.Forms.Panel pnlOverlayRecorte;
        private System.Windows.Forms.Panel pnlModalRecorte;
        private System.Windows.Forms.Label lblTituloModalRecorte;
        private System.Windows.Forms.Label lblAyudaModalRecorte;
        private Control_Gym.Capa_de_presentacion.VisorRecorteLogo visorRecorte;
        private System.Windows.Forms.Button btnAplicarRecorte;
        private System.Windows.Forms.Button btnCancelarRecorte;
        private System.Windows.Forms.Label lblSonidosAlertas;
    }
}