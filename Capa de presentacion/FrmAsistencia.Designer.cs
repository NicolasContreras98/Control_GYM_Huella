namespace Control_Gym.Capa_de_presentacion
{
    partial class FrmAsistencia
    {
        private System.ComponentModel.IContainer components = null;

        // 🌟 Declaración estática de columnas
        private System.Windows.Forms.DataGridViewTextBoxColumn id_asistencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn dni_socio;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombre_completo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha_hora;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.id_asistencia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dni_socio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombre_completo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha_hora = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlModalContenido.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Text = "📋 GESTIÓN DE ASISTENCIAS";

            // 
            // dgvGrilla
            // 
            this.dgvGrilla.AutoGenerateColumns = false;
            this.dgvGrilla.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrilla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_asistencia,
            this.dni_socio,
            this.nombre_completo,
            this.colFecha,
            this.fecha_hora});
            this.dgvGrilla.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGrilla.MultiSelect = false;
            this.dgvGrilla.ReadOnly = true;
            this.dgvGrilla.RowHeadersVisible = false;

            // 
            // id_asistencia
            // 
            this.id_asistencia.DataPropertyName = "id_asistencia";
            this.id_asistencia.HeaderText = "ID";
            this.id_asistencia.Name = "id_asistencia";
            this.id_asistencia.Visible = false;

            // 
            // dni_socio
            // 
            this.dni_socio.DataPropertyName = "DNI";
            this.dni_socio.HeaderText = "DNI";
            this.dni_socio.Name = "dni_socio";
            this.dni_socio.Width = 120;

            // 
            // nombre_completo
            // 
            this.nombre_completo.DataPropertyName = "Socio";
            this.nombre_completo.HeaderText = "Socio";
            this.nombre_completo.Name = "nombre_completo";
            this.nombre_completo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // 
            // colFecha
            // 
            this.colFecha.DataPropertyName = "Fecha";
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.Width = 110;
            this.colFecha.DefaultCellStyle.Format = "dd/MM"; // 🌟 Muestra solo día y mes (ej: 13/11)

            // 
            // fecha_hora
            // 
            this.fecha_hora.DataPropertyName = "Hora";
            this.fecha_hora.HeaderText = "Hora de Ingreso";
            this.fecha_hora.Name = "fecha_hora";
            this.fecha_hora.Width = 180;

            // 
            // FrmAsistencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 683);
            this.Name = "FrmAsistencia";
            this.Text = "Control de Asistencias";
            this.pnlModalContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}