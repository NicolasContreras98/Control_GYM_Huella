using System;
using System.Drawing;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public static class OverlayHelper
    {
        public static Form ObtenerVentanaPadre(Control origen)
        {
            if (origen == null) return null;

            if (origen.TopLevelControl is Form topForm && topForm.TopLevel)
                return topForm;

            Form actual = origen as Form ?? origen.FindForm();
            while (actual != null && !actual.TopLevel)
            {
                Control padre = actual.Parent;
                if (padre == null) break;
                actual = padre as Form ?? padre.FindForm();
            }

            return actual;
        }

        public static Form CrearOverlay(Control origen, double opacidad = 0.95)
        {
            Form ventanaPadre = ObtenerVentanaPadre(origen);
            bool padreValido = ventanaPadre != null && !ventanaPadre.IsDisposed && !ventanaPadre.Disposing;

            Rectangle areaVentana = padreValido
                ? ventanaPadre.RectangleToScreen(ventanaPadre.ClientRectangle)
                : Screen.PrimaryScreen.Bounds;

            if (areaVentana.Width <= 0 || areaVentana.Height <= 0)
            {
                areaVentana = padreValido ? ventanaPadre.Bounds : Screen.PrimaryScreen.Bounds;
            }

            var overlay = new Form
            {
                AutoScaleMode = AutoScaleMode.None,
                FormBorderStyle = FormBorderStyle.None,
                Opacity = opacidad,
                BackColor = Color.Black,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = areaVentana,
                TopMost = !padreValido
            };

            if (padreValido)
            {
                overlay.Owner = ventanaPadre;
            }

            overlay.Show();
            overlay.Bounds = areaVentana;
            return overlay;
        }

        public static void CerrarOverlay(Form overlay, Control origen = null)
        {
            Form ventanaPadre = ObtenerVentanaPadre(origen) ?? overlay?.Owner;

            if (overlay != null && !overlay.IsDisposed)
            {
                overlay.Owner = null;
                overlay.Close();
                overlay.Dispose();
            }

            if (ventanaPadre != null && !ventanaPadre.IsDisposed && !ventanaPadre.Disposing)
            {
                ventanaPadre.Activate();
            }
        }

        public static DialogResult MostrarDialogoConOverlay(Control origen, Form modal, double opacidad = 0.95)
        {
            if (modal == null) return DialogResult.None;

            Form overlay = CrearOverlay(origen, opacidad);
            try
            {
                if (modal.StartPosition == FormStartPosition.CenterParent)
                {
                    modal.StartPosition = FormStartPosition.Manual;
                    modal.Location = new Point(
                        overlay.Left + Math.Max(0, (overlay.Width - modal.Width) / 2),
                        overlay.Top + Math.Max(0, (overlay.Height - modal.Height) / 2)
                    );
                }

                return modal.ShowDialog(overlay);
            }
            finally
            {
                CerrarOverlay(overlay, origen);
            }
        }

        public static void MostrarPanelConOverlay(Control origen, Panel panelModal, Control controlFocoInicial = null, double opacidad = 0.95)
        {
            if (panelModal == null) return;

            Control padreOriginal = panelModal.Parent;
            Point ubicacionOriginal = panelModal.Location;
            DockStyle dockOriginal = panelModal.Dock;

            Form overlay = CrearOverlay(origen, opacidad);
            using (var hostModal = new Form())
            {
                hostModal.AutoScaleMode = AutoScaleMode.None;
                hostModal.FormBorderStyle = FormBorderStyle.None;
                hostModal.ShowInTaskbar = false;
                hostModal.StartPosition = FormStartPosition.Manual;
                hostModal.ClientSize = panelModal.Size;
                hostModal.BackColor = panelModal.BackColor;
                hostModal.KeyPreview = true;
                hostModal.Location = new Point(
                    overlay.Left + Math.Max(0, (overlay.Width - panelModal.Width) / 2),
                    overlay.Top + Math.Max(0, (overlay.Height - panelModal.Height) / 2)
                );

                hostModal.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        e.Handled = true;
                        hostModal.Close();
                    }
                };

                panelModal.Dock = DockStyle.Fill;
                panelModal.Visible = true;
                panelModal.Enabled = true;
                hostModal.Controls.Add(panelModal);

                hostModal.Shown += (s, e) =>
                {
                    if (controlFocoInicial != null && controlFocoInicial.CanFocus)
                        controlFocoInicial.Focus();
                };

                try
                {
                    hostModal.ShowDialog(overlay);
                }
                finally
                {
                    hostModal.Controls.Remove(panelModal);
                    panelModal.Visible = false;
                    panelModal.Dock = dockOriginal;
                    panelModal.Location = ubicacionOriginal;
                    if (padreOriginal != null && !padreOriginal.IsDisposed)
                    {
                        padreOriginal.Controls.Add(panelModal);
                    }
                    CerrarOverlay(overlay, origen);
                }
            }
        }
    }
}