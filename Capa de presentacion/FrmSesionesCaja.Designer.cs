namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmSesionesCaja
    {
        private System.ComponentModel.IContainer components = null;

        // Variables de controles hijos agregados
        private System.Windows.Forms.Label lblEmpleadoModal;
        private System.Windows.Forms.TextBox txtEmpleadoModal;
        private System.Windows.Forms.Label lblMontoInicialModal;
        private System.Windows.Forms.TextBox txtMontoInicialModal;
        private System.Windows.Forms.Label lblMontoRealModal;
        private System.Windows.Forms.TextBox txtMontoRealModal;

        // Definición de columnas estáticas mapeando DataTable para dgvGrilla (Heredada)
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdSesion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCierre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMontoInicial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMontoReal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeorico;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiferencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerfil;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObservaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;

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
            this.lblEmpleadoModal = new System.Windows.Forms.Label();
            this.txtEmpleadoModal = new System.Windows.Forms.TextBox();
            this.lblMontoInicialModal = new System.Windows.Forms.Label();
            this.txtMontoInicialModal = new System.Windows.Forms.TextBox();
            this.lblMontoRealModal = new System.Windows.Forms.Label();
            this.txtMontoRealModal = new System.Windows.Forms.TextBox();

            // Instancias de columnas
            this.colIdSesion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCierre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMontoInicial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMontoReal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTeorico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiferencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerfil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObservaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModalContenido.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo (Control heredado de FrmBaseCRUD)
            // 
            this.lblTituloModulo.Text = "🗃️ HISTORIAL Y GESTIÓN DE CAJAS";

            //
            // dgvGrilla (Control heredado de FrmBaseCRUD)
            //
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdSesion, this.colEstado, this.colApertura, this.colCierre,
            this.colMontoInicial, this.colMontoReal, this.colTeorico,
            this.colDiferencia, this.colPerfil, this.colObservaciones, this.colDni});

            this.dgvGrilla.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvGrilla_CellFormatting);

            // colIdSesion
            this.colIdSesion.DataPropertyName = "id_sesion";
            this.colIdSesion.Name = "colIdSesion";
            this.colIdSesion.HeaderText = "Sesión"; // 🌟 Cambiado de "ID" a "Sesión"

            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.HeaderText = "Condición"; // Muestra ABIERTA o CERRADA

            this.colApertura.DataPropertyName = "Apertura";
            this.colApertura.Name = "colApertura";
            this.colApertura.HeaderText = "Apertura";

            this.colCierre.DataPropertyName = "Cierre";
            this.colCierre.Name = "colCierre";
            this.colCierre.HeaderText = "Cierre";

            this.colMontoInicial.DataPropertyName = "monto_inicial";
            this.colMontoInicial.Name = "colMontoInicial";
            this.colMontoInicial.HeaderText = "Monto Inicial";

            this.colMontoReal.DataPropertyName = "monto_final_real";
            this.colMontoReal.Name = "colMontoReal";
            this.colMontoReal.HeaderText = "Monto Real";

            this.colTeorico.DataPropertyName = "Teórico";
            this.colTeorico.Name = "colTeorico";
            this.colTeorico.HeaderText = "Teórico";

            this.colDiferencia.DataPropertyName = "Diferencia";
            this.colDiferencia.Name = "colDiferencia";
            this.colDiferencia.HeaderText = "Diferencia";

            this.colPerfil.DataPropertyName = "Perfil";
            this.colPerfil.Name = "colPerfil";
            this.colPerfil.HeaderText = "Cajero";

            this.colObservaciones.DataPropertyName = "Observaciones";
            this.colObservaciones.Name = "colObservaciones";
            this.colObservaciones.HeaderText = "Observaciones";

            this.colDni.DataPropertyName = "dni";
            this.colDni.Name = "colDni";
            this.colDni.Visible = false;

            // 
            // lblEmpleadoModal
            // 
            this.lblEmpleadoModal.AutoSize = true;
            this.lblEmpleadoModal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmpleadoModal.Location = new System.Drawing.Point(30, 20);
            this.lblEmpleadoModal.Name = "lblEmpleadoModal";
            this.lblEmpleadoModal.Size = new System.Drawing.Size(117, 23);
            this.lblEmpleadoModal.TabIndex = 0;
            this.lblEmpleadoModal.Text = "👤 Empleado:";

            // 
            // txtEmpleadoModal
            // 
            this.txtEmpleadoModal.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.txtEmpleadoModal.Location = new System.Drawing.Point(30, 45);
            this.txtEmpleadoModal.Name = "txtEmpleadoModal";
            this.txtEmpleadoModal.ReadOnly = true;
            this.txtEmpleadoModal.Size = new System.Drawing.Size(406, 30);
            this.txtEmpleadoModal.TabIndex = 1;
            this.txtEmpleadoModal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // 
            // lblMontoInicialModal
            // 
            this.lblMontoInicialModal.AutoSize = true;
            this.lblMontoInicialModal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMontoInicialModal.Location = new System.Drawing.Point(30, 95);
            this.lblMontoInicialModal.Name = "lblMontoInicialModal";
            this.lblMontoInicialModal.Size = new System.Drawing.Size(143, 23);
            this.lblMontoInicialModal.TabIndex = 2;
            this.lblMontoInicialModal.Text = "💵 Monto Inicial:";

            // 
            // txtMontoInicialModal
            // 
            this.txtMontoInicialModal.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.txtMontoInicialModal.Location = new System.Drawing.Point(30, 120);
            this.txtMontoInicialModal.Name = "txtMontoInicialModal";
            this.txtMontoInicialModal.Size = new System.Drawing.Size(406, 30);
            this.txtMontoInicialModal.TabIndex = 3;
            this.txtMontoInicialModal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // 
            // lblMontoRealModal
            // 
            this.lblMontoRealModal.AutoSize = true;
            this.lblMontoRealModal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMontoRealModal.Location = new System.Drawing.Point(30, 170);
            this.lblMontoRealModal.Name = "lblMontoRealModal";
            this.lblMontoRealModal.Size = new System.Drawing.Size(206, 23);
            this.lblMontoRealModal.TabIndex = 4;
            this.lblMontoRealModal.Text = "💰 Monto Real de Cierre:";

            // 
            // txtMontoRealModal
            // 
            this.txtMontoRealModal.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.txtMontoRealModal.Location = new System.Drawing.Point(30, 195);
            this.txtMontoRealModal.Name = "txtMontoRealModal";
            this.txtMontoRealModal.Size = new System.Drawing.Size(406, 30);
            this.txtMontoRealModal.TabIndex = 5;
            this.txtMontoRealModal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // 
            // pnlModalContenido (Control heredado de FrmBaseCRUD)
            // 
            this.pnlModalContenido.Controls.Add(this.lblEmpleadoModal);
            this.pnlModalContenido.Controls.Add(this.txtEmpleadoModal);
            this.pnlModalContenido.Controls.Add(this.lblMontoInicialModal);
            this.pnlModalContenido.Controls.Add(this.txtMontoInicialModal);
            this.pnlModalContenido.Controls.Add(this.lblMontoRealModal);
            this.pnlModalContenido.Controls.Add(this.txtMontoRealModal);

            // 
            // FrmSesionesCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmSesionesCaja";
            this.Text = "Sesiones de Caja";
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}