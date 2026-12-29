using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public static class ConfigGimnasio
    {
        public static event Action DatosActualizados;

        public static string Nombre =>
            string.IsNullOrWhiteSpace(Properties.Settings.Default.NombreGimnasio)
                ? "CONTROL GYM"
                : Properties.Settings.Default.NombreGimnasio.Trim();

        public static Image ObtenerLogoPorDefecto()
        {
            try
            {
                string rutaPng = Path.Combine(Application.StartupPath, "control-gym-logo.png");
                if (File.Exists(rutaPng))
                {
                    using (var fs = new FileStream(rutaPng, FileMode.Open, FileAccess.Read))
                    using (var imgTemp = Image.FromStream(fs))
                    {
                        return new Bitmap(imgTemp);
                    }
                }

                var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
                if (resources.GetObject("roundedPictureBox1.Image") is Image logoIncrustado)
                {
                    return new Bitmap(logoIncrustado);
                }
            }
            catch { }

            return null;
        }

        public static Image ObtenerLogo()
        {
            string ruta = Properties.Settings.Default.RutaLogoGimnasio;
            if (!string.IsNullOrWhiteSpace(ruta) && File.Exists(ruta))
            {
                try
                {
                    if (ruta.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
                    {
                        using (Icon ico = new Icon(ruta, new Size(256, 256)))
                            return ico.ToBitmap();
                    }

                    using (var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
                    using (var imgTemp = Image.FromStream(fs))
                    {
                        return new Bitmap(imgTemp);
                    }
                }
                catch { }
            }

            return ObtenerLogoPorDefecto();
        }

        public static void GuardarDatos(string nuevoNombre, string rutaImagenOrigen, bool quitarLogo = false)
        {
            Properties.Settings.Default.NombreGimnasio = string.IsNullOrWhiteSpace(nuevoNombre)
                ? "CONTROL GYM"
                : nuevoNombre.Trim();

            if (quitarLogo)
            {
                Properties.Settings.Default.RutaLogoGimnasio = "";
            }
            else if (!string.IsNullOrWhiteSpace(rutaImagenOrigen) && File.Exists(rutaImagenOrigen))
            {
                string carpeta = Path.Combine(Application.StartupPath, "Personalizacion");
                Directory.CreateDirectory(carpeta);

                string ext = Path.GetExtension(rutaImagenOrigen);
                string destino = Path.Combine(carpeta, $"logo_gimnasio{ext}");
                File.Copy(rutaImagenOrigen, destino, overwrite: true);

                Properties.Settings.Default.RutaLogoGimnasio = destino;
            }

            Properties.Settings.Default.Save();
            DatosActualizados?.Invoke();
        }

        public static void CargarLogo(
    PictureBox picLogo,
    int anchoMax,
    int altoMax,
    bool centrarHorizontal = true,
    int? posX = null,
    int? posY = null,
    bool escucharCambios = false)
        {
            if (picLogo == null || picLogo.IsDisposed) return;

            picLogo.Dock = DockStyle.None;
            picLogo.Anchor = AnchorStyles.None;

            // Relación de aspecto 8:3 (2.67) -> mucho más ancha y baja, manteniendo proporción limpia
            int ancho = Math.Max(64, anchoMax);
            int alto = (int)Math.Round(ancho * 3.0 / 8.0);

            if (alto > altoMax)
            {
                alto = Math.Max(24, altoMax);
                ancho = (int)Math.Round(alto * 8.0 / 3.0);
            }

            picLogo.Size = new Size(ancho, alto);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;

            int padreW = picLogo.Parent != null ? picLogo.Parent.ClientSize.Width : ancho;
            int x = posX ?? (centrarHorizontal ? Math.Max(0, (padreW - ancho) / 2) : picLogo.Location.X);
            int y = posY ?? picLogo.Location.Y;
            picLogo.Location = new Point(x, y);

            Image imagenAnterior = picLogo.Image;
            Image logoBase = ObtenerLogo() ?? ObtenerLogoPorDefecto();
            if (logoBase != null)
            {
                picLogo.Image = logoBase;
                if (imagenAnterior != null && !ReferenceEquals(imagenAnterior, logoBase))
                {
                    imagenAnterior.Dispose();
                }
            }

            if (escucharCambios && picLogo.Tag as string != "LogoSuscripto8A3")
            {
                picLogo.Tag = "LogoSuscripto8A3";
                Action handler = () => CargarLogo(picLogo, anchoMax, altoMax, centrarHorizontal, posX, posY, false);
                DatosActualizados += handler;

                Form formPadre = picLogo.FindForm();
                if (formPadre != null)
                    formPadre.Disposed += (s, e) => DatosActualizados -= handler;
                else
                    picLogo.Disposed += (s, e) => DatosActualizados -= handler;
            }
        }

        public static void AplicarIconoVentana(Form formulario)
        {
            if (formulario == null || formulario.IsDisposed) return;

            try
            {
                string rutaIco = Path.Combine(Application.StartupPath, "icono_logo.ico");
                if (File.Exists(rutaIco))
                {
                    using (FileStream fs = new FileStream(rutaIco, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Icon icoArchivo = new Icon(fs, new Size(48, 48)))
                    {
                        formulario.Icon = (Icon)icoArchivo.Clone();
                        return;
                    }
                }

                // Respaldo seguro: ícono principal embebido en el .exe (nunca se corrompe)
                Icon icoExe = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icoExe != null)
                {
                    formulario.Icon = icoExe;
                }
            }
            catch { }
        }

        public static Icon CrearIconoCuadradoDesdeBitmap(Bitmap imagenOrigen, int lado = 48)
        {
            if (imagenOrigen == null) return null;

            using (Bitmap lienzo = new Bitmap(lado, lado, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(lienzo))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.Clear(Color.Transparent);

                float escala = Math.Min((float)lado / imagenOrigen.Width, (float)lado / imagenOrigen.Height);
                int ancho = Math.Max(1, (int)Math.Round(imagenOrigen.Width * escala));
                int alto = Math.Max(1, (int)Math.Round(imagenOrigen.Height * escala));
                int x = (lado - ancho) / 2;
                int y = (lado - alto) / 2;

                g.DrawImage(imagenOrigen, x, y, ancho, alto);

                using (MemoryStream msPng = new MemoryStream())
                {
                    lienzo.Save(msPng, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] pngBytes = msPng.ToArray();

                    using (MemoryStream msIco = new MemoryStream())
                    using (BinaryWriter bw = new BinaryWriter(msIco))
                    {
                        // Cabecera ICONDIR (6 bytes) + ICONDIRENTRY (16 bytes)
                        bw.Write((short)0);
                        bw.Write((short)1);
                        bw.Write((short)1);
                        bw.Write((byte)(lado >= 256 ? 0 : lado));
                        bw.Write((byte)(lado >= 256 ? 0 : lado));
                        bw.Write((byte)0);
                        bw.Write((byte)0);
                        bw.Write((short)1);
                        bw.Write((short)32);
                        bw.Write(pngBytes.Length);
                        bw.Write(22);
                        bw.Write(pngBytes);
                        bw.Flush();

                        msIco.Position = 0;
                        return new Icon(msIco);
                    }
                }
            }
        }
    }
}