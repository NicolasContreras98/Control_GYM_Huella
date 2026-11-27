namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmTipoMembresia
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
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblCantidadDias = new System.Windows.Forms.Label();
            this.txtCantidadDias = new System.Windows.Forms.TextBox();
            this.txtCodTipoMembresia = new System.Windows.Forms.TextBox();

            // 🌟 INSTANCIACIÓN DE COLUMNAS DEL DATAGRIDVIEW
            System.Windows.Forms.DataGridViewTextBoxColumn colCod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            System.Windows.Forms.DataGridViewTextBoxColumn colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn(); // Columna Oculta

            this.pnlModalContenido.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo (Heredado de FrmBaseCRUD)
            // 
            this.lblTituloModulo.Text = "🏷️ TIPOS DE MEMBRESÍA";

            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNombre.Location = new System.Drawing.Point(31, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(97, 20);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "🏷️ Nombre:";

            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(35, 45);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(378, 30);
            this.txtNombre.TabIndex = 2;

            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPrecio.Location = new System.Drawing.Point(31, 90);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(107, 20);
            this.lblPrecio.TabIndex = 3;
            this.lblPrecio.Text = "💵 Precio ($):";

            // 
            // txtPrecio
            // 
            this.txtPrecio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrecio.Location = new System.Drawing.Point(35, 115);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(180, 30);
            this.txtPrecio.TabIndex = 4;
            // 🌟 EVENTOS DE TXTPRECIO
            this.txtPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtPrecio_KeyPress);
            this.txtPrecio.TextChanged += new System.EventHandler(this.TxtPrecio_TextChanged);

            // 
            // lblCantidadDias
            // 
            this.lblCantidadDias.AutoSize = true;
            this.lblCantidadDias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCantidadDias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblCantidadDias.Location = new System.Drawing.Point(229, 90);
            this.lblCantidadDias.Name = "lblCantidadDias";
            this.lblCantidadDias.Size = new System.Drawing.Size(156, 20);
            this.lblCantidadDias.TabIndex = 5;
            this.lblCantidadDias.Text = "📅 Cantidad de Días:";

            // 
            // txtCantidadDias
            // 
            this.txtCantidadDias.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCantidadDias.Location = new System.Drawing.Point(233, 115);
            this.txtCantidadDias.Name = "txtCantidadDias";
            this.txtCantidadDias.Size = new System.Drawing.Size(180, 30);
            this.txtCantidadDias.TabIndex = 6;
            // 🌟 EVENTOS DE TXTCANTIDADDIAS
            this.txtCantidadDias.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtCantidadDias_KeyPress);

            // 
            // txtCodTipoMembresia
            // 
            this.txtCodTipoMembresia.Location = new System.Drawing.Point(380, 20);
            this.txtCodTipoMembresia.Name = "txtCodTipoMembresia";
            this.txtCodTipoMembresia.Size = new System.Drawing.Size(33, 22);
            this.txtCodTipoMembresia.TabIndex = 9;
            this.txtCodTipoMembresia.Visible = false;

            // 
            // dgvGrilla (Heredado de FrmBaseCRUD)
            // 
            // colCod
            colCod.DataPropertyName = "cod_tipo_membresia";
            colCod.HeaderText = "ID";
            colCod.Name = "cod_tipo_membresia";
            colCod.Width = 60;

            // colNombre
            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "nombre";

            // colPrecio
            colPrecio.DataPropertyName = "precio";
            colPrecio.HeaderText = "Precio ($)";
            colPrecio.Name = "precio";
            colPrecio.DefaultCellStyle.Format = "N0";

            // colDias
            colDias.DataPropertyName = "cantidad_dias";
            colDias.HeaderText = "Días de Duración";
            colDias.Name = "cantidad_dias";
            colDias.Width = 120;

            // colEstado (Oculta para lógica de negocio)
            colEstado.DataPropertyName = "estado";
            colEstado.Name = "estado";
            colEstado.Visible = false;

            // dgvGrilla (Heredado de FrmBaseCRUD)
            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colCod, colNombre, colPrecio, colDias, colEstado});

            // 
            // pnlModalContenido
            // 
            this.pnlModalContenido.Controls.Add(this.lblNombre);
            this.pnlModalContenido.Controls.Add(this.txtNombre);
            this.pnlModalContenido.Controls.Add(this.lblPrecio);
            this.pnlModalContenido.Controls.Add(this.txtPrecio);
            this.pnlModalContenido.Controls.Add(this.lblCantidadDias);
            this.pnlModalContenido.Controls.Add(this.txtCantidadDias);
            this.pnlModalContenido.Controls.Add(this.txtCodTipoMembresia);

            // 
            // FrmTipoMembresia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1126, 780);
            this.Name = "FrmTipoMembresia";
            this.Text = "Tipos de Membresía";

            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblCantidadDias;
        private System.Windows.Forms.TextBox txtCantidadDias;
        private System.Windows.Forms.TextBox txtCodTipoMembresia;
    }
}