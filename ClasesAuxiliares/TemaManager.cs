using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Control_Gym
{
    public partial class TemaManager
    {
        public static Color FondoPrincipal { get; private set; }
        public static Color FondoSecundario { get; private set; }
        public static Color FondoElemento { get; private set; }
        public static Color TextoPrincipal { get; private set; }
        public static Color TextoSecundario { get; private set; }
        public static Color Acento { get; private set; }
        public static Color AcentoHover { get; private set; }
        public static Color ColorActivoFiltros => Acento;
        public static bool EsModoOscuro;
        private static readonly ConditionalWeakTable<DateTimePicker, DateTimePickerTemaHook> _dtpHooks =
            new ConditionalWeakTable<DateTimePicker, DateTimePickerTemaHook>();

        public enum EstadoValidacionCampo
        {
            Neutro,
            Invalido,
            Valido
        }

        static TemaManager()
        {
            CargarTema();
        }

        public static void CargarTema()
        {
            EsModoOscuro = Properties.Settings.Default.ModoOscuro;

            if (EsModoOscuro)
            {
                FondoPrincipal = ColorTranslator.FromHtml("#121212");
                FondoSecundario = ColorTranslator.FromHtml("#1E1E1E");
                FondoElemento = ColorTranslator.FromHtml("#2D2D2D");

                TextoPrincipal = ColorTranslator.FromHtml("#FFFFFF");
                TextoSecundario = ColorTranslator.FromHtml("#A0A0A0");
            }
            else
            {
                FondoPrincipal = ColorTranslator.FromHtml("#F3F3F3");
                FondoSecundario = ColorTranslator.FromHtml("#E5E5E5");
                FondoElemento = ColorTranslator.FromHtml("#FFFFFF");

                TextoPrincipal = ColorTranslator.FromHtml("#1E1E1E");
                TextoSecundario = ColorTranslator.FromHtml("#616161");
            }

            Acento = ObtenerColor(Properties.Settings.Default.ColorEnfasis, ColorTranslator.FromHtml("#0D6EFD"));
            AcentoHover = AclararColor(Acento, 0.15f);
        }

        public static string ColorAString(Color color) => color.IsNamedColor ? color.Name : ColorTranslator.ToHtml(color);

        private static Color ObtenerColor(string nombreColor, Color porDefecto)
        {
            if (string.IsNullOrWhiteSpace(nombreColor)) return porDefecto;
            try { Color c = ColorTranslator.FromHtml(nombreColor); return c.IsEmpty ? porDefecto : c; }
            catch { return porDefecto; }
        }

        public static Color MezclarColores(Color fondo, Color frente, float opacidad)
        {
            int r = (int)(frente.R * opacidad + fondo.R * (1 - opacidad));
            int g = (int)(frente.G * opacidad + fondo.G * (1 - opacidad));
            int b = (int)(frente.B * opacidad + fondo.B * (1 - opacidad));
            return Color.FromArgb(Math.Max(0, Math.Min(255, r)), Math.Max(0, Math.Min(255, g)), Math.Max(0, Math.Min(255, b)));
        }

        public static Color OscurecerColor(Color color, float factor = 0.15f) => MezclarColores(color, Color.Black, factor);
        public static Color AclararColor(Color color, float factor = 0.2f) => MezclarColores(color, Color.White, factor);

        public static Color ColorTextoContraste(Color colorFondo)
        {
            // Siempre blanco sobre colores de énfasis y botones activos
            return Color.White;
        }

        public static Font ObtenerFuente(string estilo = "Regular", float ajusteAdicional = 0f)
        {
            string familia = string.IsNullOrWhiteSpace(Properties.Settings.Default.FuenteBase) ? "Segoe UI" : Properties.Settings.Default.FuenteBase;
            string tam = Properties.Settings.Default.TamanioFuente;
            float baseSize = tam == "Muy Pequeño" ? 8.5f : tam == "Pequeño" ? 9f : tam == "Grande" ? 11f : tam == "Muy Grande" ? 12f : 10f;
            return new Font(familia, baseSize + ajusteAdicional, estilo == "Bold" ? FontStyle.Bold : FontStyle.Regular);
        }

        public static void AplicarTemaDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            // 🌟 1. CLAVE: Desactiva el azul nativo de Windows en las cabeceras
            dgv.EnableHeadersVisualStyles = false;

            // 🌟 2. Fuentes
            dgv.Font = ObtenerFuente();
            dgv.DefaultCellStyle.Font = ObtenerFuente();
            dgv.ColumnHeadersDefaultCellStyle.Font = ObtenerFuente("Bold", 0.5f);

            // 🌟 3. Colores de fondo generales
            dgv.BackgroundColor = FondoSecundario;
            dgv.GridColor = FondoPrincipal;

            // 🌟 4. Colores de celdas normales
            dgv.DefaultCellStyle.BackColor = FondoSecundario;
            dgv.DefaultCellStyle.ForeColor = TextoPrincipal;

            // 🌟 5. Colores de las cabeceras
            dgv.ColumnHeadersDefaultCellStyle.BackColor = FondoSecundario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoPrincipal;
            // Quitamos el azul de selección al hacer clic en la cabecera
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = FondoSecundario;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextoPrincipal;

            // 🌟 6. Colores de la columna lateral izquierda (RowHeaders)
            dgv.RowHeadersDefaultCellStyle.BackColor = FondoSecundario;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = FondoSecundario;

            // 🌟 7. FIX CLAVE: Colores al SELECCIONAR una fila/celda (Reemplaza el Azul por tu Color Acento)
            dgv.DefaultCellStyle.SelectionBackColor = Acento;
            dgv.DefaultCellStyle.SelectionForeColor = ColorTextoContraste(Acento);
        }

        public static void ActualizarTodoElSistema()
        {
            CargarTema();
            foreach (Form frm in Application.OpenForms)
            {
                AplicarTemaGlobal(frm);
                if (frm is FrmContenedor contenedor) contenedor.AplicarTema();
            }
        }

        public static void AplicarTemaGlobal(Control contenedor)
        {
            Form formPadre = contenedor.FindForm();
            bool esContenedor = formPadre is FrmContenedor;

            if (contenedor is FrmContenedor frmContenedor) frmContenedor.BackColor = FondoSecundario;
            else if (contenedor is Form frm) frm.BackColor = FondoPrincipal;

            if (contenedor is Panel || contenedor is TableLayoutPanel || contenedor is FlowLayoutPanel || contenedor is GroupBox)
            {
                string name = contenedor.Name ?? "";
                string tag = contenedor.Tag?.ToString() ?? "";

                if (name == "pnlOverlay" || tag == "FondoPrincipal")
                {
                    contenedor.BackColor = FondoPrincipal;
                }
                else if (tag == "FondoSecundario" || name == "gbFiltroActivo" || name == "pnlTituloModulo" || name == "flpBotonesCRUD" || name == "pnlSidebarFiltros" || name == "pnlGrilla" ||
                         name == "pnlFormulario" || name == "pnlModalHeader" || name == "pnlModalContenido" || name == "pnlModalFooter")
                {
                    contenedor.BackColor = FondoSecundario;
                }
                else if (tag == "FondoElemento" || name == "pnlTituloFiltros" || name == "pnlFiltrosTop" || name == "pnlContenedorCalendario" || name == "pnlFiltrosBottom")
                {
                    contenedor.BackColor = FondoElemento;
                }
                else if (tag == "Transparente" || contenedor is TableLayoutPanel || contenedor is FlowLayoutPanel)
                {
                    contenedor.BackColor = Color.Transparent;
                }
                else if (esContenedor)
                {
                    contenedor.BackColor = FondoSecundario;
                }
                else
                {
                    contenedor.BackColor = FondoElemento;
                }
            }

            foreach (Control c in contenedor.Controls)
            {
                if (c is Panel || c is TableLayoutPanel || c is FlowLayoutPanel)
                {
                    AplicarTemaGlobal(c); continue;
                }

                if (c is Button btn)
                {
                    AplicarTemaAControl(btn);
                }
                else if (c is TextBox || c is MaskedTextBox || c is NumericUpDown || c is ComboBox)
                {
                    c.BackColor = FondoElemento;
                    c.ForeColor = TextoPrincipal;

                    if (c is TextBoxBase txt) txt.BorderStyle = BorderStyle.FixedSingle;
                    if (c is ComboBox cbo) cbo.FlatStyle = FlatStyle.Flat;

                    if (c.Name == "txtDni")
                    {
                        c.Font = new Font(ObtenerFuente().FontFamily, c.Font.Size, c.Font.Style);
                    }
                    else
                    {
                        c.Font = ObtenerFuente("Regular", 0f);
                    }
                }
                else if (c is CheckBox chk)
                {
                    chk.ForeColor = TextoPrincipal;
                    chk.BackColor = Color.Transparent;
                }
                else if (c is DateTimePicker dtp)
                {
                    AplicarTemaDateTimePicker(dtp);
                }
                else if (c is CheckedListBox clb)
                {
                    clb.BackColor = FondoElemento;
                    clb.ForeColor = TextoPrincipal;
                    clb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is Label lbl)
                {
                    string tag = lbl.Tag?.ToString() ?? "";
                    if (tag == "TituloModulo") lbl.Font = ObtenerFuente("Bold", 4f);
                    else if (tag == "TituloModal") lbl.Font = ObtenerFuente("Bold", 2f);
                    else if (lbl.Font.Style == FontStyle.Bold)
                    {
                        lbl.Font = new Font(ObtenerFuente().FontFamily, lbl.Font.Size, FontStyle.Bold);
                    }
                    else
                    {
                        lbl.Font = ObtenerFuente();
                    }

                    if (lbl.Name == "lblMesText" || lbl.Name == "lblAnioText")
                    {
                        lbl.MouseEnter -= ElementoInteractivo_MouseEnter;
                        lbl.MouseLeave -= BotonGlobal_MouseLeave;
                        lbl.MouseEnter += ElementoInteractivo_MouseEnter;
                        lbl.MouseLeave += BotonGlobal_MouseLeave;
                    }
                    else if (tag == "FondoElemento" || lbl.Name.StartsWith("lblDia"))
                    {
                        lbl.BackColor = FondoElemento;
                        lbl.ForeColor = TextoPrincipal;
                        lbl.BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        lbl.ForeColor = (tag == "TextoSecundario") ? TextoSecundario : TextoPrincipal;

                        if (tag == "FondoSecundario") lbl.BackColor = FondoSecundario;
                        else if (lbl.BackColor != Acento && tag != "Exito" && tag != "Primario" && tag != "Peligro")
                            lbl.BackColor = Color.Transparent;
                    }
                }
                else if (c is GroupBox gb)
                {
                    gb.ForeColor = TextoPrincipal;
                    AplicarTemaGlobal(gb);
                }
                else if (c is DataGridView dgv)
                {
                    AplicarTemaDataGridView(dgv);
                }
                else if (c.HasChildren)
                {
                    AplicarTemaGlobal(c);
                }
            }

            if (contenedor is Capa_de_presentacion.FrmBaseCRUD crud)
            {
                crud.RefrescarTemaCRUD();
            }
        }

        private static void ObtenerColoresBoton(Button btn, out Color baseBack, out Color baseFore)
        {
            string tag = btn.Tag?.ToString() ?? "";

            if (btn.Name == "btnEditar" || tag == "Editar" || btn.Name == "btnGuardarModal" || tag == "Primario")
            { baseBack = ColorTranslator.FromHtml("#2563EB"); baseFore = Color.White; }
            else if (tag == "Renovar")
            { baseBack = ColorTranslator.FromHtml("#7C3AED"); baseFore = Color.White; }
            else if (tag == "AdministrarExtra")
            { baseBack = ColorTranslator.FromHtml("#0F766E"); baseFore = Color.White; }
            else if (btn.Name == "btnLimpiarFiltros" || tag == "Limpiar" || tag == "Desactivar")
            { baseBack = EsModoOscuro ? ColorTranslator.FromHtml("#475569") : ColorTranslator.FromHtml("#64748B"); baseFore = Color.White; }
            else if (btn.Name == "btnCancelarModal" || tag == "Cancelar" || tag == "Secundario")
            { baseBack = EsModoOscuro ? ColorTranslator.FromHtml("#4B5563") : ColorTranslator.FromHtml("#6B7280"); baseFore = Color.White; }
            else if (tag == "Exito")
            { baseBack = ColorTranslator.FromHtml("#10B981"); baseFore = Color.White; }
            else if (tag == "Peligro")
            { baseBack = ColorTranslator.FromHtml("#EF4444"); baseFore = Color.White; }
            else if (tag == "Activar")
            { baseBack = ColorTranslator.FromHtml("#F59E0B"); baseFore = Color.White; }
            else if (tag == "Enfasis" || tag == "NavegacionActiva" || tag == "FiltroTopSeleccionado")
            { baseBack = Acento; baseFore = ColorTextoContraste(Acento); }
            else if (tag == "Navegacion" || btn.Name.StartsWith("btnMes") || btn.Name.StartsWith("btnAnio"))
            { baseBack = Color.Transparent; baseFore = TextoPrincipal; }
            else if (tag == "FiltroTop" || btn.Name == "btnFiltroHoy")
            { baseBack = FondoSecundario; baseFore = TextoPrincipal; }
            else
            { baseBack = FondoElemento; baseFore = TextoPrincipal; }
        }

        // Extraemos la lógica de un solo control para poder llamarla desde MetodosReutilizables
        public static void AplicarTemaAControl(Control c)
        {
            if (!(c is Button btn)) return;

            btn.Font = ObtenerFuente("Bold", 1f);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;

            ObtenerColoresBoton(btn, out Color baseBack, out Color baseFore);

            if (baseBack == FondoElemento && string.IsNullOrEmpty(btn.Tag?.ToString()))
            {
                btn.FlatAppearance.BorderColor = FondoSecundario;
                btn.FlatAppearance.BorderSize = 1;
            }
            else
            {
                btn.FlatAppearance.BorderSize = 0;
            }

            btn.BackColor = baseBack;
            btn.ForeColor = baseFore;
            btn.FlatAppearance.MouseOverBackColor = AcentoHover;
            btn.FlatAppearance.MouseDownBackColor = OscurecerColor(AcentoHover, 0.1f);

            btn.MouseEnter -= ElementoInteractivo_MouseEnter;
            btn.MouseLeave -= BotonGlobal_MouseLeave;
            btn.MouseEnter += ElementoInteractivo_MouseEnter;
            btn.MouseLeave += BotonGlobal_MouseLeave;
        }

        public static void AplicarEstadoValidacionControl(Control ctrl, EstadoValidacionCampo estado)
        {
            if (ctrl == null) return;

            switch (estado)
            {
                case EstadoValidacionCampo.Invalido:
                    ctrl.BackColor = EsModoOscuro
                        ? ColorTranslator.FromHtml("#4C1D1D") // Rojo oscuro legible en Dark Mode
                        : ColorTranslator.FromHtml("#FEE2E2"); // Rojo pastel suave en Light Mode
                    ctrl.ForeColor = TextoPrincipal;
                    break;

                case EstadoValidacionCampo.Valido:
                    ctrl.BackColor = EsModoOscuro
                        ? ColorTranslator.FromHtml("#143D28") // Verde bosque oscuro en Dark Mode
                        : ColorTranslator.FromHtml("#DCFCE7"); // Verde menta suave en Light Mode
                    ctrl.ForeColor = TextoPrincipal;
                    break;

                case EstadoValidacionCampo.Neutro:
                default:
                    ctrl.BackColor = FondoElemento;
                    ctrl.ForeColor = TextoPrincipal;
                    break;
            }
        }

        public static void ElementoInteractivo_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.ForeColor = Color.White;
            }
            else if (sender is Label lbl && (lbl.Name == "lblMesText" || lbl.Name == "lblAnioText"))
            {
                // 🔥 Solución Labels: Comparamos el valor numérico (ARGB) exacto.
                // Si el label NO es el seleccionado (su color no es el Acento), le damos el Hover.
                if (lbl.BackColor.ToArgb() != Acento.ToArgb())
                {
                    lbl.BackColor = AcentoHover;
                    lbl.ForeColor = Color.White;
                }
            }
        }

        public static void BotonGlobal_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                ObtenerColoresBoton(btn, out _, out Color baseFore);
                btn.ForeColor = baseFore;
            }
            else if (sender is Label lbl && (lbl.Name == "lblMesText" || lbl.Name == "lblAnioText"))
            {
                if (lbl.BackColor.ToArgb() != Acento.ToArgb())
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = TextoPrincipal;
                }
            }
        }

        public static void AplicarTemaDateTimePicker(DateTimePicker dtp)
        {
            if (dtp == null) return;

            DateTimePickerTemaHook hook = _dtpHooks.GetValue(dtp, ctrl => new DateTimePickerTemaHook(ctrl));
            hook.ActualizarTema();
        }

        private sealed class DateTimePickerTemaHook : NativeWindow
        {
            private const int WM_PAINT = 0x000F;
            private const int WM_ERASEBKGND = 0x0014;
            private const int WM_SETFOCUS = 0x0007;
            private const int WM_KILLFOCUS = 0x0008;
            private const int DTM_GETMONTHCAL = 0x1008;

            [StructLayout(LayoutKind.Sequential)]
            private struct RECT { public int Left, Top, Right, Bottom; }

            [StructLayout(LayoutKind.Sequential)]
            private struct PAINTSTRUCT
            {
                public IntPtr hdc;
                public bool fErase;
                public RECT rcPaint;
                public bool fRestore;
                public bool fIncUpdate;
                [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
                public byte[] rgbReserved;
            }

            [DllImport("uxtheme.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
            private static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

            [DllImport("user32.dll")]
            private static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

            [DllImport("user32.dll")]
            private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

            private readonly DateTimePicker _dtp;
            private bool _mouseEncima;

            public DateTimePickerTemaHook(DateTimePicker dtp)
            {
                _dtp = dtp;

                // 1. Cuando el control se muestra por primera vez y Windows crea su Handle
                _dtp.HandleCreated += (s, e) =>
                {
                    AssignHandle(_dtp.Handle);
                    ActualizarTema();
                };

                _dtp.HandleDestroyed += (s, e) => ReleaseHandle();

                // 2. Justo antes de desplegar el calendario emergente
                _dtp.DropDown += (s, e) =>
                {
                    SincronizarPropiedades();
                    if (_dtp.IsHandleCreated)
                    {
                        IntPtr hCal = SendMessage(_dtp.Handle, DTM_GETMONTHCAL, IntPtr.Zero, IntPtr.Zero);
                        if (hCal != IntPtr.Zero) SetWindowTheme(hCal, "", "");
                    }
                };

                _dtp.MouseEnter += (s, e) => { _mouseEncima = true; _dtp.Invalidate(); };
                _dtp.MouseLeave += (s, e) => { _mouseEncima = false; _dtp.Invalidate(); };

                // 3. Si el Handle ya existía al enganchar el hook
                if (_dtp.IsHandleCreated)
                {
                    AssignHandle(_dtp.Handle);
                    ActualizarTema();
                }
            }

            // Único lugar donde se definen colores y fuente del DateTimePicker (DRY)
            private void SincronizarPropiedades()
            {
                _dtp.Font = ObtenerFuente("Regular", 0f);
                _dtp.BackColor = FondoElemento;
                _dtp.ForeColor = TextoPrincipal;
                _dtp.CalendarMonthBackground = FondoElemento;
                _dtp.CalendarForeColor = TextoPrincipal;
                _dtp.CalendarTitleBackColor = Acento;
                _dtp.CalendarTitleForeColor = ColorTextoContraste(Acento);
                _dtp.CalendarTrailingForeColor = TextoSecundario;
            }

            public void ActualizarTema()
            {
                SincronizarPropiedades();

                if (_dtp.IsHandleCreated)
                {
                    SetWindowTheme(_dtp.Handle, "", "");
                    _dtp.Invalidate();
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_ERASEBKGND)
                {
                    m.Result = (IntPtr)1;
                    return;
                }

                if (m.Msg == WM_PAINT)
                {
                    PAINTSTRUCT ps = new PAINTSTRUCT();
                    IntPtr hdc = BeginPaint(Handle, ref ps);
                    try
                    {
                        using (Graphics g = Graphics.FromHdc(hdc))
                        {
                            Dibujar(g);
                        }
                    }
                    finally
                    {
                        EndPaint(Handle, ref ps);
                    }
                    return;
                }

                base.WndProc(ref m);

                if (m.Msg == WM_SETFOCUS || m.Msg == WM_KILLFOCUS)
                {
                    _dtp.Invalidate();
                }
            }

            private void Dibujar(Graphics g)
            {
                Rectangle bounds = new Rectangle(0, 0, _dtp.Width, _dtp.Height);
                if (bounds.Width <= 0 || bounds.Height <= 0) return;

                using (BufferedGraphics buffer = BufferedGraphicsManager.Current.Allocate(g, bounds))
                {
                    Graphics bg = buffer.Graphics;
                    bg.Clear(FondoElemento);

                    int anchoBoton = Math.Max(26, SystemInformation.VerticalScrollBarWidth + 6);
                    Rectangle rectBoton = new Rectangle(_dtp.Width - anchoBoton, 1, anchoBoton - 1, _dtp.Height - 2);

                    if (_mouseEncima || _dtp.Focused)
                    {
                        using (SolidBrush brBtn = new SolidBrush(FondoSecundario))
                            bg.FillRectangle(brBtn, rectBoton);
                    }

                    using (Pen penDiv = new Pen(FondoSecundario))
                        bg.DrawLine(penDiv, rectBoton.Left, 2, rectBoton.Left, _dtp.Height - 3);

                    // Flecha desplegable
                    bg.SmoothingMode = SmoothingMode.AntiAlias;
                    int cx = rectBoton.Left + rectBoton.Width / 2;
                    int cy = rectBoton.Top + rectBoton.Height / 2;
                    Color colorIcono = _dtp.Enabled ? TextoPrincipal : TextoSecundario;
                    using (Pen penFlecha = new Pen(colorIcono, 1.8f))
                    {
                        bg.DrawLines(penFlecha, new[]
                        {
                            new Point(cx - 4, cy - 2),
                            new Point(cx, cy + 2),
                            new Point(cx + 4, cy - 2)
                        });
                    }
                    bg.SmoothingMode = SmoothingMode.Default;

                    // Texto de la fecha
                    Rectangle rectTexto = new Rectangle(8, 0, _dtp.Width - anchoBoton - 10, _dtp.Height);
                    TextRenderer.DrawText(
                        bg,
                        _dtp.Text,
                        _dtp.Font,
                        rectTexto,
                        colorIcono,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix
                    );

                    // Borde 1px acorde al tema
                    Color colorBorde = _dtp.Focused
                        ? Acento
                        : (_mouseEncima ? AcentoHover : (EsModoOscuro ? ColorTranslator.FromHtml("#454545") : ColorTranslator.FromHtml("#CCCCCC")));

                    using (Pen penBorde = new Pen(colorBorde))
                        bg.DrawRectangle(penBorde, 0, 0, _dtp.Width - 1, _dtp.Height - 1);

                    buffer.Render(g);
                }
            }
        }
    }
}