namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmMovimientosCaja
    {
        private System.ComponentModel.IContainer components = null;

        // Controles para el Modal
        private System.Windows.Forms.Label lblConceptoModal;
        private System.Windows.Forms.TextBox txtConceptoModal;
        private System.Windows.Forms.Label lblTipoModal;
        private System.Windows.Forms.ComboBox cboTipoModal;
        private System.Windows.Forms.Label lblMontoModal;
        private System.Windows.Forms.TextBox txtMontoModal;
        private System.Windows.Forms.Label lblFormaPagoModal;
        private System.Windows.Forms.ComboBox cboFormaPagoModal;

        // Columnas estáticas del DataGridView
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdMovimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdSesion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedioPago;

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
            this.lblConceptoModal = new System.Windows.Forms.Label();
            this.txtConceptoModal = new System.Windows.Forms.TextBox();
            this.lblTipoModal = new System.Windows.Forms.Label();
            this.cboTipoModal = new System.Windows.Forms.ComboBox();
            this.lblMontoModal = new System.Windows.Forms.Label();
            this.txtMontoModal = new System.Windows.Forms.TextBox();
            this.lblFormaPagoModal = new System.Windows.Forms.Label();
            this.cboFormaPagoModal = new System.Windows.Forms.ComboBox();

            this.colIdMovimiento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdSesion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedioPago = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModalContenido.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo (Control heredado de FrmBaseCRUD)
            // 
            this.lblTituloModulo.Text = "💸 MOVIMIENTOS DE CAJA";

            // 
            // dgvGrilla (Control heredado de FrmBaseCRUD)
            // 
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdMovimiento,
            this.colIdSesion,
            this.colFecha,
            this.colConcepto,
            this.colTipo,
            this.colMonto,
            this.colMedioPago});
            this.dgvGrilla.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvGrilla_CellFormatting);

            // colIdMovimiento
            this.colIdMovimiento.DataPropertyName = "id_movimiento";
            this.colIdMovimiento.HeaderText = "ID";
            this.colIdMovimiento.Name = "colIdMovimiento";
            this.colIdMovimiento.ReadOnly = true;

            // colIdSesion
            this.colIdSesion.DataPropertyName = "id_sesion";
            this.colIdSesion.HeaderText = "Sesión";
            this.colIdSesion.Name = "colIdSesion";
            this.colIdSesion.ReadOnly = true;

            // colFecha
            this.colFecha.DataPropertyName = "fecha";
            this.colFecha.HeaderText = "Fecha y Hora";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;

            // colConcepto
            this.colConcepto.DataPropertyName = "concepto";
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.Name = "colConcepto";
            this.colConcepto.ReadOnly = true;

            // colTipo
            this.colTipo.DataPropertyName = "tipo";
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;

            // colMonto
            this.colMonto.DataPropertyName = "monto";
            this.colMonto.HeaderText = "Monto";
            this.colMonto.Name = "colMonto";
            this.colMonto.ReadOnly = true;

            // colMedioPago
            this.colMedioPago.DataPropertyName = "medio_pago";
            this.colMedioPago.HeaderText = "Forma de Pago";
            this.colMedioPago.Name = "colMedioPago";
            this.colMedioPago.ReadOnly = true;

            // 
            // Modal: Controls
            // 
            this.lblConceptoModal.AutoSize = true;
            this.lblConceptoModal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConceptoModal.Location = new System.Drawing.Point(30, 20);
            this.lblConceptoModal.Text = "📝 Concepto:";

            this.txtConceptoModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConceptoModal.Location = new System.Drawing.Point(30, 45);
            this.txtConceptoModal.Size = new System.Drawing.Size(406, 30);

            this.lblTipoModal.AutoSize = true;
            this.lblTipoModal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoModal.Location = new System.Drawing.Point(30, 90);
            this.lblTipoModal.Text = "🔄 Tipo de Movimiento:";

            this.cboTipoModal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTipoModal.Location = new System.Drawing.Point(30, 115);
            this.cboTipoModal.Size = new System.Drawing.Size(406, 31);

            this.lblMontoModal.AutoSize = true;
            this.lblMontoModal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMontoModal.Location = new System.Drawing.Point(30, 160);
            this.lblMontoModal.Text = "💰 Monto ($):";

            this.txtMontoModal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtMontoModal.Location = new System.Drawing.Point(30, 185);
            this.txtMontoModal.Size = new System.Drawing.Size(406, 30);

            this.lblFormaPagoModal.AutoSize = true;
            this.lblFormaPagoModal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFormaPagoModal.Location = new System.Drawing.Point(30, 230);
            this.lblFormaPagoModal.Text = "💳 Forma de Pago:";

            this.cboFormaPagoModal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormaPagoModal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFormaPagoModal.Location = new System.Drawing.Point(30, 255);
            this.cboFormaPagoModal.Size = new System.Drawing.Size(406, 31);

            // 
            // Agregando controles al Modal Base
            // 
            this.pnlModalContenido.Controls.Add(this.lblConceptoModal);
            this.pnlModalContenido.Controls.Add(this.txtConceptoModal);
            this.pnlModalContenido.Controls.Add(this.lblTipoModal);
            this.pnlModalContenido.Controls.Add(this.cboTipoModal);
            this.pnlModalContenido.Controls.Add(this.lblMontoModal);
            this.pnlModalContenido.Controls.Add(this.txtMontoModal);
            this.pnlModalContenido.Controls.Add(this.lblFormaPagoModal);
            this.pnlModalContenido.Controls.Add(this.cboFormaPagoModal);

            // 
            // FrmMovimientosCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Name = "FrmMovimientosCaja";
            this.Text = "Registro de Movimientos";
            this.pnlModalContenido.ResumeLayout(false);
            this.pnlModalContenido.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}