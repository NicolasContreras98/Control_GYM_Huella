using ClosedXML.Excel;
using Control_Gym.Capa_de_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using static Control_Gym.Capa_de_datos.ExportarExcelRepositorio;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmExportarExcel : Form
    {
        private readonly ExportarExcelRepositorio _repo = new ExportarExcelRepositorio();
        private bool _actualizandoFechas = false;
        private readonly DateTimePickerTemaHelper _temaDtpDesde;
        private readonly DateTimePickerTemaHelper _temaDtpHasta;

        public FrmExportarExcel()
        {
            InitializeComponent();

            _temaDtpDesde = new DateTimePickerTemaHelper(dtpFechaDesde);
            _temaDtpHasta = new DateTimePickerTemaHelper(dtpFechaHasta);

            TemaManager.AplicarTemaGlobal(this);
            AplicarEstilosEspecificos();
            ConfigurarModosExportacion();
            EstablecerRangoMesActual(recargarPreview: false);
            CargarListaTablas();
            ActualizarResumenSeleccion();

            this.BackColorChanged += (s, e) => AplicarEstilosEspecificos();
        }

        public void InicializarFormulario()
        {
            AplicarEstilosEspecificos();
            if (clbTablas.SelectedIndex >= 0 && clbTablas.SelectedItem is TablaExportableInfo tablaSeleccionada)
            {
                CargarVistaPrevia(tablaSeleccionada);
            }
            else
            {
                LimpiarVistaPrevia();
            }
            ActualizarResumenSeleccion();
        }

        private void ConfigurarModosExportacion()
        {
            cmbModoExportacion.Items.Clear();
            cmbModoExportacion.Items.Add("📑 1 Excel (hoja por tabla)");
            cmbModoExportacion.Items.Add("📄 1 Excel (todo en 1 hoja)");
            cmbModoExportacion.Items.Add("📂 Archivos separados (.xlsx)");
            cmbModoExportacion.SelectedIndex = 0;
        }

        private void AplicarEstilosEspecificos()
        {
            this.BackColor = TemaManager.FondoPrincipal;

            pnlRangoFechas.BackColor = TemaManager.FondoElemento;
            tlpRangoFechas.BackColor = Color.Transparent;
            tlpPresetsFecha.BackColor = Color.Transparent;
            chkFiltrarFechas.BackColor = Color.Transparent;

            clbTablas.BackColor = TemaManager.FondoElemento;
            clbTablas.ForeColor = TemaManager.TextoPrincipal;
            cmbModoExportacion.BackColor = TemaManager.FondoElemento;
            cmbModoExportacion.ForeColor = TemaManager.TextoPrincipal;

            lblTituloLista.ForeColor = TemaManager.TextoPrincipal;
            lblTituloPreview.ForeColor = TemaManager.TextoPrincipal;
            lblResumenSeleccion.ForeColor = TemaManager.TextoPrincipal;
            chkFiltrarFechas.ForeColor = TemaManager.TextoPrincipal;
            lblDesde.ForeColor = TemaManager.TextoPrincipal;
            lblHasta.ForeColor = TemaManager.TextoPrincipal;

            _temaDtpDesde?.ActualizarColores();
            _temaDtpHasta?.ActualizarColores();
            TemaManager.AplicarTemaDataGridView(dgvVistaPrevia);
        }

        private void EstablecerRangoMesActual(bool recargarPreview = true)
        {
            _actualizandoFechas = true;
            DateTime hoy = DateTime.Today;
            DateTime primerDia = new DateTime(hoy.Year, hoy.Month, 1);
            DateTime ultimoDia = primerDia.AddMonths(1).AddDays(-1);

            dtpFechaDesde.Value = primerDia;
            dtpFechaHasta.Value = ultimoDia;
            _actualizandoFechas = false;

            ActualizarResumenSeleccion();
            if (recargarPreview)
                RefrescarVistaPreviaSiCorresponde();
        }

        private void EstablecerRangoAnioActual()
        {
            _actualizandoFechas = true;
            int anio = DateTime.Today.Year;
            dtpFechaDesde.Value = new DateTime(anio, 1, 1);
            dtpFechaHasta.Value = new DateTime(anio, 12, 31);
            _actualizandoFechas = false;

            ActualizarResumenSeleccion();
            RefrescarVistaPreviaSiCorresponde();
        }

        private void CargarListaTablas()
        {
            clbTablas.Items.Clear();
            List<TablaExportableInfo> tablas = _repo.ObtenerTablasDisponibles();

            foreach (var tabla in tablas)
            {
                clbTablas.Items.Add(tabla, false);
            }

            clbTablas.ClearSelected();
            LimpiarVistaPrevia();
        }

        private void LimpiarVistaPrevia()
        {
            dgvVistaPrevia.DataSource = null;
            dgvVistaPrevia.Rows.Clear();
            dgvVistaPrevia.Columns.Clear();
            lblTituloPreview.Text = "👁️ Haz clic en una tabla para ver su vista previa";
        }

        private void RefrescarVistaPreviaSiCorresponde()
        {
            if (clbTablas.SelectedIndex >= 0 && clbTablas.SelectedItem is TablaExportableInfo tablaSeleccionada)
            {
                CargarVistaPrevia(tablaSeleccionada);
            }
        }

        private void clbTablas_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefrescarVistaPreviaSiCorresponde();
        }

        private void CargarVistaPrevia(TablaExportableInfo tabla)
        {
            try
            {
                DataTable dt = _repo.ObtenerDatosTabla(
                    tabla,
                    chkFiltrarFechas.Checked,
                    dtpFechaDesde.Value,
                    dtpFechaHasta.Value
                ) ?? new DataTable();

                dgvVistaPrevia.DataSource = dt;
                string notaRango = (chkFiltrarFechas.Checked && !tabla.SoportaFiltroFecha)
                    ? " - Catálogo completo"
                    : "";

                lblTituloPreview.Text = $"👁️ Vista previa: {tabla.NombreHojaExcel} ({dt.Rows.Count:N0} registros{notaRango})";
                dgvVistaPrevia.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar vista previa de {tabla.NombreHojaExcel}:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkFiltrarFechas_CheckedChanged(object sender, EventArgs e)
        {
            bool activo = chkFiltrarFechas.Checked;
            dtpFechaDesde.Enabled = activo;
            dtpFechaHasta.Enabled = activo;
            btnMesActual.Enabled = activo;
            btnAnioActual.Enabled = activo;

            dtpFechaDesde.Invalidate();
            dtpFechaHasta.Invalidate();

            ActualizarResumenSeleccion();
            RefrescarVistaPreviaSiCorresponde();
        }

        private void dtpFechaDesde_ValueChanged(object sender, EventArgs e)
        {
            if (_actualizandoFechas) return;
            _actualizandoFechas = true;
            if (dtpFechaDesde.Value.Date > dtpFechaHasta.Value.Date)
                dtpFechaHasta.Value = dtpFechaDesde.Value.Date;
            _actualizandoFechas = false;

            ActualizarResumenSeleccion();
            RefrescarVistaPreviaSiCorresponde();
        }

        private void dtpFechaHasta_ValueChanged(object sender, EventArgs e)
        {
            if (_actualizandoFechas) return;
            _actualizandoFechas = true;
            if (dtpFechaHasta.Value.Date < dtpFechaDesde.Value.Date)
                dtpFechaDesde.Value = dtpFechaHasta.Value.Date;
            _actualizandoFechas = false;

            ActualizarResumenSeleccion();
            RefrescarVistaPreviaSiCorresponde();
        }

        private void btnMesActual_Click(object sender, EventArgs e)
        {
            EstablecerRangoMesActual(recargarPreview: true);
        }

        private void btnAnioActual_Click(object sender, EventArgs e)
        {
            EstablecerRangoAnioActual();
        }

        private void clbTablas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((MethodInvoker)ActualizarResumenSeleccion);
        }

        private void ActualizarResumenSeleccion()
        {
            int cantidad = clbTablas.CheckedItems.Count;
            string textoTablas = cantidad == 1
                ? "✅ 1 tabla marcada"
                : $"📋 {cantidad} tablas marcadas";

            string textoPeriodo = chkFiltrarFechas.Checked
                ? $"📅 Período: {dtpFechaDesde.Value:dd/MM/yyyy} al {dtpFechaHasta.Value:dd/MM/yyyy}"
                : "♾️ Período: Historial completo";

            lblResumenSeleccion.Text = $"{textoTablas}   |   {textoPeriodo}";
        }

        private void btnMarcarTodas_Click(object sender, EventArgs e)
        {
            clbTablas.ItemCheck -= clbTablas_ItemCheck;
            for (int i = 0; i < clbTablas.Items.Count; i++)
            {
                clbTablas.SetItemChecked(i, true);
            }
            clbTablas.ItemCheck += clbTablas_ItemCheck;
            ActualizarResumenSeleccion();
        }

        private void btnDesmarcarTodas_Click(object sender, EventArgs e)
        {
            clbTablas.ItemCheck -= clbTablas_ItemCheck;
            for (int i = 0; i < clbTablas.Items.Count; i++)
            {
                clbTablas.SetItemChecked(i, false);
            }
            clbTablas.ItemCheck += clbTablas_ItemCheck;
            ActualizarResumenSeleccion();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            List<TablaExportableInfo> tablasAExportar = new List<TablaExportableInfo>();
            for (int i = 0; i < clbTablas.Items.Count; i++)
            {
                if (clbTablas.GetItemChecked(i) && clbTablas.Items[i] is TablaExportableInfo info)
                {
                    tablasAExportar.Add(info);
                }
            }

            if (tablasAExportar.Count == 0)
            {
                MessageBox.Show("⚠️ Por favor, marca al menos una tabla antes de exportar.", "Ninguna tabla seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int modo = cmbModoExportacion.SelectedIndex;
            string horaActual = DateTime.Now.ToString("HH-mm-ss");
            string sufijoArchivo = chkFiltrarFechas.Checked
                ? $"{dtpFechaDesde.Value:yyyyMMdd}_a_{dtpFechaHasta.Value:yyyyMMdd}_{horaActual}"
                : $"Completo_{DateTime.Now:yyyyMMdd}_{horaActual}";

            if (modo == 2)
            {
                ExportarEnArchivosSeparados(tablasAExportar, sufijoArchivo);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"ControlGym_{sufijoArchivo}.xlsx";
                sfd.Title = "📊 Guardar archivo Excel";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    btnExportarExcel.Enabled = false;

                    StringBuilder resumen = new StringBuilder();

                    using (var workbook = new XLWorkbook())
                    {
                        if (modo == 0)
                        {
                            var hojaResumen = workbook.Worksheets.Add("Resumen");
                            hojaResumen.Cell(1, 1).Value = ConfigGimnasio.Nombre;
                            hojaResumen.Cell(1, 1).Style.Font.Bold = true;
                            hojaResumen.Cell(1, 1).Style.Font.FontSize = 14;

                            hojaResumen.Cell(2, 1).Value = chkFiltrarFechas.Checked
                                ? $"Período filtrado: {dtpFechaDesde.Value:dd/MM/yyyy} al {dtpFechaHasta.Value:dd/MM/yyyy}"
                                : "Período: Historial completo";

                            hojaResumen.Cell(4, 1).Value = "Tabla Exportada (Clic para ir)";
                            hojaResumen.Cell(4, 2).Value = "Registros";
                            var headerRes = hojaResumen.Range(4, 1, 4, 2);
                            headerRes.Style.Font.Bold = true;
                            headerRes.Style.Font.FontColor = XLColor.White;
                            headerRes.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B");

                            int filaResumen = 5;

                            foreach (TablaExportableInfo tabla in tablasAExportar)
                            {
                                DataTable dt = _repo.ObtenerDatosTabla(tabla, chkFiltrarFechas.Checked, dtpFechaDesde.Value, dtpFechaHasta.Value) ?? new DataTable();
                                var hoja = workbook.Worksheets.Add(tabla.NombreHojaExcel);

                                EscribirDataTableEnHoja(hoja, dt, filaInicio: 1, aplicarAutofiltro: true);
                                hoja.SheetView.FreezeRows(1);
                                hoja.Columns().AdjustToContents();

                                var celdaLink = hojaResumen.Cell(filaResumen, 1);
                                celdaLink.Value = tabla.NombreHojaExcel;
                                celdaLink.SetHyperlink(new XLHyperlink($"'{tabla.NombreHojaExcel}'!A1"));
                                celdaLink.Style.Font.FontColor = XLColor.FromHtml("#2563EB");
                                celdaLink.Style.Font.Underline = XLFontUnderlineValues.Single;

                                hojaResumen.Cell(filaResumen, 2).Value = dt.Rows.Count;
                                hojaResumen.Cell(filaResumen, 2).Style.NumberFormat.Format = "#,##0";

                                resumen.AppendLine($"• {tabla.NombreHojaExcel}: {dt.Rows.Count:N0} registros");
                                filaResumen++;
                            }

                            var rangoResumen = hojaResumen.Range(4, 1, filaResumen - 1, 2);
                            rangoResumen.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            rangoResumen.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            hojaResumen.Columns().AdjustToContents();
                        }
                        else
                        {
                            var hojaUnica = workbook.Worksheets.Add("Datos Exportados");
                            int filaActual = 1;

                            foreach (TablaExportableInfo tabla in tablasAExportar)
                            {
                                DataTable dt = _repo.ObtenerDatosTabla(tabla, chkFiltrarFechas.Checked, dtpFechaDesde.Value, dtpFechaHasta.Value) ?? new DataTable();

                                var celdaTitulo = hojaUnica.Cell(filaActual, 1);
                                celdaTitulo.Value = $"{tabla.NombreHojaExcel.ToUpper()} ({dt.Rows.Count:N0} registros)";
                                celdaTitulo.Style.Font.Bold = true;
                                celdaTitulo.Style.Font.FontSize = 12;
                                celdaTitulo.Style.Font.FontColor = XLColor.FromHtml("#1E293B");
                                filaActual++;

                                filaActual = EscribirDataTableEnHoja(hojaUnica, dt, filaInicio: filaActual, aplicarAutofiltro: false);
                                filaActual += 2;

                                resumen.AppendLine($"• {tabla.NombreHojaExcel}: {dt.Rows.Count:N0} registros");
                            }

                            hojaUnica.Columns().AdjustToContents();
                        }

                        workbook.SaveAs(sfd.FileName);
                    }

                    string mensajeExito = $"✅ Exportación completada ({tablasAExportar.Count} tablas):\n\n{resumen}\n¿Deseas abrir el archivo Excel ahora?";
                    if (MessageBox.Show(mensajeExito, "Excel Generado", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = sfd.FileName, UseShellExecute = true });
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show("⚠️ No se pudo guardar el archivo porque está abierto en Excel u otro programa.\n\nCiérralo e intenta nuevamente.", "Archivo en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"🚨 Error al generar el archivo Excel:\n{ex.Message}", "Error de Exportación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                    btnExportarExcel.Enabled = true;
                }
            }
        }

        private void ExportarEnArchivosSeparados(List<TablaExportableInfo> tablasAExportar, string sufijoArchivo)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "📁 Selecciona la carpeta donde se guardarán los archivos Excel individuales";
                if (fbd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    btnExportarExcel.Enabled = false;

                    StringBuilder resumen = new StringBuilder();

                    foreach (TablaExportableInfo tabla in tablasAExportar)
                    {
                        DataTable dt = _repo.ObtenerDatosTabla(tabla, chkFiltrarFechas.Checked, dtpFechaDesde.Value, dtpFechaHasta.Value) ?? new DataTable();
                        string nombreArchivo = $"{tabla.NombreHojaExcel.Replace(" ", "_")}_{sufijoArchivo}.xlsx";
                        string rutaCompleta = Path.Combine(fbd.SelectedPath, nombreArchivo);

                        using (var workbook = new XLWorkbook())
                        {
                            var hoja = workbook.Worksheets.Add(tabla.NombreHojaExcel);
                            EscribirDataTableEnHoja(hoja, dt, filaInicio: 1, aplicarAutofiltro: true);
                            hoja.SheetView.FreezeRows(1);
                            hoja.Columns().AdjustToContents();
                            workbook.SaveAs(rutaCompleta);
                        }

                        resumen.AppendLine($"• {nombreArchivo} ({dt.Rows.Count:N0} registros)");
                    }

                    if (MessageBox.Show($"✅ Se generaron {tablasAExportar.Count} archivos Excel en la carpeta elegida:\n\n{resumen}\n¿Deseas abrir la carpeta ahora?", "Exportación Completa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = fbd.SelectedPath, UseShellExecute = true });
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show("⚠️ Uno de los archivos Excel está abierto actualmente.\n\nCiérralo e intenta nuevamente.", "Archivo en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"🚨 Error al exportar archivos separados:\n{ex.Message}", "Error de Exportación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                    btnExportarExcel.Enabled = true;
                }
            }
        }

        private int EscribirDataTableEnHoja(IXLWorksheet hoja, DataTable dt, int filaInicio, bool aplicarAutofiltro)
        {
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                var celdaHeader = hoja.Cell(filaInicio, c + 1);
                celdaHeader.Value = dt.Columns[c].ColumnName;
                celdaHeader.Style.Font.Bold = true;
                celdaHeader.Style.Font.FontColor = XLColor.White;
                celdaHeader.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B");
                celdaHeader.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            for (int r = 0; r < dt.Rows.Count; r++)
            {
                int filaDestino = filaInicio + 1 + r;
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    object val = dt.Rows[r][c];
                    var celda = hoja.Cell(filaDestino, c + 1);

                    if (val == null || val == DBNull.Value)
                    {
                        celda.Value = "";
                    }
                    else if (val is short || val is int || val is long || val is decimal || val is double || val is float)
                    {
                        celda.Value = Convert.ToDouble(val);
                        string colName = dt.Columns[c].ColumnName;
                        if (colName.Contains("DNI") || colName.Contains("N°"))
                            celda.Style.NumberFormat.Format = "0";
                        else
                            celda.Style.NumberFormat.Format = "#,##0";
                    }
                    else if (val is DateTime fecha)
                    {
                        celda.Value = fecha;
                        celda.Style.DateFormat.Format = (fecha.Hour == 0 && fecha.Minute == 0)
                            ? "dd/MM/yyyy"
                            : "dd/MM/yyyy HH:mm";
                    }
                    else
                    {
                        celda.Value = val.ToString();
                    }
                }
            }

            int ultimaFila = Math.Max(filaInicio, filaInicio + dt.Rows.Count);
            if (dt.Columns.Count > 0)
            {
                var rango = hoja.Range(filaInicio, 1, ultimaFila, dt.Columns.Count);
                rango.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rango.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                rango.Style.Border.OutsideBorderColor = XLColor.LightGray;
                rango.Style.Border.InsideBorderColor = XLColor.LightGray;

                if (aplicarAutofiltro && dt.Rows.Count > 0)
                    rango.SetAutoFilter();
            }

            return ultimaFila;
        }

        // =====================================================================
        // ADAPTADOR DE TEMA CLARO / OSCURO PARA DATETIMEPICKER
        // =====================================================================
        private class DateTimePickerTemaHelper : NativeWindow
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

            public DateTimePickerTemaHelper(DateTimePicker dtp)
            {
                _dtp = dtp;
                if (_dtp.IsHandleCreated) AssignHandle(_dtp.Handle);
                _dtp.HandleCreated += (s, e) => AssignHandle(_dtp.Handle);
                _dtp.HandleDestroyed += (s, e) => ReleaseHandle();
                _dtp.DropDown += Dtp_DropDown;
                ActualizarColores();
            }

            public void ActualizarColores()
            {
                _dtp.CalendarMonthBackground = TemaManager.FondoSecundario;
                _dtp.CalendarForeColor = TemaManager.TextoPrincipal;
                _dtp.CalendarTitleBackColor = TemaManager.Acento;
                _dtp.CalendarTitleForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
                _dtp.CalendarTrailingForeColor = TemaManager.TextoSecundario;
                _dtp.Invalidate();
            }

            private void Dtp_DropDown(object sender, EventArgs e)
            {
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
                if (_dtp.Width <= 0 || _dtp.Height <= 0) return;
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
        }
    }
}