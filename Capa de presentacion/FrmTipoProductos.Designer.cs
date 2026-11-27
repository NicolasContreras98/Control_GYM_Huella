namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmTipoProductos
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
            this.txtCodTipoProducto = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();

            // 🌟 COLUMNAS DEL DATAGRIDVIEW
            System.Windows.Forms.DataGridViewTextBoxColumn colCod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModalContenido.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo (Heredado de FrmBaseCRUD)
            // 
            this.lblTituloModulo.Text = "📦 TIPOS DE PRODUCTO";

            // 
            // txtCodTipoProducto
            // 
            this.txtCodTipoProducto.Location = new System.Drawing.Point(23, 10);
            this.txtCodTipoProducto.Name = "txtCodTipoProducto";
            this.txtCodTipoProducto.Size = new System.Drawing.Size(100, 22);
            this.txtCodTipoProducto.TabIndex = 0;
            this.txtCodTipoProducto.Visible = false;

            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNombre.Location = new System.Drawing.Point(23, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(252, 21);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "* Nombre del tipo de producto:";

            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(27, 60);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.ShortcutsEnabled = false;
            this.txtNombre.Size = new System.Drawing.Size(400, 30);
            this.txtNombre.TabIndex = 2;

            // 
            // dgvGrilla (Heredado de FrmBaseCRUD)
            // 
            colCod.DataPropertyName = "cod_tipo_producto";
            colCod.HeaderText = "ID";
            colCod.Name = "cod_tipo_producto";
            colCod.Width = 80;

            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Nombre del Tipo de Producto";
            colNombre.Name = "nombre";

            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colCod,
            colNombre});

            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.txtCodTipoProducto);
            this.pnlModalContenido.Controls.Add(this.lblNombre);
            this.pnlModalContenido.Controls.Add(this.txtNombre);

            // 
            // FrmTipoProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmTipoProductos";
            this.Text = "Tipos de Productos";
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.ResumeLayout(false);

        }

        protected System.Windows.Forms.TextBox txtCodTipoProducto;
        protected System.Windows.Forms.Label lblNombre;
        protected System.Windows.Forms.TextBox txtNombre;
    }
}