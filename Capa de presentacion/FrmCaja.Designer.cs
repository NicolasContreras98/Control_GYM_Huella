namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmCaja // Mantenemos FormCaja para no romper las referencias externas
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
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlContenedorFondo = new System.Windows.Forms.Panel();
            this.pnlNavegacion = new System.Windows.Forms.Panel();
            this.tlpMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnFinanzasMensuales = new System.Windows.Forms.Button();
            this.btnInformesCaja = new System.Windows.Forms.Button();
            this.btnTurnoActual = new System.Windows.Forms.Button();
            this.btnSesiones = new System.Windows.Forms.Button();
            this.btnMovimientos = new System.Windows.Forms.Button();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.tlpPrincipal.SuspendLayout();
            this.pnlContenedorFondo.SuspendLayout();
            this.pnlNavegacion.SuspendLayout();
            this.tlpMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlContenedorFondo, 0, 0);
            this.tlpPrincipal.Controls.Add(this.panelContenedor, 0, 1);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 2;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1166, 723);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // pnlContenedorFondo
            // 
            this.pnlContenedorFondo.Controls.Add(this.pnlNavegacion);
            this.pnlContenedorFondo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenedorFondo.Location = new System.Drawing.Point(0, 0);
            this.pnlContenedorFondo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContenedorFondo.Name = "pnlContenedorFondo";
            this.pnlContenedorFondo.Padding = new System.Windows.Forms.Padding(1, 2, 1, 0);
            this.pnlContenedorFondo.Size = new System.Drawing.Size(1166, 72);
            this.pnlContenedorFondo.TabIndex = 0;
            // 
            // pnlNavegacion
            // 
            this.pnlNavegacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlNavegacion.Controls.Add(this.tlpMenu);
            this.pnlNavegacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavegacion.Location = new System.Drawing.Point(1, 2);
            this.pnlNavegacion.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNavegacion.Name = "pnlNavegacion";
            this.pnlNavegacion.Size = new System.Drawing.Size(1164, 70);
            this.pnlNavegacion.TabIndex = 0;
            // 
            // tlpMenu
            // 
            this.tlpMenu.ColumnCount = 5;
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpMenu.Controls.Add(this.btnTurnoActual, 0, 0);
            this.tlpMenu.Controls.Add(this.btnSesiones, 1, 0);
            this.tlpMenu.Controls.Add(this.btnMovimientos, 2, 0);
            this.tlpMenu.Controls.Add(this.btnFinanzasMensuales, 3, 0);
            this.tlpMenu.Controls.Add(this.btnInformesCaja, 4, 0);
            this.tlpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMenu.Location = new System.Drawing.Point(0, 0);
            this.tlpMenu.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMenu.Name = "tlpMenu";
            this.tlpMenu.RowCount = 1;
            this.tlpMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMenu.Size = new System.Drawing.Size(1164, 70);
            this.tlpMenu.TabIndex = 0;
            // 
            // btnFinanzasMensuales
            // 
            this.btnFinanzasMensuales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFinanzasMensuales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFinanzasMensuales.FlatAppearance.BorderSize = 0;
            this.btnFinanzasMensuales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinanzasMensuales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFinanzasMensuales.ForeColor = System.Drawing.Color.White;
            this.btnFinanzasMensuales.Location = new System.Drawing.Point(696, 0);
            this.btnFinanzasMensuales.Margin = new System.Windows.Forms.Padding(0);
            this.btnFinanzasMensuales.Name = "btnFinanzasMensuales";
            this.btnFinanzasMensuales.Size = new System.Drawing.Size(232, 70);
            this.btnFinanzasMensuales.TabIndex = 4;
            this.btnFinanzasMensuales.Text = "📈 INGRESOS Y GASTOS MENSUALES";
            this.btnFinanzasMensuales.UseVisualStyleBackColor = true;
            this.btnFinanzasMensuales.Click += new System.EventHandler(this.btnFinanzasMensuales_Click);
            // 
            // btnInformesCaja
            // 
            this.btnInformesCaja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInformesCaja.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnInformesCaja.FlatAppearance.BorderSize = 0;
            this.btnInformesCaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInformesCaja.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInformesCaja.ForeColor = System.Drawing.Color.White;
            this.btnInformesCaja.Location = new System.Drawing.Point(928, 0);
            this.btnInformesCaja.Margin = new System.Windows.Forms.Padding(0);
            this.btnInformesCaja.Name = "btnInformesCaja";
            this.btnInformesCaja.Size = new System.Drawing.Size(236, 70);
            this.btnInformesCaja.TabIndex = 3;
            this.btnInformesCaja.Text = "📈 INFORMES ESTADISTICOS";
            this.btnInformesCaja.UseVisualStyleBackColor = true;
            this.btnInformesCaja.Click += new System.EventHandler(this.btnInformes_Click);
            // 
            // btnTurnoActual
            // 
            this.btnTurnoActual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTurnoActual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTurnoActual.FlatAppearance.BorderSize = 0;
            this.btnTurnoActual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTurnoActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTurnoActual.ForeColor = System.Drawing.Color.White;
            this.btnTurnoActual.Location = new System.Drawing.Point(0, 0);
            this.btnTurnoActual.Margin = new System.Windows.Forms.Padding(0);
            this.btnTurnoActual.Name = "btnTurnoActual";
            this.btnTurnoActual.Size = new System.Drawing.Size(232, 70);
            this.btnTurnoActual.TabIndex = 0;
            this.btnTurnoActual.Text = "⏱️ TURNO ACTUAL";
            this.btnTurnoActual.UseVisualStyleBackColor = true;
            this.btnTurnoActual.Click += new System.EventHandler(this.btnTurnoActual_Click);
            // 
            // btnSesiones
            // 
            this.btnSesiones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSesiones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSesiones.FlatAppearance.BorderSize = 0;
            this.btnSesiones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSesiones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSesiones.ForeColor = System.Drawing.Color.White;
            this.btnSesiones.Location = new System.Drawing.Point(232, 0);
            this.btnSesiones.Margin = new System.Windows.Forms.Padding(0);
            this.btnSesiones.Name = "btnSesiones";
            this.btnSesiones.Size = new System.Drawing.Size(232, 70);
            this.btnSesiones.TabIndex = 1;
            this.btnSesiones.Text = "🗄️ SESIONES DE CAJA";
            this.btnSesiones.UseVisualStyleBackColor = true;
            this.btnSesiones.Click += new System.EventHandler(this.btnSesiones_Click);
            // 
            // btnMovimientos
            // 
            this.btnMovimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMovimientos.FlatAppearance.BorderSize = 0;
            this.btnMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMovimientos.ForeColor = System.Drawing.Color.White;
            this.btnMovimientos.Location = new System.Drawing.Point(464, 0);
            this.btnMovimientos.Margin = new System.Windows.Forms.Padding(0);
            this.btnMovimientos.Name = "btnMovimientos";
            this.btnMovimientos.Size = new System.Drawing.Size(232, 70);
            this.btnMovimientos.TabIndex = 2;
            this.btnMovimientos.Text = "💸 MOVIMIENTOS DE CAJA";
            this.btnMovimientos.UseVisualStyleBackColor = true;
            this.btnMovimientos.Click += new System.EventHandler(this.btnMovimientos_Click);
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.Transparent;
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 72);
            this.panelContenedor.Margin = new System.Windows.Forms.Padding(0);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1166, 651);
            this.panelContenedor.TabIndex = 1;
            // 
            // FrmCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1166, 723);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCaja";
            this.Text = "Módulo de Caja";
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlContenedorFondo.ResumeLayout(false);
            this.pnlNavegacion.ResumeLayout(false);
            this.tlpMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlContenedorFondo;
        private System.Windows.Forms.Panel pnlNavegacion;
        private System.Windows.Forms.TableLayoutPanel tlpMenu;
        private System.Windows.Forms.Button btnTurnoActual;
        private System.Windows.Forms.Button btnSesiones;
        private System.Windows.Forms.Button btnMovimientos;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button btnInformesCaja;
        private System.Windows.Forms.Button btnFinanzasMensuales;
    }
}