using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmFinanzasMensuales : Form
    {
        private readonly FinanzasMensualesRepositorio _repo = new FinanzasMensualesRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private readonly CultureInfo _culturaAR = new CultureInfo("es-AR");

        private Panel _pnlLeyendaModal;
        private TableLayoutPanel _tlpModal;
        private bool _cargando = false;
        private bool _estilizandoBotones = false;
        private bool _seleccionActivaEnGrilla = false;
        private int _idMovimientoEditando = 0;
        private string _tipoModalActual = "Ingreso";

        private readonly string[] _nombresMeses =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
            "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        private FlowLayoutPanel _flpAccionesBarra;

        public FrmFinanzasMensuales()
        {
            InitializeComponent();
            ConfigurarLimitesAnio();
            InicializarCombosMes();
            EstablecerMesActual(recargar: false);
            ConfigurarValidacionModal();
            ConstruirLayoutModal();

            btnNuevoIngresoExt.Tag = "Exito";
            btnNuevoGastoExt.Tag = "Peligro";
            btnNuevoIngresoExt.BackColorChanged += (s, e) => AplicarColoresBotonesPrincipales();
            btnNuevoGastoExt.BackColorChanged += (s, e) => AplicarColoresBotonesPrincipales();

            dgvMovimientosExternos.CellClick += dgvMovimientosExternos_CellClick;
            dgvMovimientosExternos.MouseDown += dgvMovimientosExternos_MouseDown;
            dgvMovimientosExternos.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) btnEditarMovimiento_Click(s, EventArgs.Empty);
            };

            LimpiarSeleccionGrilla();
            AplicarTemaLocal();
        }

        private void ConfigurarLimitesAnio()
        {
            nudAnio.Minimum = 2020;
            nudAnio.Maximum = 2100;
            nudAnioModal.Minimum = 2020;
            nudAnioModal.Maximum = 2100;
        }

        private void ConfigurarValidacionModal()
        {
            _validador.RegistrarCombo(cmbCategoriaModal, "una categoría", obligatorio: true);
            _validador.RegistrarTexto(txtConceptoModal, "El concepto", minLength: 2, obligatorio: true);
            _validador.RegistrarMontoONumero(txtMontoModal, "El monto", minimo: 1, obligatorio: true);
            _validador.RegistrarCombo(cmbMesModal, "un mes", obligatorio: true);

            _pnlLeyendaModal = new Panel
            {
                Height = 46,
                BackColor = TemaManager.FondoElemento
            };
            _pnlLeyendaModal.Resize += (s, e) => _pnlLeyendaModal.Invalidate();
            _pnlLeyendaModal.Paint += PnlLeyendaModal_Paint;

            _validador.VincularBotonGuardar(btnGuardarModal);
        }

        // Reubica los controles del diseñador en una grilla. No hay coordenadas fijas:
        // cada fila toma el alto de su contenido y cada columna se estira con el modal.
        private void ConstruirLayoutModal()
        {
            pnlModal.SuspendLayout();

            _tlpModal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(22, 18, 22, 20),
                ColumnCount = 2,
                RowCount = 9
            };
            _tlpModal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            _tlpModal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F)); // Título
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // Etiqueta categoría
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // Combo categoría
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // Etiqueta concepto
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // Texto concepto
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // Etiquetas monto/período
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // Monto + mes/año
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F)); // Leyenda
            _tlpModal.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // Botones

            AgregarAlModal(lblTituloModal, 0, 0, 2, new Padding(0, 0, 0, 6));
            AgregarAlModal(lblCategoriaModal, 0, 1, 2, new Padding(0, 0, 0, 2));
            AgregarAlModal(cmbCategoriaModal, 0, 2, 2, new Padding(0, 0, 0, 8));
            AgregarAlModal(lblConceptoModal, 0, 3, 2, new Padding(0, 0, 0, 2));
            AgregarAlModal(txtConceptoModal, 0, 4, 2, new Padding(0, 0, 0, 8));
            AgregarAlModal(lblMontoModal, 0, 5, 1, new Padding(0, 0, 12, 2));
            AgregarAlModal(lblPeriodoModal, 1, 5, 1, new Padding(0, 0, 0, 2));

            txtMontoModal.Dock = DockStyle.Fill;
            txtMontoModal.Margin = new Padding(0, 2, 12, 8);
            _tlpModal.Controls.Add(txtMontoModal, 0, 6);

            var tlpPeriodo = CrearFila(36, new ColumnStyle(SizeType.Percent, 100F), new ColumnStyle(SizeType.Absolute, 110F));
            cmbMesModal.Dock = DockStyle.Fill;
            nudAnioModal.Dock = DockStyle.Fill;
            cmbMesModal.Margin = new Padding(0, 0, 10, 0);
            nudAnioModal.Margin = Padding.Empty;
            tlpPeriodo.Controls.Add(cmbMesModal, 0, 0);
            tlpPeriodo.Controls.Add(nudAnioModal, 1, 0);
            tlpPeriodo.Margin = new Padding(0, 2, 0, 8);
            _tlpModal.Controls.Add(tlpPeriodo, 1, 6);

            _pnlLeyendaModal.Dock = DockStyle.Fill;
            _pnlLeyendaModal.Margin = new Padding(0, 4, 0, 10);
            _tlpModal.Controls.Add(_pnlLeyendaModal, 0, 7);
            _tlpModal.SetColumnSpan(_pnlLeyendaModal, 2);

            var tlpBotones = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnGuardarModal.Visible = true;
            btnCancelarModal.Visible = true;
            btnGuardarModal.Dock = DockStyle.Fill;
            btnCancelarModal.Dock = DockStyle.Fill;
            btnGuardarModal.Margin = new Padding(0, 0, 12, 0);
            btnCancelarModal.Margin = Padding.Empty;

            tlpBotones.Controls.Add(btnGuardarModal, 0, 0);
            tlpBotones.Controls.Add(btnCancelarModal, 1, 0);

            _tlpModal.Controls.Add(tlpBotones, 0, 8);
            _tlpModal.SetColumnSpan(tlpBotones, 2);

            pnlModal.Controls.Add(_tlpModal);
            pnlModal.ResumeLayout(true);
        }

        private static TableLayoutPanel CrearFila(int alto, params ColumnStyle[] columnas)
        {
            var fila = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = alto,
                BackColor = Color.Transparent,
                ColumnCount = columnas.Length,
                RowCount = 1
            };
            foreach (ColumnStyle columna in columnas) fila.ColumnStyles.Add(columna);
            fila.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            return fila;
        }

        private void AgregarAlModal(Control control, int columna, int fila, int columnas, Padding margen)
        {
            if (control is Label etiqueta)
            {
                etiqueta.AutoSize = false;
                etiqueta.Dock = DockStyle.Fill;
                etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            }
            else
            {
                control.Dock = DockStyle.Fill;
            }
            control.Margin = margen;
            _tlpModal.Controls.Add(control, columna, fila);
            _tlpModal.SetColumnSpan(control, columnas);
        }

        private void AjustarTamanoModal()
        {
            int disponible = this.ClientSize.Width > 0 ? this.ClientSize.Width : 1280;
            int ancho = Math.Max(600, Math.Min(860, (int)(disponible * 0.68)));
            int borde = pnlModal.Width - pnlModal.ClientSize.Width;
            int alto = 38 + 24 + 44 + 24 + 44 + 24 + 46 + 62 + 52 + 18 + 20 + borde + 8;

            pnlModal.AutoScroll = false;
            pnlModal.Size = new Size(ancho, alto);
            pnlModal.PerformLayout();
        }

        private void PnlLeyendaModal_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color borde = Color.FromArgb(65, TemaManager.TextoSecundario);
            using (Pen penBorde = new Pen(borde, 1))
            {
                e.Graphics.DrawRectangle(penBorde, 0, 0, _pnlLeyendaModal.Width - 1, _pnlLeyendaModal.Height - 1);
            }

            const int diametroBolita = 11;
            const int gapBolitaTexto = 10;
            const string textoRojo = "Campos obligatorios o duplicados";
            const string separador = "   •   ";
            const string textoVerde = "Datos válidos para guardar";

            bool esOscuro = TemaManager.EsModoOscuro;
            Color colorRojo = esOscuro ? Color.FromArgb(239, 68, 68) : Color.FromArgb(220, 38, 38);
            Color colorVerde = esOscuro ? Color.FromArgb(34, 197, 94) : Color.FromArgb(22, 163, 74);
            Color colorTexto = TemaManager.TextoPrincipal;

            Font fuente = TemaManager.ObtenerFuenteEscalada(_pnlLeyendaModal, -0.5f, FontStyle.Bold);
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Size tamRojo = TextRenderer.MeasureText(e.Graphics, textoRojo, fuente, Size.Empty, flags);
            Size tamSep = TextRenderer.MeasureText(e.Graphics, separador, fuente, Size.Empty, flags);
            Size tamVerde = TextRenderer.MeasureText(e.Graphics, textoVerde, fuente, Size.Empty, flags);

            int anchoTotal = diametroBolita + gapBolitaTexto + tamRojo.Width + tamSep.Width +
                             diametroBolita + gapBolitaTexto + tamVerde.Width;

            int x = Math.Max(8, (_pnlLeyendaModal.Width - anchoTotal) / 2);
            int yCentro = _pnlLeyendaModal.Height / 2;
            int yBolita = yCentro - (diametroBolita / 2);
            int yTexto = yCentro - (tamRojo.Height / 2);

            using (SolidBrush brRojo = new SolidBrush(colorRojo))
                e.Graphics.FillEllipse(brRojo, x, yBolita, diametroBolita, diametroBolita);
            x += diametroBolita + gapBolitaTexto;

            TextRenderer.DrawText(e.Graphics, textoRojo, fuente, new Point(x, yTexto), colorTexto, flags);
            x += tamRojo.Width;

            TextRenderer.DrawText(e.Graphics, separador, fuente, new Point(x, yTexto), TemaManager.TextoSecundario, flags);
            x += tamSep.Width;

            using (SolidBrush brVerde = new SolidBrush(colorVerde))
                e.Graphics.FillEllipse(brVerde, x, yBolita, diametroBolita, diametroBolita);
            x += diametroBolita + gapBolitaTexto;

            TextRenderer.DrawText(e.Graphics, textoVerde, fuente, new Point(x, yTexto), colorTexto, flags);
        }

        public void InicializarFormulario()
        {
            CerrarModal();
            AplicarTemaLocal();
            CargarBalanceMensual();
        }

        public void AplicarTemaLocal()
        {
            this.BackColor = TemaManager.FondoPrincipal;
            tlpBarraSuperior.BackColor = Color.Transparent;
            tlpCabeceraGrilla.BackColor = Color.Transparent;

            pnlModal.BackColor = TemaManager.FondoSecundario;

            lblPeriodo.ForeColor = TemaManager.TextoPrincipal;
            lblTituloGrilla.ForeColor = TemaManager.TextoPrincipal;

            lblTituloSistema.ForeColor = TemaManager.TextoPrincipal;
            lblTituloExterno.ForeColor = TemaManager.TextoPrincipal;
            lblTituloGlobal.ForeColor = TemaManager.TextoPrincipal;

            lblDetalleSistema.ForeColor = TemaManager.TextoSecundario;
            lblDetalleExterno.ForeColor = TemaManager.TextoSecundario;
            lblDetalleGlobal.ForeColor = TemaManager.TextoSecundario;

            Label[] labelsModal = { lblCategoriaModal, lblConceptoModal, lblMontoModal, lblPeriodoModal };
            foreach (Label lbl in labelsModal) lbl.ForeColor = TemaManager.TextoPrincipal;

            cmbMes.BackColor = TemaManager.FondoElemento;
            cmbMes.ForeColor = TemaManager.TextoPrincipal;
            nudAnio.BackColor = TemaManager.FondoElemento;
            nudAnio.ForeColor = TemaManager.TextoPrincipal;

            cmbCategoriaModal.BackColor = TemaManager.FondoElemento;
            cmbCategoriaModal.ForeColor = TemaManager.TextoPrincipal;
            txtConceptoModal.BackColor = TemaManager.FondoElemento;
            txtConceptoModal.ForeColor = TemaManager.TextoPrincipal;
            txtMontoModal.BackColor = TemaManager.FondoElemento;
            txtMontoModal.ForeColor = TemaManager.TextoPrincipal;
            cmbMesModal.BackColor = TemaManager.FondoElemento;
            cmbMesModal.ForeColor = TemaManager.TextoPrincipal;
            nudAnioModal.BackColor = TemaManager.FondoElemento;
            nudAnioModal.ForeColor = TemaManager.TextoPrincipal;

            AplicarColoresBotonesPrincipales();

            _validador.ReaplicarColoresTema();
            if (_pnlLeyendaModal != null)
            {
                _pnlLeyendaModal.BackColor = TemaManager.FondoElemento;
                _pnlLeyendaModal.Invalidate();
            }

            AjustarLayoutAdaptativo();
            TemaManager.AplicarTemaDataGridView(dgvMovimientosExternos);
        }

        private void AplicarColoresBotonesPrincipales()
        {
            if (_estilizandoBotones) return;
            _estilizandoBotones = true;
            try
            {
                btnNuevoIngresoExt.BackColor = Color.FromArgb(22, 163, 74);
                btnNuevoIngresoExt.ForeColor = Color.White;
                btnNuevoIngresoExt.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
                btnNuevoIngresoExt.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 101, 52);

                btnNuevoGastoExt.BackColor = Color.FromArgb(220, 38, 38);
                btnNuevoGastoExt.ForeColor = Color.White;
                btnNuevoGastoExt.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
                btnNuevoGastoExt.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            }
            finally
            {
                _estilizandoBotones = false;
            }
        }

        private void ActualizarBotonesAccionGrilla()
        {
            bool mostrar = _seleccionActivaEnGrilla && dgvMovimientosExternos.SelectedRows.Count > 0;
            btnEditarMovimiento.Visible = mostrar;
            btnEliminarMovimiento.Visible = mostrar;
        }

        private void LimpiarSeleccionGrilla()
        {
            _seleccionActivaEnGrilla = false;
            dgvMovimientosExternos.ClearSelection();
            dgvMovimientosExternos.CurrentCell = null;
            ActualizarBotonesAccionGrilla();
        }

        private void InicializarCombosMes()
        {
            _cargando = true;
            cmbMes.Items.Clear();
            cmbMesModal.Items.Clear();
            foreach (string mes in _nombresMeses)
            {
                cmbMes.Items.Add(mes);
                cmbMesModal.Items.Add(mes);
            }
            _cargando = false;
        }

        private void EstablecerMesActual(bool recargar = true)
        {
            _cargando = true;
            DateTime hoy = DateTime.Today;
            cmbMes.SelectedIndex = hoy.Month - 1;
            nudAnio.Value = Math.Max(nudAnio.Minimum, Math.Min(nudAnio.Maximum, hoy.Year));
            _cargando = false;

            if (recargar) CargarBalanceMensual();
        }

        private string FormatearMoneda(long valor) =>
            "$ " + valor.ToString("N0", _culturaAR);

        private string FormatearMonedaConSigno(long valor)
        {
            if (valor > 0) return $"+ $ {valor.ToString("N0", _culturaAR)}";
            if (valor < 0) return $"- $ {Math.Abs(valor).ToString("N0", _culturaAR)}";
            return "$ 0";
        }

        private void CargarBalanceMensual()
        {
            if (_cargando || cmbMes.SelectedIndex < 0) return;

            int mes = cmbMes.SelectedIndex + 1;
            int anio = (int)nudAnio.Value;
            bool esOscuro = TemaManager.EsModoOscuro;

            Color verde = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
            Color rojo = esOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;
            Color azul = esOscuro ? Color.FromArgb(96, 165, 250) : Color.FromArgb(37, 99, 235);

            try
            {
                long ingCuotas = 0, ingVentas = 0, ingExtras = 0, totalIngInterno = 0, totalGasInterno = 0;
                DataTable dtInterno = _repo.ObtenerResumenInternoSistema(mes, anio);
                if (dtInterno != null && dtInterno.Rows.Count > 0)
                {
                    DataRow r = dtInterno.Rows[0];
                    ingCuotas = Convert.ToInt64(r["IngresosCuotas"]);
                    ingVentas = Convert.ToInt64(r["IngresosVentas"]);
                    ingExtras = Convert.ToInt64(r["IngresosExtras"]);
                    totalIngInterno = Convert.ToInt64(r["TotalIngresosInternos"]);
                    totalGasInterno = Convert.ToInt64(r["TotalGastosInternos"]);
                }

                long netoInterno = totalIngInterno - totalGasInterno;
                lblDetalleSistema.Text =
                    $"Cuotas: {FormatearMoneda(ingCuotas)} | Ventas: {FormatearMoneda(ingVentas)} | Extras: {FormatearMoneda(ingExtras)}\n" +
                    $"Ingresos: {FormatearMoneda(totalIngInterno)} | Gastos Caja: - {FormatearMoneda(totalGasInterno)}";
                lblNetoSistema.Text = $"Neto Gimnasio: {FormatearMonedaConSigno(netoInterno)}";
                lblNetoSistema.ForeColor = netoInterno >= 0 ? verde : rojo;

                long totalIngExterno = 0, totalGasExterno = 0;
                DataTable dtExterno = _repo.ObtenerMovimientosExternos(mes, anio);
                dgvMovimientosExternos.Rows.Clear();

                if (dtExterno != null)
                {
                    foreach (DataRow row in dtExterno.Rows)
                    {
                        string tipo = row["tipo"].ToString();
                        long monto = Convert.ToInt64(row["monto"]);

                        if (tipo.Equals("Ingreso", StringComparison.OrdinalIgnoreCase))
                            totalIngExterno += monto;
                        else
                            totalGasExterno += monto;

                        dgvMovimientosExternos.Rows.Add(
                            Convert.ToInt32(row["id_movimiento_ext"]),
                            row["fecha"].ToString(),
                            tipo,
                            row["categoria"].ToString(),
                            row["concepto"].ToString(),
                            monto,
                            row["usuario"].ToString()
                        );
                    }
                }
                LimpiarSeleccionGrilla();

                long netoExterno = totalIngExterno - totalGasExterno;
                lblDetalleExterno.Text =
                    $"Ingresos Externos: + {FormatearMoneda(totalIngExterno)}\n" +
                    $"Gastos / Sueldos: - {FormatearMoneda(totalGasExterno)}";
                lblNetoExterno.Text = $"Neto Externo: {FormatearMonedaConSigno(netoExterno)}";
                lblNetoExterno.ForeColor = netoExterno >= 0 ? azul : rojo;

                long ingresosGlobales = totalIngInterno + totalIngExterno;
                long gastosGlobales = totalGasInterno + totalGasExterno;
                long balanceGlobal = ingresosGlobales - gastosGlobales;

                string diagnostico = balanceGlobal > 0
                    ? "✅ Superávit"
                    : (balanceGlobal < 0 ? "⚠️ Déficit" : "⚖️ Equilibrio");

                lblDetalleGlobal.Text =
                    $"Ingresos Totales: + {FormatearMoneda(ingresosGlobales)}\n" +
                    $"Gastos Totales: - {FormatearMoneda(gastosGlobales)}   ({diagnostico})";
                lblNetoGlobal.Text = $"BALANCE FINAL: {FormatearMonedaConSigno(balanceGlobal)}";
                lblNetoGlobal.ForeColor = balanceGlobal > 0 ? verde : (balanceGlobal < 0 ? rojo : azul);
                AjustarTarjetas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al calcular el balance mensual:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // MODAL DE ALTA / EDICIÓN
        // =====================================================================
        private void AlternarFondoModal(bool habilitado)
        {
            tlpBarraSuperior.Enabled = habilitado;
            tlpCabeceraGrilla.Enabled = habilitado;
            dgvMovimientosExternos.Enabled = habilitado;
        }

        private void CerrarModal()
        {
            Form hostModal = pnlModal.FindForm();
            if (hostModal != null && hostModal != this)
            {
                hostModal.Close();
                return;
            }

            pnlModal.Visible = false;
            AlternarFondoModal(true);
            LimpiarSeleccionGrilla();
        }

        private void AbrirModal(string tipo, int idEditar = 0, string categoriaActual = "", string conceptoActual = "", long montoActual = 0)
        {
            _tipoModalActual = tipo;
            _idMovimientoEditando = idEditar;

            bool esGasto = tipo.Equals("Gasto", StringComparison.OrdinalIgnoreCase);
            bool esOscuro = TemaManager.EsModoOscuro;

            cmbCategoriaModal.Items.Clear();
            if (esGasto)
            {
                cmbCategoriaModal.Items.AddRange(new object[]
                {
                    "Sueldo Empleado",
                    "Alquiler / Local",
                    "Servicios (Luz / Agua / Internet)",
                    "Equipamiento / Mantenimiento",
                    "Otro Gasto"
                });
                lblTituloModal.Text = idEditar == 0 ? "➖ Registrar Gasto o Sueldo" : "✏️ Editar Gasto / Sueldo";
                lblTituloModal.ForeColor = esOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;
                btnGuardarModal.BackColor = Color.FromArgb(220, 38, 38);
            }
            else
            {
                cmbCategoriaModal.Items.AddRange(new object[]
                {
                    "Sueldo / Honorarios",
                    "Plan Social / Subsidio",
                    "Préstamo / Inversión",
                    "Ingreso Extra Dueño",
                    "Otro Ingreso"
                });
                lblTituloModal.Text = idEditar == 0 ? "➕ Registrar Ingreso Externo" : "✏️ Editar Ingreso Externo";
                lblTituloModal.ForeColor = esOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
                btnGuardarModal.BackColor = Color.FromArgb(22, 163, 74);
            }

            if (!string.IsNullOrEmpty(categoriaActual) && cmbCategoriaModal.Items.Contains(categoriaActual))
                cmbCategoriaModal.SelectedItem = categoriaActual;
            else
                cmbCategoriaModal.SelectedIndex = 0;

            txtConceptoModal.Text = conceptoActual;
            txtMontoModal.Text = montoActual > 0 ? montoActual.ToString() : "";
            txtMontoModal.AplicarColorPorTipo(esGasto);

            cmbMesModal.SelectedIndex = cmbMes.SelectedIndex;
            nudAnioModal.Value = nudAnio.Value;

            _validador.ConfigurarModo(idEditar == 0 ? ModoValidacionModal.Creacion : ModoValidacionModal.Edicion);
            _pnlLeyendaModal?.Invalidate();

            AjustarTamanoModal();
            pnlModal.MinimumSize = pnlModal.Size;
            _tlpModal.PerformLayout();
            OverlayHelper.MostrarPanelConOverlay(this, pnlModal, txtConceptoModal, usarTamanoPreferido: false);

            LimpiarSeleccionGrilla();
        }

        private void CentrarModal()
        {
            pnlModal.Location = new Point(
                Math.Max(10, (this.ClientSize.Width - pnlModal.Width) / 2),
                Math.Max(10, (this.ClientSize.Height - pnlModal.Height) / 2)
            );
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pnlModal.Visible && keyData == Keys.Escape)
            {
                CerrarModal();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FrmFinanzasMensuales_SizeChanged(object sender, EventArgs e)
        {
            AjustarLayoutAdaptativo();
            if (pnlModal.Visible) CentrarModal();
        }

        private void btnGuardarModal_Click(object sender, EventArgs e)
        {
            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string concepto = txtConceptoModal.Text.Trim();
            long monto = txtMontoModal.ObtenerMontoEntero();
            string categoria = cmbCategoriaModal.SelectedItem?.ToString() ?? "Otro";
            int mes = cmbMesModal.SelectedIndex + 1;
            int anio = (int)nudAnioModal.Value;

            btnGuardarModal.Enabled = false;
            try
            {
                bool ok = _idMovimientoEditando == 0
                    ? _repo.RegistrarMovimientoExterno(_tipoModalActual, categoria, concepto, monto, mes, anio, SesionUsuario.Dni)
                    : _repo.EditarMovimientoExterno(_idMovimientoEditando, _tipoModalActual, categoria, concepto, monto, mes, anio);

                if (ok)
                {
                    CerrarModal();
                    _cargando = true;
                    cmbMes.SelectedIndex = mes - 1;
                    nudAnio.Value = anio;
                    _cargando = false;
                    CargarBalanceMensual();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al guardar el movimiento:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardarModal.Enabled = true;
            }
        }

        private void btnCancelarModal_Click(object sender, EventArgs e) => CerrarModal();

        // =====================================================================
        // EVENTOS DE BOTONES Y GRILLA
        // =====================================================================
        private void dgvMovimientosExternos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvMovimientosExternos.Rows.Count)
            {
                dgvMovimientosExternos.Rows[e.RowIndex].Selected = true;
                _seleccionActivaEnGrilla = true;
                ActualizarBotonesAccionGrilla();
            }
        }

        private void dgvMovimientosExternos_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = dgvMovimientosExternos.HitTest(e.X, e.Y);
            if (hit.Type == DataGridViewHitTestType.None)
            {
                LimpiarSeleccionGrilla();
            }
        }

        private void FiltroPeriodo_Changed(object sender, EventArgs e) => CargarBalanceMensual();
        private void btnMesActual_Click(object sender, EventArgs e) => EstablecerMesActual(recargar: true);
        private void btnNuevoIngresoExt_Click(object sender, EventArgs e) => AbrirModal("Ingreso");
        private void btnNuevoGastoExt_Click(object sender, EventArgs e) => AbrirModal("Gasto");

        private void btnEditarMovimiento_Click(object sender, EventArgs e)
        {
            if (dgvMovimientosExternos.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Selecciona un registro de la tabla para editar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvMovimientosExternos.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["colId"].Value);
            string tipo = fila.Cells["colTipo"].Value.ToString();
            string categoria = fila.Cells["colCategoria"].Value.ToString();
            string concepto = fila.Cells["colConcepto"].Value.ToString();
            long monto = Convert.ToInt64(fila.Cells["colMonto"].Value);

            AbrirModal(tipo, id, categoria, concepto, monto);
        }

        private void btnEliminarMovimiento_Click(object sender, EventArgs e)
        {
            if (dgvMovimientosExternos.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Selecciona un registro de la tabla para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow fila = dgvMovimientosExternos.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["colId"].Value);
            string concepto = fila.Cells["colConcepto"].Value.ToString();

            if (MessageBox.Show($"¿Deseas eliminar \"{concepto}\" de este mes?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_repo.EliminarMovimientoExterno(id))
                        CargarBalanceMensual();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"🚨 Error al eliminar el movimiento:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCopiarAnterior_Click(object sender, EventArgs e)
        {
            int mesDestino = cmbMes.SelectedIndex + 1;
            int anioDestino = (int)nudAnio.Value;

            try
            {
                int existentes = _repo.ContarMovimientosExternos(mesDestino, anioDestino);
                string advertenciaExtra = existentes > 0
                    ? $"\n\n⚠️ Este mes ya tiene {existentes} movimiento(s) cargado(s); se agregarán sin borrar los actuales."
                    : string.Empty;

                if (MessageBox.Show(
                    $"¿Copiar los sueldos y movimientos fijos del mes anterior a {_nombresMeses[mesDestino - 1]} {anioDestino}?{advertenciaExtra}",
                    "Copiar mes anterior",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int copiados = _repo.CopiarDesdeMesAnterior(mesDestino, anioDestino, SesionUsuario.Dni);
                if (copiados > 0)
                {
                    MessageBox.Show($"✅ Se copiaron {copiados} registros del mes anterior.", "Copia completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarBalanceMensual();
                }
                else
                {
                    MessageBox.Show("ℹ️ No había movimientos registrados en el mes anterior.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al copiar movimientos del mes anterior:\n{ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMontoModal_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void txtMontoModal_TextChanged(object sender, EventArgs e) => txtMontoModal.FormatearTextoAMiles("$");

        private void dgvMovimientosExternos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            MetodosReutilizables.FormatearColumnaDinero(
                dgvMovimientosExternos, e, "colMonto",
                fila =>
                {
                    string tipo = fila.Cells["colTipo"].Value?.ToString() ?? "";
                    return tipo.Equals("Gasto", StringComparison.OrdinalIgnoreCase);
                },
                true, "$"
            );
        }

        private void AjustarLayoutAdaptativo()
        {
            if (tlpPrincipal == null || tlpBarraSuperior == null) return;

            int ancho = this.ClientSize.Width > 0 ? this.ClientSize.Width : 1280;
            bool esPantallaChica = ancho < 1060;
            bool esMuyChica = ancho < 860;

            tlpPrincipal.Padding = esMuyChica ? new Padding(8) : new Padding(14);

            if (tlpPrincipal.RowStyles.Count >= 3)
            {
                tlpPrincipal.RowStyles[0].SizeType = SizeType.Absolute;
                tlpPrincipal.RowStyles[0].Height = esPantallaChica ? 98F : 64F;

                tlpPrincipal.RowStyles[1].SizeType = SizeType.Absolute;
                tlpPrincipal.RowStyles[1].Height = esPantallaChica ? 166F : 164F;
            }

            tlpBarraSuperior.SuspendLayout();
            tlpBarraSuperior.Controls.Clear();
            tlpBarraSuperior.RowStyles.Clear();
            tlpBarraSuperior.ColumnStyles.Clear();

            cmbMes.Dock = DockStyle.None;
            cmbMes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbMes.Margin = new Padding(2, 4, 6, 4);

            if (esPantallaChica)
            {
                tlpBarraSuperior.RowCount = 2;
                tlpBarraSuperior.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
                tlpBarraSuperior.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

                tlpBarraSuperior.ColumnCount = 4;
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));

                cmbMes.MaximumSize = new Size(220, 32);

                tlpBarraSuperior.Controls.Add(lblPeriodo, 0, 0);
                tlpBarraSuperior.Controls.Add(cmbMes, 1, 0);
                tlpBarraSuperior.Controls.Add(nudAnio, 2, 0);
                tlpBarraSuperior.Controls.Add(btnMesActual, 3, 0);

                if (_flpAccionesBarra == null || _flpAccionesBarra.IsDisposed)
                {
                    _flpAccionesBarra = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        FlowDirection = FlowDirection.RightToLeft,
                        WrapContents = false,
                        AutoScroll = true,
                        Margin = new Padding(0, 2, 0, 0),
                        BackColor = Color.Transparent
                    };
                }

                _flpAccionesBarra.SuspendLayout();
                _flpAccionesBarra.Controls.Clear();

                int anchoBtn = esMuyChica ? 128 : 154;
                foreach (Button b in new[] { btnNuevoGastoExt, btnNuevoIngresoExt, btnCopiarAnterior })
                {
                    b.Dock = DockStyle.None;
                    b.Size = new Size(anchoBtn, 32);
                    b.Margin = new Padding(4, 2, 0, 2);
                    _flpAccionesBarra.Controls.Add(b);
                }

                _flpAccionesBarra.ResumeLayout(true);
                tlpBarraSuperior.Controls.Add(_flpAccionesBarra, 0, 1);
                tlpBarraSuperior.SetColumnSpan(_flpAccionesBarra, 4);
            }
            else
            {
                cmbMes.MaximumSize = new Size(150, 32);

                tlpBarraSuperior.RowCount = 1;
                tlpBarraSuperior.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                tlpBarraSuperior.ColumnCount = 8;
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 134F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
                tlpBarraSuperior.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));

                foreach (Button b in new[] { btnCopiarAnterior, btnNuevoIngresoExt, btnNuevoGastoExt })
                {
                    b.Dock = DockStyle.Fill;
                    b.Margin = new Padding(3);
                }

                tlpBarraSuperior.Controls.Add(lblPeriodo, 0, 0);
                tlpBarraSuperior.Controls.Add(cmbMes, 1, 0);
                tlpBarraSuperior.Controls.Add(nudAnio, 2, 0);
                tlpBarraSuperior.Controls.Add(btnMesActual, 3, 0);
                tlpBarraSuperior.Controls.Add(btnCopiarAnterior, 5, 0);
                tlpBarraSuperior.Controls.Add(btnNuevoIngresoExt, 6, 0);
                tlpBarraSuperior.Controls.Add(btnNuevoGastoExt, 7, 0);
            }

            tlpBarraSuperior.ResumeLayout(true);

            if (tlpCabeceraGrilla != null && tlpCabeceraGrilla.ColumnStyles.Count >= 3)
            {
                int anchoBtnGrilla = esMuyChica ? 96 : 125;
                tlpCabeceraGrilla.ColumnStyles[1].Width = anchoBtnGrilla;
                tlpCabeceraGrilla.ColumnStyles[2].Width = anchoBtnGrilla;
            }

            float deltaNeto = esMuyChica ? 1.5f : 3.5f;
            lblNetoSistema.Font = TemaManager.ObtenerFuenteEscalada(lblNetoSistema, deltaNeto, FontStyle.Bold);
            lblNetoExterno.Font = TemaManager.ObtenerFuenteEscalada(lblNetoExterno, deltaNeto, FontStyle.Bold);
            lblNetoGlobal.Font = TemaManager.ObtenerFuenteEscalada(lblNetoGlobal, deltaNeto, FontStyle.Bold);

            AjustarTarjetas();
        }

        // Alto de las tarjetas según el texto real, para que el detalle no se corte.
        private void AjustarTarjetas()
        {
            int anchoVista = this.ClientSize.Width - tlpPrincipal.Padding.Horizontal;
            if (anchoVista <= 0) return;

            int anchoTexto = Math.Max(150, anchoVista / 3 - 30);
            Label[] titulos = { lblTituloSistema, lblTituloExterno, lblTituloGlobal };
            Label[] detalles = { lblDetalleSistema, lblDetalleExterno, lblDetalleGlobal };

            int altoTitulo = 0, altoDetalle = 0;
            foreach (Label titulo in titulos)
                altoTitulo = Math.Max(altoTitulo, titulo.Font.Height + 8);
            foreach (Label detalle in detalles)
            {
                Size medida = TextRenderer.MeasureText(detalle.Text, detalle.Font,
                    new Size(anchoTexto, int.MaxValue), TextFormatFlags.WordBreak);
                altoDetalle = Math.Max(altoDetalle, medida.Height + 8);
            }

            foreach (Label titulo in titulos) titulo.Height = altoTitulo;
            foreach (Label detalle in detalles) detalle.Height = altoDetalle;

            // 16 padding + 2 borde + 10 margen inferior + 8 de aire
            tlpPrincipal.RowStyles[1].Height = altoTitulo + altoDetalle + lblNetoGlobal.Font.Height + 36;
        }
    }
}