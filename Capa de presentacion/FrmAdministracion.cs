using Control_Gym.Capa_de_presentacion;
using System;
using System.Windows.Forms;

namespace Control_Gym
{
    public partial class FrmAdministracion : Form
    {
        /* ===================================================== */
        /* 1) CONSTRUCTOR Y PRECARGA                             */
        /* ===================================================== */

        public FrmAdministracion()
        {
            InitializeComponent();
            pnlNavegacion.Tag = "Superficie";

            // Precarga en RAM de módulos hijos sin ejecutar consultas SQL al iniciar
            panelContenedor.SuspendLayout();
            panelContenedor.AgregarFormularioOculto(new FrmPerfiles());
            panelContenedor.AgregarFormularioOculto(new FrmTipoMembresia());
            panelContenedor.AgregarFormularioOculto(new FrmTipoProductos());
            panelContenedor.AgregarFormularioOculto(new FrmProductos());
            panelContenedor.AgregarFormularioOculto(new FrmExportarExcel());
            panelContenedor.ResumeLayout();
        }

        // 🌟 Inicializa o actualiza la pestaña activa al ingresar a Administración
        public void InicializarFormulario()
        {
            foreach (Control ctrl in panelContenedor.Controls)
            {
                if (ctrl is Form frmHijo && frmHijo.Visible)
                {
                    var metodoInicializar = frmHijo.GetType().GetMethod("InicializarFormulario");
                    metodoInicializar?.Invoke(frmHijo, null);
                    return;
                }
            }

            // Primera apertura del módulo Administración: activa y carga Empleados
            btnEmpleados_Click(btnEmpleados, EventArgs.Empty);
        }

        // 🌟 Propaga el tema local a todos los módulos hijos de Administración
        public void AplicarTemaLocal()
        {
            if (pnlNavegacion != null) pnlNavegacion.Tag = "Superficie";
            TemaManager.AplicarTemaGlobal(this);

            foreach (Control ctrl in panelContenedor.Controls)
            {
                if (ctrl is Form formHijo)
                {
                    TemaManager.AplicarTemaGlobal(formHijo);
                }
            }
        }

        /* ===================================================== */
        /* 2) NAVEGACIÓN Y EVENTOS DE PESTAÑAS                  */
        /* ===================================================== */

        private void NavegarA<T>(object sender, string nombreModulo, Action<T> alAbrir = null) where T : Form
        {
            panelContenedor.NavegarAFormularioCacheado<T>(
                sender as Button,
                alAbrir,
                btn => MetodosReutilizables.SeleccionarBotonMenu(pnlNavegacion, btn), // Usa el método centralizado
                nombreModulo
            );
        }

        private void btnEmpleados_Click(object sender, EventArgs e) =>
            NavegarA<FrmPerfiles>(sender, "Empleados", frm => frm.InicializarFormulario());

        private void btnTiposMembresia_Click(object sender, EventArgs e) =>
            NavegarA<FrmTipoMembresia>(sender, "Tipos de Membresía", frm => frm.InicializarFormulario());

        private void btnProductos_Click(object sender, EventArgs e) =>
            NavegarA<FrmProductos>(sender, "Productos", frm => frm.InicializarFormulario());

        private void btnExportarExcel_Click(object sender, EventArgs e) =>
            NavegarA<FrmExportarExcel>(sender, "Exportar a Excel", frm => frm.InicializarFormulario());
    }
}