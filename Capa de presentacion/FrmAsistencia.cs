using System;
using System.Data;
using System.Windows.Forms;
using Control_Gym.Capa_de_datos;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAsistencia : FrmBaseCRUD
    {
        private readonly AsistenciaRepositorio asisRepositorio = new AsistenciaRepositorio();

        public FrmAsistencia()
        {
            InitializeComponent();

            // 🌟 1. Bloqueo total de botones CRUD (incluyendo el botón Especial)
            PuedeNuevo = false;
            PuedeEditar = false;
            PuedeDesactivar = false;
            PuedeEspecial = false;
        }

        public override void InicializarFormulario()
        {
            PuedeVer = SesionUsuario.TienePermiso("Asistencia", "Ver");
            PuedeNuevo = false;
            PuedeEditar = false;
            PuedeDesactivar = false;
            PuedeEspecial = false;

            ConfigurarFiltros(mostrarEstado: false, mostrarFechas: true, nombreEntidadPlural: "asistencias");

            lblCriterioFecha.Visible = false;
            tlpFiltroFecha.Visible = false;

            AplicarPermisoFiltros(SesionUsuario.TienePermiso("Asistencia", "Filtro"));

            FiltroFechaPorDefecto = TipoFiltroFecha.Dia;

            // 🌟 DATOS DINÁMICOS: Evitamos que se creen columnas basura, usaremos las estáticas del Designer
            dgvGrilla.AutoGenerateColumns = false;

            base.InicializarFormulario();

            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Dia);
        }

        protected override void CargarGrilla()
        {
            if (!PuedeVer) return;

            try
            {
                DateTime fecha = dtpFiltroMes.Value;
                string modoFiltro;

                switch (filtroFechaActual)
                {
                    case TipoFiltroFecha.Mes:
                        modoFiltro = "Mes";
                        break;
                    case TipoFiltroFecha.Anio:
                        modoFiltro = "Anio";
                        break;
                    case TipoFiltroFecha.Todos:
                        modoFiltro = "Todos";
                        break;
                    default:
                        modoFiltro = "Dia";
                        break;
                }

                DataTable dt = asisRepositorio.ObtenerAsistencias(fecha, modoFiltro, txtBuscar.Text.Trim());
                dgvGrilla.DataSource = dt;

                TemaManager.AplicarTemaDataGridView(dgvGrilla);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar las asistencias:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🌟 2. Eliminar el espacio en blanco sobrescribiendo el layout del padre
        public override void ReordenarLayoutFiltros()
        {
            base.ReordenarLayoutFiltros();

            if (tlpFiltrosTop != null && tlpFiltrosTop.RowStyles.Count >= 6)
            {
                tlpFiltrosTop.RowStyles[4].Height = 0; // Fila del Label de Criterio
                tlpFiltrosTop.RowStyles[5].Height = 0; // Fila de los Botones de Criterio
            }

            if (tlpSidebarFiltros != null && tlpSidebarFiltros.RowStyles.Count > 1)
            {
                tlpSidebarFiltros.RowStyles[1].Height = 88f;
            }
        }

        protected override void LimpiarFiltros()
        {
            base.LimpiarFiltros();
        }

        protected override void FiltrarDatos() => CargarGrilla();

        // ==========================================
        // MÉTODOS CRUD ANULADOS (Solo Lectura)
        // ==========================================
        protected override bool CargarDatosDeFilaSeleccionada() => false;
        protected override void GuardarNueva() => throw new InvalidOperationException("Las asistencias no se registran manualmente.");
        protected override void GuardarEdicion() => throw new InvalidOperationException("Las asistencias no se editan.");
        protected override void DesactivarSeleccionado() => throw new InvalidOperationException("Las asistencias no se desactivan.");
    }
}