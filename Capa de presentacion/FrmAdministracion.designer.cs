namespace Control_Gym
{
    partial class FrmAdministracion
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
            this.btnEmpleados = new System.Windows.Forms.Button();
            this.btnTiposMembresia = new System.Windows.Forms.Button();
            this.btnProductos = new System.Windows.Forms.Button();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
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
            this.tlpMenu.ColumnCount = 4;
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpMenu.Controls.Add(this.btnExportarExcel, 3, 0);
            this.tlpMenu.Controls.Add(this.btnEmpleados, 0, 0);
            this.tlpMenu.Controls.Add(this.btnTiposMembresia, 1, 0);
            this.tlpMenu.Controls.Add(this.btnProductos, 2, 0);
            this.tlpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMenu.Location = new System.Drawing.Point(0, 0);
            this.tlpMenu.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMenu.Name = "tlpMenu";
            this.tlpMenu.RowCount = 1;
            this.tlpMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMenu.Size = new System.Drawing.Size(1164, 70);
            this.tlpMenu.TabIndex = 0;
            // 
            // btnEmpleados
            // 
            this.btnEmpleados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmpleados.FlatAppearance.BorderSize = 0;
            this.btnEmpleados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmpleados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEmpleados.Location = new System.Drawing.Point(0, 0);
            this.btnEmpleados.Margin = new System.Windows.Forms.Padding(0);
            this.btnEmpleados.Name = "btnEmpleados";
            this.btnEmpleados.Size = new System.Drawing.Size(291, 70);
            this.btnEmpleados.TabIndex = 0;
            this.btnEmpleados.Text = "👥 PERFILES DE EMPLEADOS";
            this.btnEmpleados.UseVisualStyleBackColor = true;
            this.btnEmpleados.Click += new System.EventHandler(this.btnEmpleados_Click);
            // 
            // btnTiposMembresia
            // 
            this.btnTiposMembresia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTiposMembresia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTiposMembresia.FlatAppearance.BorderSize = 0;
            this.btnTiposMembresia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTiposMembresia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTiposMembresia.Location = new System.Drawing.Point(291, 0);
            this.btnTiposMembresia.Margin = new System.Windows.Forms.Padding(0);
            this.btnTiposMembresia.Name = "btnTiposMembresia";
            this.btnTiposMembresia.Size = new System.Drawing.Size(291, 70);
            this.btnTiposMembresia.TabIndex = 1;
            this.btnTiposMembresia.Text = "💳 TIPOS DE MEMBRESÍA";
            this.btnTiposMembresia.UseVisualStyleBackColor = true;
            this.btnTiposMembresia.Click += new System.EventHandler(this.btnTiposMembresia_Click);
            // 
            // btnProductos
            // 
            this.btnProductos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnProductos.FlatAppearance.BorderSize = 0;
            this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProductos.Location = new System.Drawing.Point(582, 0);
            this.btnProductos.Margin = new System.Windows.Forms.Padding(0);
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Size = new System.Drawing.Size(291, 70);
            this.btnProductos.TabIndex = 4;
            this.btnProductos.Text = "📦 GESTION DE INVENTARIO";
            this.btnProductos.UseVisualStyleBackColor = true;
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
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
            // btnExportarExcel
            // 
            this.btnExportarExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarExcel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExportarExcel.FlatAppearance.BorderSize = 0;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportarExcel.Location = new System.Drawing.Point(873, 0);
            this.btnExportarExcel.Margin = new System.Windows.Forms.Padding(0);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(291, 70);
            this.btnExportarExcel.TabIndex = 5;
            this.btnExportarExcel.Text = "📦 EXPORTAR DATOS A EXCEL";
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // FrmAdministracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1166, 723);
            this.Controls.Add(this.tlpPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAdministracion";
            this.Text = "Módulo de Administración";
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
        private System.Windows.Forms.Button btnEmpleados;
        private System.Windows.Forms.Button btnTiposMembresia;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button btnExportarExcel;
    }
}