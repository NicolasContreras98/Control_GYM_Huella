using Control_Gym.ClasesAuxiliares;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmCaja : Form
    {
        /* ===================================================== */
        /* 1) CONSTRUCTOR Y PRECARGA                             */
        /* ===================================================== */

        public FrmCaja()
        {
            InitializeComponent();

            // Aseguramos que el panel de navegación superior tome el color de superficie
            if (pnlNavegacion != null) pnlNavegacion.Tag = "Superficie";

            // Precarga en RAM de módulos hijos sin ejecutar consultas SQL al iniciar
            panelContenedor.SuspendLayout();
            panelContenedor.AgregarFormularioOculto(new FrmTurnoActual());
            panelContenedor.AgregarFormularioOculto(new FrmSesionesCaja());
            panelContenedor.AgregarFormularioOculto(new FrmMovimientosCaja());
            panelContenedor.AgregarFormularioOculto(new FrmInformesCaja());
            panelContenedor.AgregarFormularioOculto(new FrmFinanzasMensuales());
            panelContenedor.ResumeLayout();
        }

        // 🌟 Propaga el tema local a todos los módulos hijos cacheados de Caja
        public void AplicarTemaLocal()
        {
            if (pnlNavegacion != null) pnlNavegacion.Tag = "Superficie";
            TemaManager.AplicarTemaGlobal(this);

            foreach (Control ctrl in panelContenedor.Controls)
            {
                if (ctrl is Form formHijo)
                {
                    TemaManager.AplicarTemaGlobal(formHijo);
                    if (formHijo is FrmTurnoActual turno) turno.AplicarTemaLocal();
                    if (formHijo is FrmInformesCaja informes) informes.AplicarTemaLocal();
                    if (formHijo is FrmFinanzasMensuales finanzas) finanzas.AplicarTemaLocal();
                }
            }

            CompatibilidadUI.SanitizarControlesRecursivo(pnlNavegacion);
        }

        /* ===================================================== */
        /* 2) NAVEGACIÓN Y EVENTOS DE PESTAÑAS                  */
        /* ===================================================== */

        private void NavegarA<T>(object sender, string nombreModulo, Action<T> alAbrir = null) where T : Form
        {
            panelContenedor.NavegarAFormularioCacheado<T>(
                sender as Button,
                alAbrir,
                btn =>
                {
                    MetodosReutilizables.SeleccionarBotonMenu(pnlNavegacion, btn);
                    CompatibilidadUI.SanitizarControlesRecursivo(pnlNavegacion);
                },
                nombreModulo
            );

            Form formActivo = panelContenedor.Controls.OfType<Form>().FirstOrDefault(f => f.Visible);
            CompatibilidadUI.SanitizarControlesRecursivo(formActivo ?? (Control)panelContenedor);
        }

        private void btnTurnoActual_Click(object sender, EventArgs e) =>
            NavegarA<FrmTurnoActual>(sender, "Turno Actual", frm => frm.InicializarFormulario());

        private void btnSesiones_Click(object sender, EventArgs e) =>
            NavegarA<FrmSesionesCaja>(sender, "Sesiones de Caja", frm => frm.InicializarFormulario());

        private void btnMovimientos_Click(object sender, EventArgs e) =>
            NavegarA<FrmMovimientosCaja>(sender, "Movimientos de Caja", frm => frm.InicializarFormulario());

        private void btnInformes_Click(object sender, EventArgs e) =>
            NavegarA<FrmInformesCaja>(sender, "Informes Estadísticos", frm => frm.InicializarFormulario());

        private void btnFinanzasMensuales_Click(object sender, EventArgs e) =>
            NavegarA<FrmFinanzasMensuales>(sender, "Ingresos y Gastos Mensuales", frm => frm.InicializarFormulario());

        /* ===================================================== */
        /* 3) MÉTODOS PÚBLICOS DE ACTUALIZACIÓN                  */
        /* ===================================================== */

        // 🌟 Este método es llamado desde el FrmContenedor principal
        public void ActualizarSubModuloActivo()
        {
            foreach (Control ctrl in panelContenedor.Controls)
            {
                if (ctrl is Form frmHijo && frmHijo.Visible)
                {
                    // Buscamos dinámicamente el método InicializarFormulario y lo ejecutamos
                    var metodoInicializar = frmHijo.GetType().GetMethod("InicializarFormulario");
                    if (metodoInicializar != null)
                    {
                        metodoInicializar.Invoke(frmHijo, null);
                    }
                    return; // Como solo un formulario está visible a la vez, detenemos el ciclo
                }
            }

            // Primera apertura del módulo Caja: activa y carga Turno Actual
            btnTurnoActual_Click(btnTurnoActual, EventArgs.Empty);
        }
    }
}