namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmRoles
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNombreRol = new System.Windows.Forms.Label();
            this.txtNombreRol = new System.Windows.Forms.TextBox();
            this.dgvPermisos = new System.Windows.Forms.DataGridView();

            System.Windows.Forms.DataGridViewTextBoxColumn colIdRol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModalContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermisos)).BeginInit();
            this.SuspendLayout();

            // 
            // dgvGrilla (Heredado de FrmBaseCRUD)
            // 
            this.dgvGrilla.AutoGenerateColumns = false;
            colIdRol.DataPropertyName = "id_rol";
            colIdRol.Name = "id_rol";
            colIdRol.Visible = false;

            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Nombre del Rol / Perfil";
            colNombre.Name = "nombre";
            colNombre.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // 🌟 Aseguramos que atrape la cadena 'ACTIVO' o 'INACTIVO' de la base de datos
            colEstado.DataPropertyName = "estado";
            colEstado.HeaderText = "Estado";
            colEstado.Name = "estado";
            colEstado.Visible = false; // 🌟 Recomendado: Poner en true para ver el estado al filtrar por inactivos
            colEstado.Width = 100;

            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colIdRol, colNombre, colEstado });

            // 
            // lblTituloModulo (Heredado)
            // 
            this.lblTituloModulo.Text = "🛡️ GESTIÓN DE ROLES";

            // 
            // lblNombreRol
            // 
            this.lblNombreRol.AutoSize = true;
            this.lblNombreRol.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblNombreRol.Location = new System.Drawing.Point(20, 20);
            this.lblNombreRol.Name = "lblNombreRol";
            this.lblNombreRol.Size = new System.Drawing.Size(126, 17);
            this.lblNombreRol.TabIndex = 0;
            this.lblNombreRol.Text = "* Nombre del Rol:";

            // 
            // txtNombreRol
            // 
            this.txtNombreRol.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreRol.Location = new System.Drawing.Point(20, 45);
            this.txtNombreRol.Name = "txtNombreRol";
            this.txtNombreRol.Size = new System.Drawing.Size(696, 25);
            this.txtNombreRol.TabIndex = 1;

            // 
            // dgvPermisos
            // 
            this.dgvPermisos.AllowUserToAddRows = false;
            this.dgvPermisos.AllowUserToDeleteRows = false;
            this.dgvPermisos.AllowUserToResizeRows = false;
            this.dgvPermisos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermisos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPermisos.Location = new System.Drawing.Point(20, 85);
            this.dgvPermisos.Name = "dgvPermisos";
            this.dgvPermisos.RowHeadersVisible = false;
            this.dgvPermisos.Size = new System.Drawing.Size(696, 300);
            this.dgvPermisos.TabIndex = 2;

            // 
            // pnlModalContenido (Heredado)
            // 
            this.pnlModalContenido.Controls.Add(this.lblNombreRol);
            this.pnlModalContenido.Controls.Add(this.txtNombreRol);
            this.pnlModalContenido.Controls.Add(this.dgvPermisos);

            // 
            // FrmRoles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmRoles";
            this.Text = "Gestión de Roles";
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermisos)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblNombreRol;
        private System.Windows.Forms.TextBox txtNombreRol;
        private System.Windows.Forms.DataGridView dgvPermisos;
    }
}