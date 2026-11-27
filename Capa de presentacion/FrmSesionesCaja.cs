using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Control_Gym.Capa_de_datos;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmSesionesCaja : FrmBaseCRUD
    {
        private readonly SesionesCajaRepositorio _sesionesRepo = new SesionesCajaRepositorio();
        private DataView _dvSesiones;
        private bool _criteriosInicializados = false;

        public FrmSesionesCaja()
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

            ConfigurarFiltros(mostrarEstado: false, mostrarFechas: true, nombreEntidadPlural: "sesiones de caja");

            if (!_criteriosInicializados)
            {
                AgregarCriterioFecha("Fecha de Apertura");
                AgregarCriterioFecha("Fecha de Cierre");
                _criteriosInicializados = true;
            }

            base.InicializarFormulario();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Mes);
        }

        protected override void OcultarColumnasID()
        {
            base.OcultarColumnasID();

            if (dgvGrilla.Columns.Contains("colIdSesion"))
            {
                dgvGrilla.Columns["colIdSesion"].Visible = true;
            }
        }

        protected override void LimpiarFiltros()
        {
            base.LimpiarFiltros();
        }

        protected override void CargarGrilla()
        {
            try
            {
                DataTable dt = _sesionesRepo.ObtenerTodos();
                if (dt != null)
                {
                    _dvSesiones = new DataView(dt);
                    dgvGrilla.DataSource = _dvSesiones;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar las sesiones:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (_dvSesiones == null) return;

            string busqueda = EscaparLikeRowFilter(txtBuscar.Text.Trim());
            string criterio = ObtenerCriterioFechaActual();

            List<string> filtros = new List<string>();

            if (!string.IsNullOrEmpty(busqueda))
            {
                filtros.Add($"(Perfil LIKE '%{busqueda}%' OR Observaciones LIKE '%{busqueda}%' OR CONVERT(id_sesion, 'System.String') LIKE '%{busqueda}%')");
            }

            filtros.Add("Estado IN ('ABIERTA', 'CERRADA')");

            if (FiltroFechaActivo && filtroFechaActual != TipoFiltroFecha.Todos && !string.IsNullOrEmpty(criterio))
            {
                string columna = criterio == "Fecha de Cierre" ? "Cierre" : "Apertura";
                string filtroFechas = ConstruirFiltroFechaSQL(columna);

                if (!string.IsNullOrEmpty(filtroFechas)) filtros.Add(filtroFechas);
                _dvSesiones.Sort = $"{columna} DESC";
            }
            else
            {
                _dvSesiones.Sort = "id_sesion DESC";
            }

            _dvSesiones.RowFilter = string.Join(" AND ", filtros);
        }

        private void DgvGrilla_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string nombreColumna = dgvGrilla.Columns[e.ColumnIndex].Name;

            if (nombreColumna == "colMontoInicial" || nombreColumna == "colMontoReal" || nombreColumna == "colTeorico")
            {
                if (e.Value == null || e.Value == DBNull.Value)
                {
                    e.Value = "En curso";
                    e.CellStyle.ForeColor = TemaManager.TextoSecundario;
                    e.FormattingApplied = true;
                    return;
                }
                MetodosReutilizables.FormatearColumnaDinero(dgvGrilla, e, nombreColumna, aplicarColor: false);
            }
            else if (nombreColumna == "colDiferencia")
            {
                if (e.Value == null || e.Value == DBNull.Value)
                {
                    e.Value = "En curso";
                    e.CellStyle.ForeColor = TemaManager.TextoSecundario;
                    e.FormattingApplied = true;
                    return;
                }
                MetodosReutilizables.FormatearColumnaDinero(dgvGrilla, e, nombreColumna, aplicarColor: true);
            }
        }
    }
}