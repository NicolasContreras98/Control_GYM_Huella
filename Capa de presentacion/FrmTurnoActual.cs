using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Control_Gym.Capa_de_datos;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmTurnoActual : Form
    {
        private readonly TurnoActualRepositorio turnoRepo = new TurnoActualRepositorio();
        private readonly CultureInfo cultureAr = new CultureInfo("es-AR");

        private int idCajaActiva = 0;
        private long efectivoEsperadoActual = 0L;
        private string tipoMovimientoActual = "";

        /* ===================================================== */
        /* 1) CONSTRUCTOR                                        */
        /* ===================================================== */
        public FrmTurnoActual()
        {
            InitializeComponent();

            if (pnlMovimiento.Parent != this)
            {
                pnlMovimiento.Parent = this;
            }

            txtMontoMovimiento.MaxLength = 15;
            this.SizeChanged += (s, e) =>
            {
                if (pnlMovimiento.Visible) CentrarPanelMovimiento();
            };
        }

        /* ===================================================== */
        /* 2) INICIALIZACIÓN Y TEMA HÍBRIDO                      */
        /* ===================================================== */
        public void InicializarFormulario()
        {
            InicializarComboMedioPago();
            AplicarTemaLocal();
            CerrarPanelMovimiento();
            CargarDatosTurnoActual();
        }

        private void InicializarComboMedioPago()
        {
            cboMedioPago.Items.Clear();
            cboMedioPago.Items.AddRange(new object[] { "Efectivo", "Transferencia" });
            cboMedioPago.SelectedIndex = 0;
        }

        public void AplicarTemaLocal()
        {
            this.BackColor = TemaManager.FondoPrincipal;
            panelBanner.BackColor = TemaManager.FondoSecundario;
            panelAcciones.BackColor = TemaManager.FondoPrincipal;
            gbMovimientos.BackColor = TemaManager.FondoPrincipal;
            pnlMovimiento.BackColor = TemaManager.FondoSecundario;

            Color textoBase = TemaManager.TextoPrincipal;
            Color textoSuperficie = TemaManager.TextoPrincipal;

            GroupBox[] tarjetas = { gbMontoInicial, gbIngresoCuotas, gbIngresoVentas, gbIngresoExtras, gbEgresos, gbEfectivoEsperado };
            foreach (GroupBox gb in tarjetas)
            {
                gb.BackColor = TemaManager.FondoSecundario;
                gb.ForeColor = textoSuperficie;
            }

            gbMovimientos.ForeColor = textoBase;
            lblEmpleado.ForeColor = textoSuperficie;
            lblApertura.ForeColor = textoSuperficie;

            bool esOscuro = TemaManager.EsModoOscuro;

            lblMontoInicialValor.ForeColor = textoSuperficie;

            lblIngresoCuotasValor.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
            lblIngresoVentasValor.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
            lblIngresoExtras.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
            lblEgresosValor.ForeColor = esOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;
            lblEfectivoEsperadoValor.ForeColor = esOscuro ? Color.FromArgb(96, 165, 250) : Color.MidnightBlue;
            lblEstado.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;

            Label[] labelsModal = { label1, label2, label3, label4, lblTituloMovimiento };
            foreach (Label lbl in labelsModal) lbl.ForeColor = textoSuperficie;

            Color fondoInputs = TemaManager.FondoElemento;
            Color textoInputs = TemaManager.TextoPrincipal;

            txtConceptoMovimiento.BackColor = fondoInputs;
            txtConceptoMovimiento.ForeColor = textoInputs;
            txtMontoMovimiento.BackColor = fondoInputs;
            txtMontoMovimiento.ForeColor = textoInputs;
            cboMedioPago.BackColor = fondoInputs;
            cboMedioPago.ForeColor = textoInputs;

            btnRegistrarIngreso.BackColor = Color.FromArgb(22, 163, 74);
            btnRegistrarIngreso.ForeColor = Color.White;

            btnRegistrarEgreso.BackColor = Color.FromArgb(217, 119, 6);
            btnRegistrarEgreso.ForeColor = Color.White;

            btnCierreCaja.BackColor = Color.FromArgb(220, 38, 38);
            btnCierreCaja.ForeColor = Color.White;

            TemaManager.AplicarTemaDataGridView(dgvMovimientosTurno);
        }

        private void HabilitarAcciones(bool habilitar)
        {
            btnRegistrarIngreso.Enabled = habilitar;
            btnRegistrarEgreso.Enabled = habilitar;
            btnCierreCaja.Enabled = habilitar;
        }

        /* ===================================================== */
        /* 3) GESTIÓN DE DATOS                                   */
        /* ===================================================== */
        public void CargarDatosTurnoActual()
        {
            try
            {
                DataTable dtCaja = turnoRepo.ObtenerCajaActiva();
                bool esOscuro = TemaManager.EsModoOscuro;

                if (dtCaja != null && dtCaja.Rows.Count > 0)
                {
                    DataRow rowCaja = dtCaja.Rows[0];
                    idCajaActiva = rowCaja["id_caja"] != DBNull.Value ? Convert.ToInt32(rowCaja["id_caja"]) : 0;

                    string nombreEmpleado = rowCaja["nombre_empleado"]?.ToString() ?? "Usuario";
                    DateTime fechaApertura = rowCaja["fecha_apertura"] != DBNull.Value
                        ? Convert.ToDateTime(rowCaja["fecha_apertura"])
                        : DateTime.Now;

                    lblEmpleado.Text = $"👤 Perfil: {nombreEmpleado}";
                    lblApertura.Text = $"📅 Apertura: {fechaApertura:dd/MM/yyyy hh:mm tt}";

                    lblEstado.Text = $"🟢 Estado: CAJA ABIERTA (ID: #{idCajaActiva})";
                    lblEstado.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;

                    long montoInicial = rowCaja["monto_inicial"] != DBNull.Value ? Convert.ToInt64(rowCaja["monto_inicial"]) : 0L;
                    long ingresoCuotas = 0L, ingresoVentas = 0L, ingresoExtras = 0L, egresos = 0L;
                    long ingresosEfectivo = 0L, egresosEfectivo = 0L;
                    bool hayMovimientosOperativos = false;

                    DataTable dtTotales = turnoRepo.ObtenerTotalesFinancieros(idCajaActiva);
                    if (dtTotales != null && dtTotales.Rows.Count > 0)
                    {
                        DataRow rowTotales = dtTotales.Rows[0];
                        if (dtTotales.Columns.Contains("TotalCuotas") && rowTotales["TotalCuotas"] != DBNull.Value)
                            ingresoCuotas = Convert.ToInt64(rowTotales["TotalCuotas"]);
                        if (dtTotales.Columns.Contains("TotalVentas") && rowTotales["TotalVentas"] != DBNull.Value)
                            ingresoVentas = Convert.ToInt64(rowTotales["TotalVentas"]);
                    }

                    DataTable dtMovimientos = turnoRepo.ObtenerMovimientosTurno(idCajaActiva);
                    if (dtMovimientos != null)
                    {
                        foreach (DataRow row in dtMovimientos.Rows)
                        {
                            long montoMovimiento = row["monto"] != DBNull.Value ? Convert.ToInt64(row["monto"]) : 0L;
                            string tipo = row["tipo"]?.ToString() ?? string.Empty;
                            string concepto = row["concepto"]?.ToString() ?? string.Empty;
                            string medioPago = row["medio_pago"]?.ToString() ?? "Efectivo";

                            if (concepto.IndexOf("Apertura", StringComparison.OrdinalIgnoreCase) >= 0)
                                continue;

                            hayMovimientosOperativos = true;
                            bool esEfectivo = medioPago.Equals("Efectivo", StringComparison.OrdinalIgnoreCase);

                            if (tipo.Equals("Gasto", StringComparison.OrdinalIgnoreCase))
                            {
                                egresos += montoMovimiento;
                                if (esEfectivo) egresosEfectivo += montoMovimiento;
                            }
                            else if (tipo.Equals("Ingreso", StringComparison.OrdinalIgnoreCase))
                            {
                                if (esEfectivo) ingresosEfectivo += montoMovimiento;

                                bool esCuotaOVenta =
                                    concepto.IndexOf("Venta", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    concepto.IndexOf("Membresía", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    concepto.IndexOf("Renovación", StringComparison.OrdinalIgnoreCase) >= 0;

                                if (!esCuotaOVenta)
                                    ingresoExtras += montoMovimiento;
                            }
                        }
                    }

                    efectivoEsperadoActual = hayMovimientosOperativos
                        ? (montoInicial + ingresosEfectivo) - egresosEfectivo
                        : (montoInicial + ingresoCuotas + ingresoVentas + ingresoExtras) - egresos;

                    lblMontoInicialValor.Text = $"$ {montoInicial.ToString("N0", cultureAr)}";
                    lblIngresoCuotasValor.Text = $"+ $ {ingresoCuotas.ToString("N0", cultureAr)}";
                    lblIngresoVentasValor.Text = $"+ $ {ingresoVentas.ToString("N0", cultureAr)}";
                    lblIngresoExtras.Text = $"+ $ {ingresoExtras.ToString("N0", cultureAr)}";
                    lblEgresosValor.Text = $"- $ {egresos.ToString("N0", cultureAr)}";
                    lblEfectivoEsperadoValor.Text = $"$ {efectivoEsperadoActual.ToString("N0", cultureAr)}";

                    CargarGrillaMovimientos(dtMovimientos);
                    HabilitarAcciones(true);
                }
                else
                {
                    idCajaActiva = 0;
                    efectivoEsperadoActual = 0L;

                    lblEmpleado.Text = "👤 Perfil: Sin turno activo";
                    lblApertura.Text = "📅 Apertura: --/--/----";
                    lblEstado.Text = "🔴 Estado: CAJA CERRADA";
                    lblEstado.ForeColor = esOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;

                    lblMontoInicialValor.Text = "$ 0";
                    lblIngresoCuotasValor.Text = "+ $ 0";
                    lblIngresoVentasValor.Text = "+ $ 0";
                    lblIngresoExtras.Text = "+ $ 0";
                    lblEgresosValor.Text = "- $ 0";
                    lblEfectivoEsperadoValor.Text = "$ 0";

                    dgvMovimientosTurno.Rows.Clear();
                    HabilitarAcciones(false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar el turno actual:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarGrillaMovimientos(DataTable dtMovimientos)
        {
            dgvMovimientosTurno.Rows.Clear();
            if (dtMovimientos == null) return;

            foreach (DataRow row in dtMovimientos.Rows)
            {
                dgvMovimientosTurno.Rows.Add(
                    row["hora"]?.ToString() ?? "",
                    row["tipo"]?.ToString() ?? "",
                    row["concepto"]?.ToString() ?? "",
                    row["medio_pago"]?.ToString() ?? "Efectivo",
                    row["monto"] != DBNull.Value ? Convert.ToInt64(row["monto"]) : 0L,
                    row["usuario"]?.ToString() ?? "Sistema"
                );
            }
            dgvMovimientosTurno.ClearSelection();
        }

        /* ===================================================== */
        /* 4) OPERACIONES DE CAJA Y MOVIMIENTOS                  */
        /* ===================================================== */
        private void AlternarFondoMovimiento(bool habilitado)
        {
            panelAcciones.Enabled = habilitado;
            gbMovimientos.Enabled = habilitado;
        }

        private void CentrarPanelMovimiento()
        {
            pnlMovimiento.Location = new Point(
                Math.Max(10, (this.ClientSize.Width - pnlMovimiento.Width) / 2),
                Math.Max(10, (this.ClientSize.Height - pnlMovimiento.Height) / 2)
            );
        }

        private void CerrarPanelMovimiento()
        {
            Form hostModal = pnlMovimiento.FindForm();
            if (hostModal != null && hostModal != this)
            {
                hostModal.Close();
                return;
            }

            pnlMovimiento.Visible = false;
            AlternarFondoMovimiento(true);
        }

        private void MostrarPanelMovimiento(string tipo)
        {
            if (idCajaActiva <= 0)
            {
                MessageBox.Show("⚠️ No hay ninguna caja abierta actualmente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tipoMovimientoActual = tipo;
            bool esGasto = tipo.Equals("Gasto", StringComparison.OrdinalIgnoreCase);

            txtMontoMovimiento.Clear();
            txtConceptoMovimiento.Clear();
            if (cboMedioPago.Items.Count > 0) cboMedioPago.SelectedIndex = 0;

            bool esOscuro = TemaManager.EsModoOscuro;

            if (!esGasto)
            {
                lblTituloMovimiento.Text = "➕ Registrar Ingreso Extra";
                lblTituloMovimiento.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
                btnGuardarMovimiento.BackColor = Color.FromArgb(22, 163, 74);
                btnGuardarMovimiento.Text = "✅ REGISTRAR INGRESO";
            }
            else
            {
                lblTituloMovimiento.Text = "➖ Registrar Gasto";
                lblTituloMovimiento.ForeColor = esOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;
                btnGuardarMovimiento.BackColor = Color.FromArgb(220, 38, 38);
                btnGuardarMovimiento.Text = "📉 REGISTRAR GASTO";
            }

            txtMontoMovimiento.AplicarColorPorTipo(esGasto);
            OverlayHelper.MostrarPanelConOverlay(this, pnlMovimiento, txtMontoMovimiento);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pnlMovimiento.Visible && keyData == Keys.Escape)
            {
                CerrarPanelMovimiento();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GuardarMovimiento()
        {
            if (idCajaActiva <= 0)
            {
                MessageBox.Show("⚠️ No hay ninguna caja abierta actualmente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CerrarPanelMovimiento();
                return;
            }

            long monto;
            try
            {
                monto = txtMontoMovimiento.ObtenerMontoEntero();
            }
            catch
            {
                monto = 0;
            }

            if (monto <= 0)
            {
                MessageBox.Show("⚠️ Ingrese un monto válido mayor a 0.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoMovimiento.Focus();
                return;
            }

            string concepto = txtConceptoMovimiento.Text.Trim();
            if (string.IsNullOrEmpty(concepto))
            {
                MessageBox.Show("⚠️ Por favor, ingrese un concepto para el movimiento.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConceptoMovimiento.Focus();
                return;
            }

            string medioPago = cboMedioPago.SelectedItem?.ToString() ?? "Efectivo";

            btnGuardarMovimiento.Enabled = false;
            try
            {
                bool exito = turnoRepo.RegistrarMovimientoExtra(idCajaActiva, tipoMovimientoActual, concepto, medioPago, monto, SesionUsuario.Dni);

                if (exito)
                {
                    MessageBox.Show("✨ Movimiento registrado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CerrarPanelMovimiento();
                    CargarDatosTurnoActual();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al guardar el movimiento:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardarMovimiento.Enabled = true;
            }
        }

        private void RealizarCierreCaja()
        {
            if (idCajaActiva == 0)
            {
                MessageBox.Show("⚠️ No hay ninguna caja abierta actualmente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmCerrarCaja formCierre = new FrmCerrarCaja(idCajaActiva, efectivoEsperadoActual))
            {
                OverlayHelper.MostrarDialogoConOverlay(this, formCierre);
            }

            try
            {
                DataTable dtCaja = turnoRepo.ObtenerCajaActiva();
                bool sigueAbierta = false;

                if (dtCaja != null && dtCaja.Rows.Count > 0)
                {
                    foreach (DataRow row in dtCaja.Rows)
                    {
                        if (row["id_caja"] != DBNull.Value && Convert.ToInt32(row["id_caja"]) == idCajaActiva)
                        {
                            sigueAbierta = true;
                            break;
                        }
                    }
                }

                if (sigueAbierta)
                {
                    MessageBox.Show(
                        "ℹ️ Se canceló el cierre de caja. La caja continúa abierta.",
                        "Cierre cancelado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch { }

            CargarDatosTurnoActual();
        }

        /* ===================================================== */
        /* 5) MANEJADORES DE EVENTOS                             */
        /* ===================================================== */
        private void TxtMontoMovimiento_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtMontoMovimiento_TextChanged(object sender, EventArgs e) => txtMontoMovimiento.FormatearTextoAMiles("$");

        private void DgvMovimientosTurno_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            MetodosReutilizables.FormatearColumnaDinero(
                dgvMovimientosTurno, e, "colMonto",
                fila => (fila.Cells[1].Value?.ToString() ?? "").Equals("Gasto", StringComparison.OrdinalIgnoreCase),
                true, "$"
            );
        }

        private void BtnRegistrarIngreso_Click(object sender, EventArgs e) => MostrarPanelMovimiento("Ingreso");
        private void BtnRegistrarEgreso_Click(object sender, EventArgs e) => MostrarPanelMovimiento("Gasto");
        private void BtnCancelarMovimiento_Click(object sender, EventArgs e) => CerrarPanelMovimiento();
        private void BtnGuardarMovimiento_Click(object sender, EventArgs e) => GuardarMovimiento();
        private void BtnCierreCaja_Click(object sender, EventArgs e) => RealizarCierreCaja();
    }
}