using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Control_Gym.Capa_de_datos;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmMovimientosCaja : FrmBaseCRUD
    {
        private readonly MovimientoCajaRepositorio _movimientoRepo = new MovimientoCajaRepositorio();
        private DataView _dvMovimientos;
        private Font _fuenteNegritaGrilla;

        public FrmMovimientosCaja()
        {
            InitializeComponent();
            PuedeEspecial = false;
            PuedeNuevo = false;
            PuedeEditar = false;
            PuedeDesactivar = false;
        }

        public override void InicializarFormulario()
        {
            btnNuevo.Visible = false;
            btnEditar.Visible = false;
            btnDesactivar.Visible = false;

            dgvGrilla.AutoGenerateColumns = false;

            ConfigurarFiltros(mostrarEstado: false, mostrarFechas: true, nombreEntidadPlural: "movimientos");

            lblCriterioFecha.Text = "🔄 Tipo de Movimiento:";
            rbFecha1.Text = "📈 Ingresos";
            rbFecha2.Text = "📉 Gastos";
            rbFecha1.Visible = true;
            rbFecha2.Visible = true;
            tlpFiltroFecha.ColumnStyles[0].SizeType = SizeType.Percent;
            tlpFiltroFecha.ColumnStyles[0].Width = 50f;
            tlpFiltroFecha.ColumnStyles[1].SizeType = SizeType.Percent;
            tlpFiltroFecha.ColumnStyles[1].Width = 50f;
            CriterioFechaSeleccionado = 1;

            FiltroFechaPorDefecto = TipoFiltroFecha.Dia;

            base.InicializarFormulario();

            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Dia);
        }

        protected override void LimpiarFiltros()
        {
            base.LimpiarFiltros();
        }

        protected override void OcultarColumnasID()
        {
            base.OcultarColumnasID();

            if (dgvGrilla.Columns.Contains("colIdSesion"))
            {
                dgvGrilla.Columns["colIdSesion"].Visible = true;
            }
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = _movimientoRepo.ObtenerTodos();
                if (dt != null)
                {
                    _dvMovimientos = new DataView(dt);
                    dgvGrilla.DataSource = _dvMovimientos;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar movimientos:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscaparLikeRowFilter(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;

            return texto
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        protected override void FiltrarDatos()
        {
            if (_dvMovimientos == null) return;

            string busqueda = EscaparLikeRowFilter(txtBuscar.Text.Trim());

            List<string> filtros = new List<string>();

            if (!string.IsNullOrEmpty(busqueda))
            {
                filtros.Add($"(concepto LIKE '%{busqueda}%' OR medio_pago LIKE '%{busqueda}%' OR CONVERT(id_sesion, 'System.String') LIKE '%{busqueda}%')");
            }

            filtros.Add("estado = 1");
            filtros.Add(CriterioFechaSeleccionado == 1 ? "tipo = 'Ingreso'" : "tipo IN ('Gasto', 'Egreso')");

            string filtroFechaSQL = ConstruirFiltroFechaSQL("fecha");
            if (!string.IsNullOrEmpty(filtroFechaSQL))
            {
                filtros.Add(filtroFechaSQL);
            }

            _dvMovimientos.RowFilter = string.Join(" AND ", filtros);
        }

        private Font ObtenerFuenteNegrita()
        {
            if (_fuenteNegritaGrilla == null || _fuenteNegritaGrilla.FontFamily.Name != dgvGrilla.Font.FontFamily.Name || _fuenteNegritaGrilla.Size != dgvGrilla.Font.Size)
            {
                _fuenteNegritaGrilla?.Dispose();
                _fuenteNegritaGrilla = new Font(dgvGrilla.Font, FontStyle.Bold);
            }
            return _fuenteNegritaGrilla;
        }

        private void DgvGrilla_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string nombreColumna = dgvGrilla.Columns[e.ColumnIndex].Name;

            MetodosReutilizables.FormatearColumnaDinero(
                dgvGrilla, e, "colMonto",
                criterioEsEgreso: fila =>
                {
                    string tipo = fila.Cells["colTipo"].Value?.ToString();
                    return string.Equals(tipo, "Egreso", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(tipo, "Gasto", StringComparison.OrdinalIgnoreCase);
                }
            );

            if (nombreColumna.Equals("colTipo", StringComparison.OrdinalIgnoreCase) && e.Value != null)
            {
                string valor = e.Value.ToString();
                if (valor.Equals("Ingreso", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = TemaManager.EsModoOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
                    e.CellStyle.Font = ObtenerFuenteNegrita();
                }
                else if (valor.Equals("Egreso", StringComparison.OrdinalIgnoreCase) || valor.Equals("Gasto", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = TemaManager.EsModoOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed;
                    e.CellStyle.Font = ObtenerFuenteNegrita();
                }
            }
        }
    }
}