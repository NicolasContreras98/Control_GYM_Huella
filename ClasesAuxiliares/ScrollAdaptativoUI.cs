using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Control_Gym.ClasesAuxiliares
{
    public static class ScrollAdaptativoUI
    {
        private sealed class EstadoControl
        {
            public bool Reentrando;
        }

        private static readonly ConditionalWeakTable<Control, EstadoControl> _estados =
            new ConditionalWeakTable<Control, EstadoControl>();

        public static void Aplicar(Control raiz)
        {
            if (raiz == null || raiz.IsDisposed) return;

            Form frm = raiz as Form ?? raiz.FindForm();
            EvaluarRecursivo(raiz, frm);
        }

        private static void EvaluarRecursivo(Control ctrl, Form formRaiz)
        {
            if (ctrl == null || ctrl.IsDisposed) return;

            EstadoControl estado = _estados.GetOrCreateValue(ctrl);
            if (estado.Reentrando) return;

            estado.Reentrando = true;
            try
            {
                EngancharResizeUnaVez(ctrl, estado, formRaiz);
                AplicarReglaDeScroll(ctrl, formRaiz);
            }
            finally
            {
                estado.Reentrando = false;
            }

            foreach (Control hijo in ctrl.Controls)
            {
                EvaluarRecursivo(hijo, formRaiz);
            }
        }

        private static void EngancharResizeUnaVez(Control ctrl, EstadoControl estado, Form formRaiz)
        {
            if (ctrl.Tag is string tag && tag == "__ScrollHooked__") return;

            // Usamos un panel/flag auxiliar en ConditionalWeakTable para no pisar Tag del usuario
            ctrl.Resize -= Control_Resize;
            ctrl.Resize += Control_Resize;
        }

        private static void Control_Resize(object sender, EventArgs e)
        {
            if (!(sender is Control ctrl) || ctrl.IsDisposed) return;

            EstadoControl estado = _estados.GetOrCreateValue(ctrl);
            if (estado.Reentrando) return;

            estado.Reentrando = true;
            try
            {
                Form frm = ctrl as Form ?? ctrl.FindForm();
                AplicarReglaDeScroll(ctrl, frm);
            }
            finally
            {
                estado.Reentrando = false;
            }
        }

        private static void AplicarReglaDeScroll(Control ctrl, Form formRaiz)
        {
            if (ctrl is DataGridView || ctrl is TextBoxBase || ctrl is ComboBox || ctrl is ListControl)
                return;

            string nombre = ctrl.Name ?? string.Empty;
            bool esOverlay = nombre.StartsWith("pnlOverlay", StringComparison.OrdinalIgnoreCase);
            bool esModal = nombre.StartsWith("pnlModal", StringComparison.OrdinalIgnoreCase);

            if (esModal)
            {
                AjustarModalAlContenedor(ctrl);
                return;
            }

            if (!(ctrl is ScrollableControl sc)) return;

            // En TableLayoutPanel / FlowLayoutPanel no forzamos AutoScroll salvo desborde claro
            if (ctrl is TableLayoutPanel || ctrl is FlowLayoutPanel)
            {
                if (!esOverlay)
                    ActualizarAutoScrollConHisteresis(sc, margenExtra: 16);
                return;
            }

            if (ctrl is Form frm)
            {
                // Solo si es ventana independiente (no embebida dentro de un contenedor)
                if (frm.TopLevel)
                    ActualizarAutoScrollConHisteresis(sc, margenExtra: 12);
                else if (sc.AutoScroll && !HayDesbordeReal(sc, margenExtra: 24))
                    sc.AutoScroll = false;
                return;
            }

            if (ctrl is Panel || ctrl is GroupBox)
            {
                if (esOverlay)
                {
                    ActualizarAutoScrollConHisteresis(sc, margenExtra: 12);
                    return;
                }

                // En FrmBaseCRUD el sidebar ya tiene su propio scroll si hace falta;
                // solo activamos/mantenemos si hay desborde real.
                if (ctrl.HasChildren)
                {
                    ActualizarAutoScrollConHisteresis(sc, margenExtra: 18);
                }
            }
        }

        private static void ActualizarAutoScrollConHisteresis(ScrollableControl sc, int margenExtra)
        {
            bool hayDesborde = HayDesbordeReal(sc, margenExtra);

            if (hayDesborde)
            {
                if (!sc.AutoScroll) sc.AutoScroll = true;
            }
            else if (sc.AutoScroll)
            {
                // Evita parpadeo si al quitar la barra vuelve a entrar justo
                sc.AutoScroll = false;
                sc.PerformLayout();
                if (HayDesbordeReal(sc, margenExtra / 2))
                    sc.AutoScroll = true;
            }
        }

        private static bool HayDesbordeReal(ScrollableControl sc, int margenExtra = 16)
        {
            if (sc.ClientSize.Width <= 0 || sc.ClientSize.Height <= 0) return false;

            int maxRight = 0;
            int maxBottom = 0;

            foreach (Control c in sc.Controls)
            {
                if (!c.Visible || c.Dock == DockStyle.Fill) continue;
                if (c.Dock == DockStyle.Top || c.Dock == DockStyle.Bottom)
                {
                    maxBottom = Math.Max(maxBottom, c.Bottom + c.Margin.Bottom);
                    continue;
                }
                if (c.Dock == DockStyle.Left || c.Dock == DockStyle.Right)
                {
                    maxRight = Math.Max(maxRight, c.Right + c.Margin.Right);
                    continue;
                }

                maxRight = Math.Max(maxRight, c.Right + c.Margin.Right);
                maxBottom = Math.Max(maxBottom, c.Bottom + c.Margin.Bottom);
            }

            // Tolerancia para bordes, padding y redondeos de DPI en netbooks/Windows
            return maxRight > sc.ClientSize.Width + margenExtra
                || maxBottom > sc.ClientSize.Height + margenExtra;
        }

        private static void AjustarModalAlContenedor(Control modal)
        {
            Control padre = modal.Parent;
            if (padre == null || padre.ClientSize.Width <= 0 || padre.ClientSize.Height <= 0) return;

            int maxW = Math.Max(280, padre.ClientSize.Width - 24);
            int maxH = Math.Max(240, padre.ClientSize.Height - 24);

            if (modal is ScrollableControl scModal)
            {
                scModal.AutoScroll = true;
            }

            // Si el modal tiene MinimumSize mayor que el viewport chico, lo relajamos en runtime
            if (modal.MinimumSize.Width > maxW)
            {
                modal.MinimumSize = new Size(maxW, modal.MinimumSize.Height);
            }

            if (modal.Width > maxW || modal.Height > maxH)
            {
                modal.MaximumSize = new Size(maxW, maxH);
                modal.Size = new Size(Math.Min(modal.Width, maxW), Math.Min(modal.Height, maxH));
            }

            int x = Math.Max(12, (padre.ClientSize.Width - modal.Width) / 2);
            int y = Math.Max(12, (padre.ClientSize.Height - modal.Height) / 2);
            modal.Location = new Point(x, y);
        }
    }
}