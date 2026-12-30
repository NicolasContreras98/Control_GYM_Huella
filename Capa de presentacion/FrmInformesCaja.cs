using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmInformesCaja : Form
    {
        private readonly InformesCajaRepositorio _repo = new InformesCajaRepositorio();
        private readonly CultureInfo _culturaAR = new CultureInfo("es-AR");
        private readonly DateTimePickerTemaHelper _temaDesde;
        private readonly DateTimePickerTemaHelper _temaHasta;
        private bool _cargando = false;
        private bool _datosCargados = false;
        private bool _generandoInforme = false;

        private readonly Color[] _paletaEstadistica = new Color[]
        {
            Color.FromArgb(37, 99, 235),   // Azul Royal
            Color.FromArgb(22, 163, 74),   // Verde Esmeralda
            Color.FromArgb(245, 158, 11),  // Ámbar
            Color.FromArgb(139, 92, 246),  // Violeta
            Color.FromArgb(6, 182, 212),   // Cian
            Color.FromArgb(236, 72, 153),  // Magenta
            Color.FromArgb(234, 88, 12),   // Naranja
            Color.FromArgb(20, 184, 166)   // Turquesa
        };
        private FlowLayoutPanel _flpRangos;

        public FrmInformesCaja()
        {
            InitializeComponent();

            _temaDesde = new DateTimePickerTemaHelper(dtpDesde);
            _temaHasta = new DateTimePickerTemaHelper(dtpHasta);

            TemaManager.AplicarTemaGlobal(this);
            ConfigurarComboInformes();
            EstablecerRangoMesActual(recargar: false);
            AplicarEstilosTema();

            this.BackColorChanged += (s, e) =>
            {
                AplicarEstilosTema();
                if (_datosCargados) GenerarInformeActual();
            };

            ConfigurarBarraFiltrosAdaptativa();
        }

        public void InicializarFormulario()
        {
            _datosCargados = true;
            AplicarEstilosTema();
            GenerarInformeActual();
        }

        public void AplicarTemaLocal()
        {
            AplicarEstilosTema();
            if (_datosCargados) GenerarInformeActual();
        }

        private static bool TieneFilas(DataTable dt) => dt != null && dt.Rows.Count > 0;

        private void ConfigurarComboInformes()
        {
            _cargando = true;
            cmbTipoInforme.Items.Clear();
            cmbTipoInforme.Items.Add("1. Flujo de Caja y Medios de Pago");
            cmbTipoInforme.Items.Add("2. Membresías y Cuotas");
            cmbTipoInforme.Items.Add("3. Ventas y Rentabilidad de Productos");
            cmbTipoInforme.Items.Add("4. Sesiones de Caja y Arqueos");
            cmbTipoInforme.Items.Add("5. Socios y Asistencias");
            cmbTipoInforme.SelectedIndex = 0;
            _cargando = false;
        }

        private void AplicarEstilosTema()
        {
            if (this.BackColor != TemaManager.FondoPrincipal)
                this.BackColor = TemaManager.FondoPrincipal;
            tlpBarraFiltros.BackColor = Color.Transparent;

            cmbTipoInforme.BackColor = TemaManager.FondoElemento;
            cmbTipoInforme.ForeColor = TemaManager.TextoPrincipal;

            lblTipoInforme.ForeColor = TemaManager.TextoPrincipal;
            lblDesde.ForeColor = TemaManager.TextoPrincipal;
            lblHasta.ForeColor = TemaManager.TextoPrincipal;

            lblKpi1Titulo.ForeColor = TemaManager.TextoSecundario;
            lblKpi2Titulo.ForeColor = TemaManager.TextoSecundario;
            lblKpi3Titulo.ForeColor = TemaManager.TextoSecundario;
            lblKpi4Titulo.ForeColor = TemaManager.TextoSecundario;

            _temaDesde?.ActualizarColores();
            _temaHasta?.ActualizarColores();

            EstilizarChart(chartPrincipal);
            EstilizarChart(chartSecundario);
        }

        private void EstilizarChart(Chart chart)
        {
            chart.BackColor = TemaManager.FondoSecundario;
            chart.BorderlineColor = Color.Transparent;

            if (chart.Titles.Count > 0)
                chart.Titles[0].ForeColor = TemaManager.TextoPrincipal;

            foreach (Legend leg in chart.Legends)
            {
                leg.BackColor = Color.Transparent;
                leg.ForeColor = TemaManager.TextoPrincipal;
                leg.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            Color colorGrilla = Color.FromArgb(45, TemaManager.TextoSecundario);
            Color colorEje = Color.FromArgb(120, TemaManager.TextoSecundario);

            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = TemaManager.FondoSecundario;

                area.AxisX.LabelStyle.ForeColor = TemaManager.TextoPrincipal;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                area.AxisX.LineColor = colorEje;
                area.AxisX.MajorTickMark.LineColor = colorEje;
                area.AxisX.MajorGrid.LineColor = colorGrilla;
                area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

                area.AxisY.LabelStyle.ForeColor = TemaManager.TextoPrincipal;
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                area.AxisY.LineColor = colorEje;
                area.AxisY.MajorTickMark.LineColor = colorEje;
                area.AxisY.MajorGrid.LineColor = colorGrilla;
                area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            }
        }

        private string FormatearMoneda(decimal valor) =>
            "$ " + valor.ToString("N0", _culturaAR);

        private string FormatearEntero(long valor) =>
            valor.ToString("N0", _culturaAR);

        private void ActualizarKpis(
            string t1, string v1, Color c1,
            string t2, string v2, Color c2,
            string t3, string v3, Color c3,
            string t4, string v4, Color c4)
        {
            lblKpi1Titulo.Text = t1; lblKpi1Valor.Text = v1; lblKpi1Valor.ForeColor = c1;
            lblKpi2Titulo.Text = t2; lblKpi2Valor.Text = v2; lblKpi2Valor.ForeColor = c2;
            lblKpi3Titulo.Text = t3; lblKpi3Valor.Text = v3; lblKpi3Valor.ForeColor = c3;
            lblKpi4Titulo.Text = t4; lblKpi4Valor.Text = v4; lblKpi4Valor.ForeColor = c4;
        }

        private void LimpiarChart(Chart chart, string titulo)
        {
            chart.Series.Clear();
            chart.Annotations.Clear();
            chart.Legends[0].Enabled = true;
            chart.Titles[0].Text = titulo;
            chart.ChartAreas[0].AxisX.IsMarginVisible = true;
            chart.ChartAreas[0].AxisX.Interval = 0;
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            EstilizarChart(chart);
        }

        private void MostrarAvisoSinDatos(Chart chart)
        {
            TextAnnotation nota = new TextAnnotation
            {
                Text = "Sin registros en el rango seleccionado",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaManager.TextoSecundario,
                X = 32,
                Y = 45
            };
            chart.Annotations.Add(nota);
        }

        // =====================================================================
        // GENERADOR PRINCIPAL DE INFORMES ESTADÍSTICOS
        // =====================================================================
        private void GenerarInformeActual()
        {
            if (_cargando || _generandoInforme) return;

            _generandoInforme = true;
            _datosCargados = true;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            try
            {
                Cursor = Cursors.WaitCursor;
                switch (cmbTipoInforme.SelectedIndex)
                {
                    case 0: CargarInformeFlujoCaja(desde, hasta); break;
                    case 1: CargarInformeMembresias(desde, hasta); break;
                    case 2: CargarInformeVentas(desde, hasta); break;
                    case 3: CargarInformeArqueos(desde, hasta); break;
                    case 4: CargarInformeSociosAsistencias(desde, hasta); break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular estadísticas:\n{ex.Message}", "Error de Estadísticas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _generandoInforme = false;
            }
        }

        // ---------------------------------------------------------------------
        // INFORME 1: FLUJO DE CAJA Y MEDIOS DE PAGO (movimientos_caja)
        // ---------------------------------------------------------------------
        private void CargarInformeFlujoCaja(DateTime desde, DateTime hasta)
        {
            DataTable dtSerie = _repo.ObtenerSerieFlujoCaja(desde, hasta);
            DataTable dtMedios = _repo.ObtenerDistribucionMediosPago(desde, hasta);

            decimal totalIngresos = 0;
            decimal totalGastos = 0;

            string granularidad = _repo.AgruparPorMes(desde, hasta) ? "Mensual" : "Diaria";
            LimpiarChart(chartPrincipal, $"Evolución {granularidad}: Ingresos vs. Gastos");
            chartPrincipal.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";

            if (TieneFilas(dtSerie))
            {
                Series sIngresos = new Series("Ingresos")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(22, 163, 74),
                    ToolTip = "#VALX | Ingresos: $ #VALY{N0}",
                    IsValueShownAsLabel = dtSerie.Rows.Count <= 12,
                    LabelFormat = "$ #,##0",
                    LabelForeColor = TemaManager.TextoPrincipal,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                };

                Series sGastos = new Series("Gastos")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(220, 38, 38),
                    ToolTip = "#VALX | Gastos: $ #VALY{N0}",
                    IsValueShownAsLabel = dtSerie.Rows.Count <= 12,
                    LabelFormat = "$ #,##0",
                    LabelForeColor = TemaManager.TextoPrincipal,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold)
                };

                foreach (DataRow row in dtSerie.Rows)
                {
                    string periodo = row["Periodo"].ToString();
                    decimal ing = Convert.ToDecimal(row["Ingresos"]);
                    decimal gasto = Convert.ToDecimal(row["Gastos"]);
                    totalIngresos += ing;
                    totalGastos += gasto;

                    sIngresos.Points.AddXY(periodo, ing);
                    sGastos.Points.AddXY(periodo, gasto);
                }

                chartPrincipal.Series.Add(sIngresos);
                chartPrincipal.Series.Add(sGastos);
            }
            else
            {
                MostrarAvisoSinDatos(chartPrincipal);
            }

            LimpiarChart(chartSecundario, "Composición de Ingresos por Medio de Pago");
            string medioTop = "N/A";
            decimal maxMedio = -1;

            if (TieneFilas(dtMedios))
            {
                Series sMedios = new Series("MediosPago")
                {
                    ChartType = SeriesChartType.Doughnut,
                    ToolTip = "#VALX: $ #VALY{N0} (#PERCENT{P1})"
                };
                sMedios["PieLabelStyle"] = "Outside";
                sMedios["DoughnutRadius"] = "55";
                sMedios.LabelForeColor = TemaManager.TextoPrincipal;
                sMedios.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                for (int i = 0; i < dtMedios.Rows.Count; i++)
                {
                    string medio = dtMedios.Rows[i]["MedioPago"].ToString();
                    decimal monto = Convert.ToDecimal(dtMedios.Rows[i]["Total"]);
                    if (monto > maxMedio) { maxMedio = monto; medioTop = medio; }

                    int idx = sMedios.Points.AddXY(medio, monto);
                    sMedios.Points[idx].Color = _paletaEstadistica[i % _paletaEstadistica.Length];
                    sMedios.Points[idx].Label = $"{medio}\n#PERCENT{{P0}}";
                    sMedios.Points[idx].LegendText = $"{medio} ({FormatearMoneda(monto)})";
                }
                chartSecundario.Series.Add(sMedios);
            }
            else
            {
                MostrarAvisoSinDatos(chartSecundario);
            }

            decimal balance = totalIngresos - totalGastos;
            ActualizarKpis(
                "INGRESOS TOTALES", FormatearMoneda(totalIngresos), Color.FromArgb(22, 163, 74),
                "GASTOS TOTALES", FormatearMoneda(totalGastos), Color.FromArgb(220, 38, 38),
                "BALANCE NETO", FormatearMoneda(balance), balance >= 0 ? Color.FromArgb(37, 99, 235) : Color.FromArgb(220, 38, 38),
                "MEDIO PRINCIPAL", medioTop, TemaManager.Acento
            );
        }

        // ---------------------------------------------------------------------
        // INFORME 2: MEMBRESÍAS Y CUOTAS (cuotas + membresias + tipos_membresias)
        // ---------------------------------------------------------------------
        private void CargarInformeMembresias(DateTime desde, DateTime hasta)
        {
            DataTable dtPlanes = _repo.ObtenerRecaudacionPorPlan(desde, hasta);
            DataTable dtSerie = _repo.ObtenerSerieCobroCuotas(desde, hasta);

            decimal totalCuotas = 0;
            long cantCuotas = 0;
            string planEstrella = "N/A";
            decimal maxPlan = -1;

            LimpiarChart(chartPrincipal, "Ranking de Recaudación por Plan de Membresía");
            chartPrincipal.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";

            if (TieneFilas(dtPlanes))
            {
                Series sPlanes = new Series("Recaudación")
                {
                    ChartType = SeriesChartType.Bar,
                    ToolTip = "#VALX: $ #VALY{N0}",
                    IsValueShownAsLabel = true,
                    LabelFormat = "$ #,##0",
                    LabelForeColor = TemaManager.TextoPrincipal,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                for (int i = 0; i < dtPlanes.Rows.Count; i++)
                {
                    string plan = dtPlanes.Rows[i]["PlanMembresia"].ToString();
                    decimal monto = Convert.ToDecimal(dtPlanes.Rows[i]["TotalRecaudado"]);
                    long cant = Convert.ToInt64(dtPlanes.Rows[i]["CantidadCuotas"]);

                    totalCuotas += monto;
                    cantCuotas += cant;
                    if (monto > maxPlan) { maxPlan = monto; planEstrella = plan; }

                    int idx = sPlanes.Points.AddXY($"{plan} ({cant})", monto);
                    sPlanes.Points[idx].Color = _paletaEstadistica[i % _paletaEstadistica.Length];
                }
                chartPrincipal.Series.Add(sPlanes);
                chartPrincipal.Legends[0].Enabled = false;
            }
            else
            {
                MostrarAvisoSinDatos(chartPrincipal);
            }

            LimpiarChart(chartSecundario, "Tendencia de Cobro de Cuotas");
            chartSecundario.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";

            if (TieneFilas(dtSerie))
            {
                Series sSerie = new Series("Cobros")
                {
                    ChartType = SeriesChartType.SplineArea,
                    Color = Color.FromArgb(140, 37, 99, 235),
                    BorderColor = Color.FromArgb(37, 99, 235),
                    BorderWidth = 3,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    ToolTip = "#VALX: $ #VALY{N0}"
                };

                foreach (DataRow row in dtSerie.Rows)
                {
                    sSerie.Points.AddXY(row["Periodo"].ToString(), Convert.ToDecimal(row["Total"]));
                }
                chartSecundario.Series.Add(sSerie);
            }
            else
            {
                MostrarAvisoSinDatos(chartSecundario);
            }

            decimal promedioCuota = cantCuotas > 0 ? totalCuotas / cantCuotas : 0;
            ActualizarKpis(
                "RECAUDACIÓN CUOTAS", FormatearMoneda(totalCuotas), Color.FromArgb(22, 163, 74),
                "CUOTAS COBRADAS", FormatearEntero(cantCuotas), Color.FromArgb(37, 99, 235),
                "VALOR PROMEDIO", FormatearMoneda(promedioCuota), Color.FromArgb(139, 92, 246),
                "PLAN MÁS RENTABLE", planEstrella, TemaManager.Acento
            );
        }

        // ---------------------------------------------------------------------
        // INFORME 3: VENTAS Y RENTABILIDAD (ventas + detalles_ventas + productos)
        // ---------------------------------------------------------------------
        private void CargarInformeVentas(DateTime desde, DateTime hasta)
        {
            DataTable dtTop = _repo.ObtenerTopProductosVendidos(desde, hasta);
            DataTable dtCat = _repo.ObtenerVentasPorCategoria(desde, hasta);
            DataTable dtResumen = _repo.ObtenerResumenTicketsVenta(desde, hasta);

            LimpiarChart(chartPrincipal, "Top 10 Productos: Facturación y Ganancia Neta");
            chartPrincipal.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";
            chartPrincipal.ChartAreas[0].AxisX.Interval = 1;

            if (TieneFilas(dtTop))
            {
                Series sFact = new Series("Facturación")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(37, 99, 235),
                    ToolTip = "#VALX | Facturación: $ #VALY{N0}"
                };

                Series sGan = new Series("Ganancia Neta")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(22, 163, 74),
                    ToolTip = "#VALX | Ganancia: $ #VALY{N0}"
                };

                foreach (DataRow row in dtTop.Rows)
                {
                    string prod = row["Producto"].ToString();
                    sFact.Points.AddXY(prod, Convert.ToDecimal(row["Facturacion"]));
                    sGan.Points.AddXY(prod, Convert.ToDecimal(row["GananciaEstimada"]));
                }

                chartPrincipal.Series.Add(sFact);
                chartPrincipal.Series.Add(sGan);
            }
            else
            {
                MostrarAvisoSinDatos(chartPrincipal);
            }

            LimpiarChart(chartSecundario, "Participación por Categoría de Producto");
            if (TieneFilas(dtCat))
            {
                Series sCat = new Series("Categorías")
                {
                    ChartType = SeriesChartType.Pie,
                    ToolTip = "#VALX: $ #VALY{N0} (#PERCENT{P1})"
                };
                sCat["PieLabelStyle"] = "Outside";
                sCat.LabelForeColor = TemaManager.TextoPrincipal;
                sCat.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

                for (int i = 0; i < dtCat.Rows.Count; i++)
                {
                    string cat = dtCat.Rows[i]["Categoria"].ToString();
                    decimal tot = Convert.ToDecimal(dtCat.Rows[i]["Total"]);
                    int idx = sCat.Points.AddXY(cat, tot);
                    sCat.Points[idx].Color = _paletaEstadistica[i % _paletaEstadistica.Length];
                    sCat.Points[idx].Label = $"{cat}\n#PERCENT{{P0}}";
                    sCat.Points[idx].LegendText = $"{cat} ({FormatearMoneda(tot)})";
                }
                chartSecundario.Series.Add(sCat);
            }
            else
            {
                MostrarAvisoSinDatos(chartSecundario);
            }

            long cantVentas = 0;
            decimal totalVendido = 0, ticketProm = 0, ventaMax = 0;
            if (TieneFilas(dtResumen))
            {
                cantVentas = Convert.ToInt64(dtResumen.Rows[0]["CantidadVentas"]);
                totalVendido = Convert.ToDecimal(dtResumen.Rows[0]["TotalVendido"]);
                ticketProm = Convert.ToDecimal(dtResumen.Rows[0]["TicketPromedio"]);
                ventaMax = Convert.ToDecimal(dtResumen.Rows[0]["VentaMaxima"]);
            }

            ActualizarKpis(
                "TOTAL VENDIDO", FormatearMoneda(totalVendido), Color.FromArgb(22, 163, 74),
                "TICKETS EMITIDOS", FormatearEntero(cantVentas), Color.FromArgb(37, 99, 235),
                "TICKET PROMEDIO", FormatearMoneda(ticketProm), Color.FromArgb(139, 92, 246),
                "VENTA MÁXIMA", FormatearMoneda(ventaMax), Color.FromArgb(245, 158, 11)
            );
        }

        // ---------------------------------------------------------------------
        // INFORME 4: SESIONES DE CAJA Y ARQUEOS (sesiones_caja + perfiles)
        // ---------------------------------------------------------------------
        private void CargarInformeArqueos(DateTime desde, DateTime hasta)
        {
            DataTable dtSesiones = _repo.ObtenerArqueosSesiones(desde, hasta);
            DataTable dtCajeros = _repo.ObtenerDesviosPorCajero(desde, hasta);

            int totalSesiones = TieneFilas(dtSesiones) ? dtSesiones.Rows.Count : 0;
            string tituloArqueo = totalSesiones > 15
                ? "Control de Arqueo (Últimas 15 sesiones): Teórico vs. Real"
                : "Control de Arqueo: Monto Teórico vs. Monto Real";

            LimpiarChart(chartPrincipal, tituloArqueo);
            chartPrincipal.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";

            decimal totalTeorico = 0, totalReal = 0;
            int sesionesConDesvio = 0;

            if (totalSesiones > 0)
            {
                Series sTeorico = new Series("Teórico Sistema")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(37, 99, 235),
                    ToolTip = "#VALX | Teórico: $ #VALY{N0}"
                };

                Series sReal = new Series("Real Declarado")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.FromArgb(22, 163, 74),
                    ToolTip = "#VALX | Real: $ #VALY{N0}"
                };

                int indiceInicioGrafico = Math.Max(0, totalSesiones - 15);

                for (int i = 0; i < totalSesiones; i++)
                {
                    DataRow row = dtSesiones.Rows[i];
                    decimal teo = Convert.ToDecimal(row["Teorico"]);
                    decimal real = Convert.ToDecimal(row["Real"]);
                    decimal dif = Convert.ToDecimal(row["Diferencia"]);

                    totalTeorico += teo;
                    totalReal += real;
                    if (dif != 0) sesionesConDesvio++;

                    if (i >= indiceInicioGrafico)
                    {
                        string lbl = row["SesionLabel"].ToString();
                        sTeorico.Points.AddXY(lbl, teo);
                        sReal.Points.AddXY(lbl, real);
                    }
                }

                chartPrincipal.Series.Add(sTeorico);
                chartPrincipal.Series.Add(sReal);
            }
            else
            {
                MostrarAvisoSinDatos(chartPrincipal);
            }

            LimpiarChart(chartSecundario, "Diferencia Neta Acumulada por Cajero");
            chartSecundario.ChartAreas[0].AxisY.LabelStyle.Format = "$ #,##0";

            if (TieneFilas(dtCajeros))
            {
                Series sDesvio = new Series("Diferencia ($)")
                {
                    ChartType = SeriesChartType.Bar,
                    ToolTip = "#VALX | Diferencia: $ #VALY{N0}",
                    IsValueShownAsLabel = true,
                    LabelFormat = "$ #,##0",
                    LabelForeColor = TemaManager.TextoPrincipal,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                foreach (DataRow row in dtCajeros.Rows)
                {
                    string cajero = row["Cajero"].ToString();
                    decimal dif = Convert.ToDecimal(row["DiferenciaAcumulada"]);
                    int idx = sDesvio.Points.AddXY(cajero, dif);
                    sDesvio.Points[idx].Color = dif == 0
                        ? Color.FromArgb(22, 163, 74)
                        : (dif > 0 ? Color.FromArgb(37, 99, 235) : Color.FromArgb(220, 38, 38));
                }

                chartSecundario.Series.Add(sDesvio);
                chartSecundario.Legends[0].Enabled = false;
            }
            else
            {
                MostrarAvisoSinDatos(chartSecundario);
            }

            decimal desvioTotal = totalReal - totalTeorico;
            ActualizarKpis(
                "SESIONES AUDITADAS", FormatearEntero(totalSesiones), Color.FromArgb(37, 99, 235),
                "TOTAL TEÓRICO", FormatearMoneda(totalTeorico), TemaManager.TextoPrincipal,
                "TOTAL REAL", FormatearMoneda(totalReal), Color.FromArgb(22, 163, 74),
                "DESVÍO NETO", $"{FormatearMoneda(desvioTotal)} ({sesionesConDesvio} c/dif)", desvioTotal == 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38)
            );
        }

        // ---------------------------------------------------------------------
        // INFORME 5: SOCIOS Y ASISTENCIAS (socios + asistencias)
        // ---------------------------------------------------------------------
        private void CargarInformeSociosAsistencias(DateTime desde, DateTime hasta)
        {
            DataTable dtAltas = _repo.ObtenerAltasSocios(desde, hasta);
            DataTable dtDias = _repo.ObtenerAsistenciasPorDiaSemana(desde, hasta);
            int sociosActivos = _repo.ObtenerTotalSociosActivos();

            long totalAltas = 0;
            LimpiarChart(chartPrincipal, "Curva de Inscripción de Nuevos Socios");

            if (TieneFilas(dtAltas))
            {
                Series sAltas = new Series("Nuevos Socios")
                {
                    ChartType = SeriesChartType.SplineArea,
                    Color = Color.FromArgb(135, 22, 163, 74),
                    BorderColor = Color.FromArgb(22, 163, 74),
                    BorderWidth = 3,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    ToolTip = "#VALX: #VALY{N0} altas"
                };

                foreach (DataRow row in dtAltas.Rows)
                {
                    long cant = Convert.ToInt64(row["NuevosSocios"]);
                    totalAltas += cant;
                    sAltas.Points.AddXY(row["Periodo"].ToString(), cant);
                }
                chartPrincipal.Series.Add(sAltas);
            }
            else
            {
                MostrarAvisoSinDatos(chartPrincipal);
            }

            LimpiarChart(chartSecundario, "Frecuencia de Asistencias por Día de Semana");
            chartSecundario.ChartAreas[0].AxisX.Interval = 1;

            long totalAsistencias = 0;
            string diaPico = "N/A";
            long maxAsist = -1;

            if (TieneFilas(dtDias))
            {
                Series sDias = new Series("Asistencias")
                {
                    ChartType = SeriesChartType.Column,
                    ToolTip = "#VALX: #VALY{N0} ingresos",
                    IsValueShownAsLabel = true,
                    LabelFormat = "N0",
                    LabelForeColor = TemaManager.TextoPrincipal,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                foreach (DataRow row in dtDias.Rows)
                {
                    string dia = row["DiaSemana"].ToString();
                    long cant = Convert.ToInt64(row["Cantidad"]);
                    totalAsistencias += cant;
                    if (cant > maxAsist) { maxAsist = cant; diaPico = dia; }
                    sDias.Points.AddXY(dia, cant);
                }

                foreach (DataPoint pt in sDias.Points)
                {
                    pt.Color = (pt.YValues[0] == maxAsist)
                        ? Color.FromArgb(245, 158, 11)
                        : Color.FromArgb(37, 99, 235);
                }

                chartSecundario.Series.Add(sDias);
                chartSecundario.Legends[0].Enabled = false;
            }
            else
            {
                MostrarAvisoSinDatos(chartSecundario);
            }

            ActualizarKpis(
                "SOCIOS ACTIVOS", FormatearEntero(sociosActivos), Color.FromArgb(22, 163, 74),
                "ALTAS EN PERÍODO", FormatearEntero(totalAltas), Color.FromArgb(37, 99, 235),
                "TOTAL ASISTENCIAS", FormatearEntero(totalAsistencias), Color.FromArgb(139, 92, 246),
                "DÍA PICO SEMANAL", diaPico, Color.FromArgb(245, 158, 11)
            );
        }

        // =====================================================================
        // CONTROLES DE FILTRO DE FECHAS Y EVENTOS
        // =====================================================================
        private void cmbTipoInforme_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerarInformeActual();
        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            _cargando = true;
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
                dtpHasta.Value = dtpDesde.Value.Date;
            _cargando = false;

            DetectarPresetPorFechas();
            GenerarInformeActual();
        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            _cargando = true;
            if (dtpHasta.Value.Date < dtpDesde.Value.Date)
                dtpDesde.Value = dtpHasta.Value.Date;
            _cargando = false;

            DetectarPresetPorFechas();
            GenerarInformeActual();
        }

        private void btnHoy_Click(object sender, EventArgs e)
        {
            _cargando = true;
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            _cargando = false;

            SeleccionarBotonRango(btnHoy);
            GenerarInformeActual();
        }

        private void btnSemana_Click(object sender, EventArgs e)
        {
            _cargando = true;
            dtpDesde.Value = DateTime.Today.AddDays(-6);
            dtpHasta.Value = DateTime.Today;
            _cargando = false;

            SeleccionarBotonRango(btnSemana);
            GenerarInformeActual();
        }

        private void EstablecerRangoMesActual(bool recargar = true)
        {
            _cargando = true;
            DateTime hoy = DateTime.Today;
            DateTime primero = new DateTime(hoy.Year, hoy.Month, 1);
            dtpDesde.Value = primero;
            dtpHasta.Value = primero.AddMonths(1).AddDays(-1);
            _cargando = false;

            SeleccionarBotonRango(btnMesActual);
            if (recargar) GenerarInformeActual();
        }

        private void btnMesActual_Click(object sender, EventArgs e)
        {
            EstablecerRangoMesActual(recargar: true);
        }

        private void btnAnioActual_Click(object sender, EventArgs e)
        {
            _cargando = true;
            int anio = DateTime.Today.Year;
            dtpDesde.Value = new DateTime(anio, 1, 1);
            dtpHasta.Value = new DateTime(anio, 12, 31);
            _cargando = false;

            SeleccionarBotonRango(btnAnioActual);
            GenerarInformeActual();
        }

        private void btnTodo_Click(object sender, EventArgs e)
        {
            _cargando = true;
            dtpDesde.Value = new DateTime(2020, 1, 1);
            dtpHasta.Value = DateTime.Today.AddDays(1);
            _cargando = false;

            SeleccionarBotonRango(btnTodo);
            GenerarInformeActual();
        }

        private void btnExportarPng_Click(object sender, EventArgs e)
        {
            if (tlpGraficos.Width <= 0 || tlpGraficos.Height <= 0)
            {
                MessageBox.Show(
                    "No hay área de gráficos visible para exportar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Imagen PNG (*.png)|*.png";
                sfd.FileName = $"InformeCaja_{DateTime.Now:yyyyMMdd_HH-mm-ss}.png";
                sfd.Title = "Guardar Informe Estadístico como Imagen";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (Bitmap bmp = new Bitmap(tlpGraficos.Width, tlpGraficos.Height))
                    {
                        tlpGraficos.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                        bmp.Save(sfd.FileName, ImageFormat.Png);
                    }

                    MessageBox.Show(
                        "Gráficos guardados correctamente en formato PNG.",
                        "Imagen Exportada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"No se pudo guardar la imagen:\n{ex.Message}",
                        "Error al Exportar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // =====================================================================
        // ACTUALIZACIÓN VISUAL DEL BOTÓN DE RANGO ACTIVO
        // =====================================================================
        private void SeleccionarBotonRango(Button botonActivo)
        {
            Button[] botonesRango = { btnHoy, btnSemana, btnMesActual, btnAnioActual, btnTodo };

            foreach (Button btn in botonesRango)
            {
                btn.Tag = (btn == botonActivo) ? "Primario" : "Secundario";
            }

            TemaManager.AplicarTemaGlobal(pnlFiltros);
            AplicarEstilosTema();
        }

        private void DetectarPresetPorFechas()
        {
            DateTime hoy = DateTime.Today;
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            DateTime inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            DateTime inicioAnio = new DateTime(hoy.Year, 1, 1);
            DateTime finAnio = new DateTime(hoy.Year, 12, 31);

            if (desde == hoy && hasta == hoy)
                SeleccionarBotonRango(btnHoy);
            else if (desde == hoy.AddDays(-6) && hasta == hoy)
                SeleccionarBotonRango(btnSemana);
            else if (desde == inicioMes && hasta == finMes)
                SeleccionarBotonRango(btnMesActual);
            else if (desde == inicioAnio && hasta == finAnio)
                SeleccionarBotonRango(btnAnioActual);
            else if (desde == new DateTime(2020, 1, 1) && hasta >= hoy)
                SeleccionarBotonRango(btnTodo);
            else
                SeleccionarBotonRango(null);
        }

        // =====================================================================
        // ADAPTADOR DE TEMA CLARO / OSCURO PARA DATETIMEPICKER
        // =====================================================================
        private class DateTimePickerTemaHelper : NativeWindow, IDisposable
        {
            private const int WM_PAINT = 0x000F;
            private const int WM_ERASEBKGND = 0x0014;
            private const int DTM_GETMONTHCAL = 0x1008;
            private const int MCM_GETMINREQRECT = 0x1009;

            private const uint SWP_NOMOVE = 0x0002;
            private const uint SWP_NOZORDER = 0x0004;
            private const uint SWP_NOACTIVATE = 0x0010;
            private const uint SWP_FRAMECHANGED = 0x0020;

            [StructLayout(LayoutKind.Sequential)]
            private struct RECT
            {
                public int Left;
                public int Top;
                public int Right;
                public int Bottom;
            }

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref RECT lParam);

            [DllImport("user32.dll")]
            private static extern IntPtr GetParent(IntPtr hWnd);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

            [DllImport("uxtheme.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);

            private readonly DateTimePicker _dtp;
            private bool _disposed;

            public DateTimePickerTemaHelper(DateTimePicker dtp)
            {
                _dtp = dtp;
                if (_dtp.IsHandleCreated) AssignHandle(_dtp.Handle);
                _dtp.HandleCreated += Dtp_HandleCreated;
                _dtp.HandleDestroyed += Dtp_HandleDestroyed;
                _dtp.DropDown += Dtp_DropDown;
                ActualizarColores();
            }

            private void Dtp_HandleCreated(object sender, EventArgs e)
            {
                if (!_disposed && _dtp.IsHandleCreated) AssignHandle(_dtp.Handle);
            }

            private void Dtp_HandleDestroyed(object sender, EventArgs e)
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
            }

            public void ActualizarColores()
            {
                if (_disposed || _dtp.IsDisposed) return;
                _dtp.CalendarMonthBackground = TemaManager.FondoSecundario;
                _dtp.CalendarForeColor = TemaManager.TextoPrincipal;
                _dtp.CalendarTitleBackColor = TemaManager.Acento;
                _dtp.CalendarTitleForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
                _dtp.CalendarTrailingForeColor = TemaManager.TextoSecundario;
                _dtp.Invalidate();
            }

            private void Dtp_DropDown(object sender, EventArgs e)
            {
                if (_disposed || _dtp.IsDisposed) return;

                IntPtr hMonthCal = SendMessage(_dtp.Handle, DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero);
                if (hMonthCal == IntPtr.Zero) return;

                SetWindowTheme(hMonthCal, "", "");

                RECT reqRect = new RECT();
                SendMessage(hMonthCal, MCM_GETMINREQRECT, IntPtr.Zero, ref reqRect);

                int calWidth = (reqRect.Right - reqRect.Left) + 2;
                int calHeight = (reqRect.Bottom - reqRect.Top) + 4;

                IntPtr hDropDown = GetParent(hMonthCal);
                if (hDropDown != IntPtr.Zero && hDropDown != _dtp.Handle)
                {
                    Point screenPos = _dtp.PointToScreen(new Point(0, _dtp.Height));
                    int totalWidth = calWidth + 2;
                    int totalHeight = calHeight + 2;

                    Rectangle areaTrabajo = Screen.FromControl(_dtp).WorkingArea;
                    if (screenPos.X + totalWidth > areaTrabajo.Right)
                        screenPos.X = areaTrabajo.Right - totalWidth;
                    if (screenPos.Y + totalHeight > areaTrabajo.Bottom)
                        screenPos.Y = _dtp.PointToScreen(Point.Empty).Y - totalHeight;

                    SetWindowPos(hDropDown, IntPtr.Zero, screenPos.X, screenPos.Y, totalWidth, totalHeight, SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                    SetWindowPos(hMonthCal, IntPtr.Zero, 1, 1, calWidth, calHeight, SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }
                else
                {
                    SetWindowPos(hMonthCal, IntPtr.Zero, 0, 0, calWidth, calHeight, SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_ERASEBKGND) { m.Result = (IntPtr)1; return; }
                base.WndProc(ref m);
                if (m.Msg == WM_PAINT) PintarControl();
            }

            private void PintarControl()
            {
                if (_disposed || _dtp.IsDisposed || !_dtp.IsHandleCreated || _dtp.Width <= 0 || _dtp.Height <= 0) return;

                Color fondo = _dtp.Enabled ? TemaManager.FondoSecundario : TemaManager.FondoPrincipal;
                Color texto = _dtp.Enabled ? TemaManager.TextoPrincipal : TemaManager.TextoSecundario;
                Color borde = Color.FromArgb(95, TemaManager.TextoSecundario);

                using (Graphics g = Graphics.FromHwnd(_dtp.Handle))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (SolidBrush b = new SolidBrush(fondo)) g.FillRectangle(b, 0, 0, _dtp.Width, _dtp.Height);
                    using (Pen p = new Pen(borde, 1)) g.DrawRectangle(p, 0, 0, _dtp.Width - 1, _dtp.Height - 1);

                    Rectangle rectTexto = new Rectangle(6, 0, _dtp.Width - 26, _dtp.Height);
                    TextRenderer.DrawText(g, _dtp.Text, _dtp.Font, rectTexto, texto, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);

                    int cx = _dtp.Width - 13, cy = _dtp.Height / 2;
                    Point[] flecha = { new Point(cx - 4, cy - 2), new Point(cx + 4, cy - 2), new Point(cx, cy + 3) };
                    using (SolidBrush bf = new SolidBrush(texto)) g.FillPolygon(bf, flecha);
                }
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;

                _dtp.HandleCreated -= Dtp_HandleCreated;
                _dtp.HandleDestroyed -= Dtp_HandleDestroyed;
                _dtp.DropDown -= Dtp_DropDown;

                if (Handle != IntPtr.Zero) ReleaseHandle();
            }
        }

        private void ConfigurarBarraFiltrosAdaptativa()
        {
            if (tlpBarraFiltros == null) return;

            if (_flpRangos == null || _flpRangos.IsDisposed)
            {
                _flpRangos = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    AutoScroll = false,
                    Margin = new Padding(4, 3, 4, 3),
                    BackColor = Color.Transparent
                };
            }

            tlpBarraFiltros.SuspendLayout();
            _flpRangos.SuspendLayout();

            tlpBarraFiltros.Controls.Clear();
            tlpBarraFiltros.ColumnStyles.Clear();
            tlpBarraFiltros.RowStyles.Clear();

            tlpBarraFiltros.ColumnCount = 6;
            tlpBarraFiltros.RowCount = 2;

            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F)); // Etiquetas
            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F)); // dtpDesde
            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));  // Hasta:
            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F)); // dtpHasta
            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));  // Combo / Botones de rango
            tlpBarraFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F)); // Exportar PNG

            tlpBarraFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpBarraFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Fila 0
            tlpBarraFiltros.Controls.Add(lblTipoInforme, 0, 0);
            tlpBarraFiltros.Controls.Add(cmbTipoInforme, 1, 0);
            tlpBarraFiltros.SetColumnSpan(cmbTipoInforme, 4);
            cmbTipoInforme.Dock = DockStyle.Fill;
            tlpBarraFiltros.Controls.Add(btnExportarPng, 5, 0);

            // Fila 1
            tlpBarraFiltros.Controls.Add(lblDesde, 0, 1);
            tlpBarraFiltros.Controls.Add(dtpDesde, 1, 1);
            tlpBarraFiltros.Controls.Add(lblHasta, 2, 1);
            tlpBarraFiltros.Controls.Add(dtpHasta, 3, 1);

            _flpRangos.Controls.Clear();
            var rangos = new[]
            {
        (btn: btnHoy, ancho: 64),
        (btn: btnSemana, ancho: 104),
        (btn: btnMesActual, ancho: 96),
        (btn: btnAnioActual, ancho: 98),
        (btn: btnTodo, ancho: 122)
    };

            foreach (var item in rangos)
            {
                item.btn.Dock = DockStyle.None;
                item.btn.Size = new Size(item.ancho, 32);
                item.btn.Margin = new Padding(0, 2, 6, 2);
                _flpRangos.Controls.Add(item.btn);
            }

            tlpBarraFiltros.Controls.Add(_flpRangos, 4, 1);
            tlpBarraFiltros.SetColumnSpan(_flpRangos, 2);

            _flpRangos.ResumeLayout(true);
            tlpBarraFiltros.ResumeLayout(true);
        }
    }
}