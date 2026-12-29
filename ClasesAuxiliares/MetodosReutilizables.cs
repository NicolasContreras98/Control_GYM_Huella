using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Control_Gym
{
    public static class MetodosReutilizables
    {
        private static readonly CultureInfo CultureAr = new CultureInfo("es-AR");

        public static void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        public static void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        public static void FormatearTextoAMiles(this TextBox textBox, string simboloMoneda = "$")
        {
            if (textBox == null || string.IsNullOrWhiteSpace(textBox.Text)) return;

            int selectionStart = textBox.SelectionStart;
            int textLengthBefore = textBox.Text.Length;
            string rawText = Regex.Replace(textBox.Text, @"[^\d]", "");

            if (ulong.TryParse(rawText, out ulong valor) && valor > 0)
            {
                string textoFormateado = string.IsNullOrEmpty(simboloMoneda)
                    ? valor.ToString("N0", CultureAr)
                    : $"{simboloMoneda} {valor.ToString("N0", CultureAr)}";

                if (textBox.Text != textoFormateado)
                {
                    textBox.Text = textoFormateado;
                    int textLengthAfter = textBox.Text.Length;
                    selectionStart = Math.Max(0, Math.Min(textBox.Text.Length, selectionStart + (textLengthAfter - textLengthBefore)));
                    textBox.SelectionStart = selectionStart;
                }
            }
            else
            {
                textBox.Text = "";
            }
        }

        public static string LimpiarDocumento(string documento)
        {
            return (documento ?? string.Empty).Replace(".", "").Trim().ToUpperInvariant();
        }

        public static void FormatearDocumentoConMiles(this TextBoxBase txt)
        {
            if (txt == null) return;
            if (txt.Tag is string s && s == "FORMATEANDO_DNI") return;

            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Tag = "FORMATEANDO_DNI";
                txt.Text = string.Empty;
                txt.Tag = null;
                return;
            }

            string limpio = LimpiarDocumento(txt.Text);
            string resultado;

            if (limpio.All(char.IsDigit) && limpio.Length >= 4 && ulong.TryParse(limpio, out ulong valor))
                resultado = valor.ToString("N0", CultureAr);
            else
                resultado = limpio;

            if (txt.Text == resultado) return;

            int cursorDesdeElFinal = txt.Text.Length - txt.SelectionStart;

            txt.Tag = "FORMATEANDO_DNI";
            txt.Text = resultado;
            txt.SelectionStart = Math.Max(0, Math.Min(txt.Text.Length, txt.Text.Length - cursorDesdeElFinal));
            txt.SelectionLength = 0;
            txt.Tag = null;
        }

        public static Color ObtenerColorFlujo(bool esEgreso) => esEgreso
            ? (TemaManager.EsModoOscuro ? Color.FromArgb(248, 113, 113) : Color.DarkRed)
            : (TemaManager.EsModoOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen);

        public static void AplicarColorPorTipo(this TextBox txt, bool esEgreso)
        {
            if (txt != null) txt.ForeColor = ObtenerColorFlujo(esEgreso);
        }

        public static long ObtenerMontoEntero(this TextBox txt)
        {
            if (txt == null || string.IsNullOrWhiteSpace(txt.Text)) return 0;
            string textoLimpio = txt.Text.Replace("$", "").Replace(".", "").Replace(",", "").Trim();

            return long.TryParse(textoLimpio, out long resultado) ? resultado : 0;
        }

        public static void MoverCursorAlInicio(this TextBoxBase controlPrincipal, params TextBoxBase[] otrosControles)
        {
            void Posicionar(TextBoxBase txt)
            {
                txt?.BeginInvoke((MethodInvoker)(() =>
                {
                    txt.SelectionStart = 0;
                    txt.SelectionLength = 0;
                }));
            }

            Posicionar(controlPrincipal);
            if (otrosControles != null)
            {
                foreach (var ctrl in otrosControles) Posicionar(ctrl);
            }
        }

        public static void FormatearColumnaDinero(DataGridView dgv, DataGridViewCellFormattingEventArgs e, string nombreColumna, Func<DataGridViewRow, bool> criterioEsEgreso = null, bool aplicarColor = true, string simbolo = "$")
        {
            if (e.ColumnIndex < 0 || dgv.Columns[e.ColumnIndex].Name != nombreColumna || e.Value == null) return;

            if (long.TryParse(e.Value.ToString(), out long valor))
            {
                e.Value = $"{simbolo} {valor.ToString("N0", CultureAr)}";
                e.FormattingApplied = true;

                if (aplicarColor)
                {
                    bool esEgreso = criterioEsEgreso != null ? criterioEsEgreso(dgv.Rows[e.RowIndex]) : valor < 0;
                    e.CellStyle.ForeColor = ObtenerColorFlujo(esEgreso);
                    e.CellStyle.Font = dgv.ColumnHeadersDefaultCellStyle.Font;
                }
            }
        }

        public static T ObtenerFormularioCacheado<T>(this Panel panel) where T : Form
        {
            foreach (Control ctrl in panel.Controls)
            {
                if (ctrl is T formularioExistente)
                {
                    formularioExistente.Visible = true;
                    formularioExistente.BringToFront();
                    return formularioExistente;
                }
            }

            throw new InvalidOperationException($"🚨 Error de Arquitectura: El módulo {typeof(T).Name} no fue precargado en el contenedor.");
        }

        public static void AgregarFormularioOculto(this Panel panelContenedor, Form frm)
        {
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            frm.Visible = false;
            panelContenedor.Controls.Add(frm);
        }

        public static T NavegarAFormularioCacheado<T>(
            this Panel panelContenedor,
            Button botonPresionado,
            Action<T> accionInicializar = null,
            Action<Button> accionSeleccionarBoton = null,
            string nombreModulo = null) where T : Form
        {
            try
            {
                T formulario = panelContenedor.ObtenerFormularioCacheado<T>();
                accionInicializar?.Invoke(formulario);
                if (botonPresionado != null) accionSeleccionarBoton?.Invoke(botonPresionado);
                return formulario;
            }
            catch (Exception ex)
            {
                string moduloStr = nombreModulo ?? typeof(T).Name.Replace("Frm", "");
                MessageBox.Show($"🚨 Error al abrir el módulo de {moduloStr}:\n{ex.Message}", "Error de Navegación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static void SeleccionarBotonMenu(Control contenedorMenu, Button botonActivo)
        {
            if (contenedorMenu == null || botonActivo == null) return;

            foreach (Control c in contenedorMenu.Controls)
            {
                if (c is Button btn)
                {
                    btn.Tag = (btn == botonActivo) ? "NavegacionActiva" : "Navegacion";
                    TemaManager.AplicarTemaAControl(btn);
                }
                else if (c.HasChildren)
                {
                    SeleccionarBotonMenu(c, botonActivo);
                }
            }
        }
    }
}