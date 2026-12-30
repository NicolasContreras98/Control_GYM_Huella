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

        public static void MostrarPanelConOverlay(Control origen, Panel panelModal, Control controlFocoInicial = null, double opacidad = 0.95, bool usarTamanoPreferido = true)
        {
            if (panelModal == null) return;

            Control padreOriginal = panelModal.Parent;
            Point ubicacionOriginal = panelModal.Location;
            Size tamanoOriginal = panelModal.Size;
            DockStyle dockOriginal = panelModal.Dock;
            bool autoScrollOriginal = panelModal.AutoScroll;

            Form overlay = CrearOverlay(origen, opacidad);
            int anchoRequerido = usarTamanoPreferido
                ? Math.Max(panelModal.Width, panelModal.PreferredSize.Width)
                : panelModal.Width;
            int altoRequerido = usarTamanoPreferido
                ? Math.Max(panelModal.Height, panelModal.PreferredSize.Height)
                : panelModal.Height;

            int margen = 24;
            int anchoHost = Math.Min(panelModal.Width, Math.Max(420, overlay.Width - margen));
            int altoHost = Math.Min(panelModal.Height, Math.Max(380, overlay.Height - margen));

            using (var hostModal = new Form())
            {
                hostModal.AutoScaleMode = AutoScaleMode.None;
                hostModal.FormBorderStyle = FormBorderStyle.None;
                hostModal.ShowInTaskbar = false;
                hostModal.StartPosition = FormStartPosition.Manual;
                hostModal.ClientSize = new Size(anchoHost, altoHost);
                hostModal.BackColor = panelModal.BackColor;
                hostModal.KeyPreview = true;
                hostModal.AutoScroll = (anchoRequerido > anchoHost) || (altoRequerido > altoHost);
                hostModal.Location = new Point(
                    overlay.Left + Math.Max(0, (overlay.Width - anchoHost) / 2),
                    overlay.Top + Math.Max(0, (overlay.Height - altoHost) / 2)
                );

                hostModal.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Escape)
                    {
                        e.Handled = true;
                        hostModal.Close();
                    }
                };

                panelModal.AutoScroll = false;
                panelModal.Dock = DockStyle.Fill;
                panelModal.Visible = true;
                panelModal.Enabled = true;
                hostModal.Controls.Add(panelModal);

                hostModal.Shown += (s, e) =>
                {
                    // Por si el tema u otro ayudante reactivó el scroll del panel al acoplarlo.
                    panelModal.AutoScrollMinSize = Size.Empty;
                    panelModal.AutoScroll = false;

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
                    panelModal.AutoScroll = autoScrollOriginal;
                    panelModal.Size = tamanoOriginal;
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