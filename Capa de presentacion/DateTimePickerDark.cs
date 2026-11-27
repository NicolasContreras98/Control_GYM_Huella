using System;
using System.Drawing;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public class DateTimePickerDark : DateTimePicker
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_ERASEBKGND = 0x0014;

        public DateTimePickerDark()
        {
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            AplicarColoresTema();
        }

        public void AplicarColoresTema()
        {
            this.BackColor = TemaManager.FondoElemento;
            this.ForeColor = TemaManager.TextoPrincipal;
            this.CalendarMonthBackground = TemaManager.FondoElemento;
            this.CalendarForeColor = TemaManager.TextoPrincipal;
            this.CalendarTitleBackColor = TemaManager.Acento;
            this.CalendarTitleForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
            this.CalendarTrailingForeColor = TemaManager.TextoSecundario;
            this.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_ERASEBKGND)
            {
                using (Graphics g = Graphics.FromHdc(m.WParam))
                using (SolidBrush b = new SolidBrush(TemaManager.FondoElemento))
                {
                    g.FillRectangle(b, this.ClientRectangle);
                }
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);

            if (m.Msg == WM_PAINT)
            {
                using (Graphics g = Graphics.FromHwnd(this.Handle))
                {
                    Rectangle rectTotal = new Rectangle(0, 0, this.Width, this.Height);
                    int anchoBoton = 28;
                    Rectangle rectTexto = new Rectangle(1, 1, this.Width - anchoBoton - 2, this.Height - 2);
                    Rectangle rectBoton = new Rectangle(this.Width - anchoBoton, 1, anchoBoton - 1, this.Height - 2);

                    // Fondo principal
                    using (SolidBrush brushFondo = new SolidBrush(TemaManager.FondoElemento))
                        g.FillRectangle(brushFondo, rectTexto);

                    // Fondo del botón desplegable
                    using (SolidBrush brushBtn = new SolidBrush(TemaManager.FondoSecundario))
                        g.FillRectangle(brushBtn, rectBoton);

                    // Fecha formateada
                    TextRenderer.DrawText(
                        g,
                        this.Text,
                        this.Font,
                        new Rectangle(8, 1, rectTexto.Width - 8, rectTexto.Height),
                        TemaManager.TextoPrincipal,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine
                    );

                    // Flecha desplegable
                    Point centro = new Point(rectBoton.Left + rectBoton.Width / 2, rectBoton.Top + rectBoton.Height / 2);
                    Point[] flecha =
                    {
                        new Point(centro.X - 4, centro.Y - 2),
                        new Point(centro.X + 5, centro.Y - 2),
                        new Point(centro.X, centro.Y + 3)
                    };
                    using (SolidBrush brushFlecha = new SolidBrush(TemaManager.TextoPrincipal))
                        g.FillPolygon(brushFlecha, flecha);

                    // Borde exterior
                    Color colorBorde = this.Focused
                        ? TemaManager.Acento
                        : TemaManager.MezclarColores(TemaManager.FondoElemento, TemaManager.TextoSecundario, 0.35f);
                    using (Pen penBorde = new Pen(colorBorde, 1))
                        g.DrawRectangle(penBorde, 0, 0, this.Width - 1, this.Height - 1);
                }
            }
        }
    }
}