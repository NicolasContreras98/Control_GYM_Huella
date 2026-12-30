using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Control_Gym.ClasesAuxiliares
{
    public static class CompatibilidadUI
    {
        public static bool EsWindows7OInferior
        {
            get
            {
                var v = Environment.OSVersion.Version;
                return v.Major < 6 || (v.Major == 6 && v.Minor <= 1);
            }
        }

        public static string SanitizarTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto) || !EsWindows7OInferior)
                return texto;

            string limpio = texto
                .Replace("\uFE0F", "")
                .Replace("✅", "[OK]")
                .Replace("❌", "[X]")
                .Replace("⛔", "[X]")
                .Replace("🚫", "[X]")
                .Replace("⚠️", "[!]")
                .Replace("⚠", "[!]")
                .Replace("⏳", "[...]")
                .Replace("🔍", "")
                .Replace("🗓️", "")
                .Replace("📅", "")
                .Replace("👤", "")
                .Replace("🛡️", "")
                .Replace("🔄", "")
                .Replace("👆", "")
                .Replace("⌨️", "DNI:")
                .Replace("➕", "+")
                .Replace("✏️", "")
                .Replace("💾", "")
                .Replace("🧹", "")
                .Replace("⚙️", "")
                .Replace("💼", "")
                .Replace("💰", "")
                .Replace("🛒", "")
                .Replace("🎫", "")
                .Replace("👥", "")
                .Replace("◀", "<")
                .Replace("▶", ">")
                .Replace("⏮", "<<")
                .Replace("⏭", ">>")
                .Replace("🗕", "_")
                .Replace("🗖", "[]")
                .Replace("🗗", "[]");

            var sb = new StringBuilder(limpio.Length);
            for (int i = 0; i < limpio.Length; i++)
            {
                char c = limpio[i];
                if (char.IsSurrogatePair(limpio, i))
                {
                    i++; // descarta pares surrogates (emojis modernos)
                    continue;
                }
                var cat = CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat == UnicodeCategory.OtherSymbol || cat == UnicodeCategory.Surrogate)
                    continue;

                sb.Append(c);
            }
            return sb.ToString().Trim();
        }

        public static void AplicarEnControl(Control c)
        {
            if (!EsWindows7OInferior || c == null) return;

            if (c is Label || c is Button || c is CheckBox || c is GroupBox)
            {
                string s = SanitizarTexto(c.Text);
                if (s != c.Text) c.Text = s;
            }

            if (c is DataGridView dgv)
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    string h = SanitizarTexto(col.HeaderText);
                    if (h != col.HeaderText) col.HeaderText = h;
                }
            }
        }

        public static void SanitizarControlesRecursivo(Control raiz)
        {
            if (!EsWindows7OInferior || raiz == null || raiz.IsDisposed) return;

            AplicarEnControl(raiz);

            foreach (Control hijo in raiz.Controls)
            {
                SanitizarControlesRecursivo(hijo);
            }
        }

        public static void SetTextoSanitizado(this Control ctrl, string texto)
        {
            if (ctrl == null || ctrl.IsDisposed) return;
            ctrl.Text = EsWindows7OInferior ? SanitizarTexto(texto) : texto;
        }
    }
}