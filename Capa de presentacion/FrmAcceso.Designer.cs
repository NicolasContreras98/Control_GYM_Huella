namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAcceso
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardTop = new System.Windows.Forms.Panel();
            this.tlpTopInner = new System.Windows.Forms.TableLayoutPanel();
            this.lblInstruccion = new System.Windows.Forms.Label();
            this.pnlInputContenedor = new System.Windows.Forms.Panel();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.pnlBordeHuella = new System.Windows.Forms.Panel();
            this.picFPImg = new System.Windows.Forms.PictureBox();
            this.lblTituloTop = new System.Windows.Forms.Label();
            this.pnlCardDatos = new System.Windows.Forms.Panel();
            this.tlpSocioDetalles = new System.Windows.Forms.TableLayoutPanel();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblFin = new System.Windows.Forms.Label();
            this.lblDiasRestantes = new System.Windows.Forms.Label();
            this.lblValorTipoMembresia = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTipoMembresia = new System.Windows.Forms.Label();
            this.pnlSocioTop = new System.Windows.Forms.Panel();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.picPerfil = new System.Windows.Forms.PictureBox();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.pnlCardEstado = new System.Windows.Forms.Panel();
            this.lblEstadoAcceso = new System.Windows.Forms.Label();
            this.lblTituloEstado = new System.Windows.Forms.Label();
            this.tlpPrincipal.SuspendLayout();
            this.pnlCardTop.SuspendLayout();
            this.tlpTopInner.SuspendLayout();
            this.pnlInputContenedor.SuspendLayout();
            this.pnlBordeHuella.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).BeginInit();
            this.pnlCardDatos.SuspendLayout();
            this.tlpSocioDetalles.SuspendLayout();
            this.pnlSocioTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerfil)).BeginInit();
            this.pnlCardEstado.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 12000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrincipal.Controls.Add(this.pnlCardTop, 0, 0);
            this.tlpPrincipal.Controls.Add(this.pnlCardDatos, 0, 1);
            this.tlpPrincipal.Controls.Add(this.pnlCardEstado, 1, 1);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(15, 15);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1096, 693);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // pnlCardTop
            // 
            this.pnlCardTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpPrincipal.SetColumnSpan(this.pnlCardTop, 2);
            this.pnlCardTop.Controls.Add(this.tlpTopInner);
            this.pnlCardTop.Controls.Add(this.lblTituloTop);
            this.pnlCardTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardTop.Location = new System.Drawing.Point(10, 10);
            this.pnlCardTop.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardTop.Name = "pnlCardTop";
            this.pnlCardTop.Size = new System.Drawing.Size(1076, 222);
            this.pnlCardTop.TabIndex = 0;
            // 
            // tlpTopInner
            // 
            this.tlpTopInner.ColumnCount = 2;
            this.tlpTopInner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTopInner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTopInner.Controls.Add(this.lblInstruccion, 0, 0);
            this.tlpTopInner.Controls.Add(this.pnlInputContenedor, 1, 0);
            this.tlpTopInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTopInner.Location = new System.Drawing.Point(0, 50);
            this.tlpTopInner.Name = "tlpTopInner";
            this.tlpTopInner.RowCount = 1;
            this.tlpTopInner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTopInner.Size = new System.Drawing.Size(1074, 170);
            this.tlpTopInner.TabIndex = 0;
            // 
            // lblInstruccion
            // 
            this.lblInstruccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInstruccion.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblInstruccion.Location = new System.Drawing.Point(3, 0);
            this.lblInstruccion.Name = "lblInstruccion";
            this.lblInstruccion.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblInstruccion.Size = new System.Drawing.Size(531, 170);
            this.lblInstruccion.TabIndex = 0;
            this.lblInstruccion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlInputContenedor
            // 
            this.pnlInputContenedor.Controls.Add(this.txtDni);
            this.pnlInputContenedor.Controls.Add(this.pnlBordeHuella);
            this.pnlInputContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInputContenedor.Location = new System.Drawing.Point(540, 3);
            this.pnlInputContenedor.Name = "pnlInputContenedor";
            this.pnlInputContenedor.Size = new System.Drawing.Size(531, 164);
            this.pnlInputContenedor.TabIndex = 1;
            // 
            // txtDni
            // 
            this.txtDni.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtDni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold);
            this.txtDni.Location = new System.Drawing.Point(10, 26);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(400, 114);
            this.txtDni.TabIndex = 0;
            this.txtDni.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlBordeHuella
            // 
            this.pnlBordeHuella.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.pnlBordeHuella.Controls.Add(this.picFPImg);
            this.pnlBordeHuella.Location = new System.Drawing.Point(10, 6);
            this.pnlBordeHuella.Name = "pnlBordeHuella";
            this.pnlBordeHuella.Padding = new System.Windows.Forms.Padding(4);
            this.pnlBordeHuella.Size = new System.Drawing.Size(150, 150);
            this.pnlBordeHuella.TabIndex = 1;
            // 
            // picFPImg
            // 
            this.picFPImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFPImg.Location = new System.Drawing.Point(4, 4);
            this.picFPImg.Name = "picFPImg";
            this.picFPImg.Size = new System.Drawing.Size(142, 142);
            this.picFPImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFPImg.TabIndex = 0;
            this.picFPImg.TabStop = false;
            // 
            // lblTituloTop
            // 
            this.lblTituloTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTituloTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloTop.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloTop.ForeColor = System.Drawing.Color.White;
            this.lblTituloTop.Location = new System.Drawing.Point(0, 0);
            this.lblTituloTop.Name = "lblTituloTop";
            this.lblTituloTop.Size = new System.Drawing.Size(1074, 50);
            this.lblTituloTop.TabIndex = 2;
            this.lblTituloTop.Tag = "FondoSecundario";
            this.lblTituloTop.Text = "🛡️ CONTROL DE ACCESO";
            this.lblTituloTop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardDatos
            // 
            this.pnlCardDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDatos.Controls.Add(this.tlpSocioDetalles);
            this.pnlCardDatos.Controls.Add(this.pnlSocioTop);
            this.pnlCardDatos.Controls.Add(this.lblTituloDatos);
            this.pnlCardDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardDatos.Location = new System.Drawing.Point(10, 252);
            this.pnlCardDatos.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardDatos.Name = "pnlCardDatos";
            this.pnlCardDatos.Size = new System.Drawing.Size(528, 431);
            this.pnlCardDatos.TabIndex = 1;
            // 
            // tlpSocioDetalles
            // 
            this.tlpSocioDetalles.ColumnCount = 2;
            this.tlpSocioDetalles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSocioDetalles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSocioDetalles.Controls.Add(this.lblInicio, 1, 0);
            this.tlpSocioDetalles.Controls.Add(this.lblFin, 1, 1);
            this.tlpSocioDetalles.Controls.Add(this.lblDiasRestantes, 1, 2);
            this.tlpSocioDetalles.Controls.Add(this.lblValorTipoMembresia, 1, 3);
            this.tlpSocioDetalles.Controls.Add(this.label2, 0, 0);
            this.tlpSocioDetalles.Controls.Add(this.label3, 0, 1);
            this.tlpSocioDetalles.Controls.Add(this.label4, 0, 2);
            this.tlpSocioDetalles.Controls.Add(this.lblTipoMembresia, 0, 3);
            this.tlpSocioDetalles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSocioDetalles.Location = new System.Drawing.Point(0, 240);
            this.tlpSocioDetalles.Name = "tlpSocioDetalles";
            this.tlpSocioDetalles.RowCount = 4;
            this.tlpSocioDetalles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSocioDetalles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSocioDetalles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSocioDetalles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSocioDetalles.Size = new System.Drawing.Size(526, 189);
            this.tlpSocioDetalles.TabIndex = 2;
            // 
            // lblInicio
            // 
            this.lblInicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInicio.AutoSize = true;
            this.lblInicio.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblInicio.Location = new System.Drawing.Point(266, 5);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(0, 37);
            this.lblInicio.TabIndex = 1;
            // 
            // lblFin
            // 
            this.lblFin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFin.AutoSize = true;
            this.lblFin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblFin.Location = new System.Drawing.Point(266, 52);
            this.lblFin.Name = "lblFin";
            this.lblFin.Size = new System.Drawing.Size(0, 37);
            this.lblFin.TabIndex = 3;
            // 
            // lblDiasRestantes
            // 
            this.lblDiasRestantes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiasRestantes.AutoSize = true;
            this.lblDiasRestantes.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDiasRestantes.Location = new System.Drawing.Point(266, 97);
            this.lblDiasRestantes.Name = "lblDiasRestantes";
            this.lblDiasRestantes.Size = new System.Drawing.Size(0, 41);
            this.lblDiasRestantes.TabIndex = 5;
            // 
            // lblValorTipoMembresia
            // 
            this.lblValorTipoMembresia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblValorTipoMembresia.AutoSize = true;
            this.lblValorTipoMembresia.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValorTipoMembresia.Location = new System.Drawing.Point(266, 146);
            this.lblValorTipoMembresia.Name = "lblValorTipoMembresia";
            this.lblValorTipoMembresia.Size = new System.Drawing.Size(0, 37);
            this.lblValorTipoMembresia.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.label2.Location = new System.Drawing.Point(137, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 32);
            this.label2.TabIndex = 0;
            this.label2.Text = "📅 Inicio :";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.label3.Location = new System.Drawing.Point(61, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(199, 32);
            this.label3.TabIndex = 2;
            this.label3.Text = "⏳ Vencimiento :";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(26, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(234, 32);
            this.label4.TabIndex = 4;
            this.label4.Text = "⚡ Días Restantes :";
            // 
            // lblTipoMembresia
            // 
            this.lblTipoMembresia.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTipoMembresia.AutoSize = true;
            this.lblTipoMembresia.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTipoMembresia.Location = new System.Drawing.Point(10, 149);
            this.lblTipoMembresia.Name = "lblTipoMembresia";
            this.lblTipoMembresia.Size = new System.Drawing.Size(250, 32);
            this.lblTipoMembresia.TabIndex = 6;
            this.lblTipoMembresia.Text = "🎟️ Tipo de Membresía :";
            // 
            // pnlSocioTop
            // 
            this.pnlSocioTop.Controls.Add(this.lblNombreCompleto);
            this.pnlSocioTop.Controls.Add(this.picPerfil);
            this.pnlSocioTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSocioTop.Location = new System.Drawing.Point(0, 50);
            this.pnlSocioTop.Name = "pnlSocioTop";
            this.pnlSocioTop.Size = new System.Drawing.Size(526, 190);
            this.pnlSocioTop.TabIndex = 1;
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblNombreCompleto.Location = new System.Drawing.Point(180, 20);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(310, 150);
            this.lblNombreCompleto.TabIndex = 1;
            this.lblNombreCompleto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picPerfil
            // 
            this.picPerfil.Location = new System.Drawing.Point(20, 20);
            this.picPerfil.Name = "picPerfil";
            this.picPerfil.Size = new System.Drawing.Size(150, 150);
            this.picPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPerfil.TabIndex = 0;
            this.picPerfil.TabStop = false;
            // 
            // lblTituloDatos
            // 
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.White;
            this.lblTituloDatos.Location = new System.Drawing.Point(0, 0);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(526, 50);
            this.lblTituloDatos.TabIndex = 0;
            this.lblTituloDatos.Tag = "FondoSecundario";
            this.lblTituloDatos.Text = "👤 DATOS DEL SOCIO";
            this.lblTituloDatos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardEstado
            // 
            this.pnlCardEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardEstado.Controls.Add(this.lblEstadoAcceso);
            this.pnlCardEstado.Controls.Add(this.lblTituloEstado);
            this.pnlCardEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardEstado.Location = new System.Drawing.Point(558, 252);
            this.pnlCardEstado.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardEstado.Name = "pnlCardEstado";
            this.pnlCardEstado.Size = new System.Drawing.Size(528, 431);
            this.pnlCardEstado.TabIndex = 2;
            // 
            // lblEstadoAcceso
            // 
            this.lblEstadoAcceso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoAcceso.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblEstadoAcceso.Location = new System.Drawing.Point(0, 50);
            this.lblEstadoAcceso.Name = "lblEstadoAcceso";
            this.lblEstadoAcceso.Size = new System.Drawing.Size(526, 379);
            this.lblEstadoAcceso.TabIndex = 1;
            this.lblEstadoAcceso.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloEstado
            // 
            this.lblTituloEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTituloEstado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloEstado.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloEstado.ForeColor = System.Drawing.Color.White;
            this.lblTituloEstado.Location = new System.Drawing.Point(0, 0);
            this.lblTituloEstado.Name = "lblTituloEstado";
            this.lblTituloEstado.Size = new System.Drawing.Size(526, 50);
            this.lblTituloEstado.TabIndex = 0;
            this.lblTituloEstado.Tag = "FondoSecundario";
            this.lblTituloEstado.Text = "📊 RESULTADO DE VERIFICACIÓN";
            this.lblTituloEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmAcceso
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1126, 723);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAcceso";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Verificación";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmChequeo_FormClosing);
            this.Leave += new System.EventHandler(this.FrmChequeo_Leave);
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlCardTop.ResumeLayout(false);
            this.tlpTopInner.ResumeLayout(false);
            this.pnlInputContenedor.ResumeLayout(false);
            this.pnlInputContenedor.PerformLayout();
            this.pnlBordeHuella.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).EndInit();
            this.pnlCardDatos.ResumeLayout(false);
            this.tlpSocioDetalles.ResumeLayout(false);
            this.tlpSocioDetalles.PerformLayout();
            this.pnlSocioTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPerfil)).EndInit();
            this.pnlCardEstado.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlCardTop;
        private System.Windows.Forms.TableLayoutPanel tlpTopInner;
        private System.Windows.Forms.Label lblInstruccion;
        private System.Windows.Forms.Panel pnlInputContenedor;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.Panel pnlBordeHuella;
        private System.Windows.Forms.PictureBox picFPImg;
        private System.Windows.Forms.Label lblTituloTop;
        private System.Windows.Forms.Panel pnlCardDatos;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel pnlSocioTop;
        private System.Windows.Forms.PictureBox picPerfil;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.TableLayoutPanel tlpSocioDetalles;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblDiasRestantes;
        private System.Windows.Forms.Label lblTipoMembresia;
        private System.Windows.Forms.Label lblValorTipoMembresia;
        private System.Windows.Forms.Panel pnlCardEstado;
        private System.Windows.Forms.Label lblTituloEstado;
        private System.Windows.Forms.Label lblEstadoAcceso;
    }
}