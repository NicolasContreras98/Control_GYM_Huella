using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public class VisorRecorteLogo : Control
    {
        private const float ProporcionObjetivo = 8f / 3f;
        private const int AnchoMinimoRecorte = 64;
        private const int TamanoManija = 10;

        private Image _imagenOriginal;
        private Rectangle _rectImagen;
        private Rectangle _rectRecorte;

        private enum ModoArrastre { Ninguno, Mover, EsquinaNO, EsquinaNE, EsquinaSO, EsquinaSE }
        private ModoArrastre _modoActual = ModoArrastre.Ninguno;
        private Point _puntoInicioMouse;
        private Rectangle _rectInicioArrastre;

        public Color ColorAcento { get; set; } = Color.FromArgb(37, 99, 235);

        public VisorRecorteLogo()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.BackColor = Color.FromArgb(24, 24, 27);
        }

        public void CargarImagen(Image imagen)
        {
            _imagenOriginal?.Dispose();
            _imagenOriginal = imagen;
            CalcularAreaImagenYRecorteInicial();
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_imagenOriginal != null)
            {
                CalcularAreaImagenYRecorteInicial();
                Invalidate();
            }
        }

        private void CalcularAreaImagenYRecorteInicial()
        {
            if (_imagenOriginal == null || Width <= 24 || Height <= 24) return;

            int dispW = Width - 24;
            int dispH = Height - 24;
            float escala = Math.Min((float)dispW / _imagenOriginal.Width, (float)dispH / _imagenOriginal.Height);

            int imgW = Math.Max(1, (int)Math.Round(_imagenOriginal.Width * escala));
            int imgH = Math.Max(1, (int)Math.Round(_imagenOriginal.Height * escala));
            int imgX = (Width - imgW) / 2;
            int imgY = (Height - imgH) / 2;

            _rectImagen = new Rectangle(imgX, imgY, imgW, imgH);

            int recW = (int)Math.Round(imgW * 0.85f);
            int recH = (int)Math.Round(recW / ProporcionObjetivo);

            if (recH > imgH * 0.85f)
            {
                recH = (int)Math.Round(imgH * 0.85f);
                recW = (int)Math.Round(recH * ProporcionObjetivo);
            }

            recW = Math.Max(Math.Min(AnchoMinimoRecorte, imgW), recW);
            recH = Math.Max(1, (int)Math.Round(recW / ProporcionObjetivo));

            int recX = imgX + (imgW - recW) / 2;
            int recY = imgY + (imgH - recH) / 2;
            _rectRecorte = new Rectangle(recX, recY, recW, recH);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_imagenOriginal == null) return;

            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Dibujar imagen escalada
            g.DrawImage(_imagenOriginal, _rectImagen);

            // Máscara oscura fuera del área de recorte
            using (Region regionOscura = new Region(_rectImagen))
            {
                regionOscura.Exclude(_rectRecorte);
                using (SolidBrush brushSombra = new SolidBrush(Color.FromArgb(155, 0, 0, 0)))
                {
                    g.FillRegion(brushSombra, regionOscura);
                }
            }

            // Guías internas suaves (tercios)
            using (Pen penGuia = new Pen(Color.FromArgb(110, 255, 255, 255), 1f) { DashStyle = DashStyle.Dash })
            {
                int tercioW = _rectRecorte.Width / 3;
                int tercioH = _rectRecorte.Height / 3;
                g.DrawLine(penGuia, _rectRecorte.Left + tercioW, _rectRecorte.Top, _rectRecorte.Left + tercioW, _rectRecorte.Bottom);
                g.DrawLine(penGuia, _rectRecorte.Left + tercioW * 2, _rectRecorte.Top, _rectRecorte.Left + tercioW * 2, _rectRecorte.Bottom);
                g.DrawLine(penGuia, _rectRecorte.Left, _rectRecorte.Top + tercioH, _rectRecorte.Right, _rectRecorte.Top + tercioH);
                g.DrawLine(penGuia, _rectRecorte.Left, _rectRecorte.Top + tercioH * 2, _rectRecorte.Right, _rectRecorte.Top + tercioH * 2);
            }

            // Borde principal del recorte
            using (Pen penBorde = new Pen(ColorAcento, 2.5f))
            {
                g.DrawRectangle(penBorde, _rectRecorte);
            }

            // Manijas en las 4 esquinas
            using (SolidBrush brushManija = new SolidBrush(Color.White))
            using (Pen penManija = new Pen(ColorAcento, 2f))
            {
                foreach (Rectangle manija in ObtenerRectangulosManijas())
                {
                    g.FillEllipse(brushManija, manija);
                    g.DrawEllipse(penManija, manija);
                }
            }
        }

        private Rectangle[] ObtenerRectangulosManijas()
        {
            int r = TamanoManija / 2;
            return new[]
            {
                new Rectangle(_rectRecorte.Left - r, _rectRecorte.Top - r, TamanoManija, TamanoManija),     // NO
                new Rectangle(_rectRecorte.Right - r, _rectRecorte.Top - r, TamanoManija, TamanoManija),    // NE
                new Rectangle(_rectRecorte.Left - r, _rectRecorte.Bottom - r, TamanoManija, TamanoManija),  // SO
                new Rectangle(_rectRecorte.Right - r, _rectRecorte.Bottom - r, TamanoManija, TamanoManija)  // SE
            };
        }

        private ModoArrastre DetectarZona(Point p)
        {
            Rectangle[] manijas = ObtenerRectangulosManijas();
            for (int i = 0; i < manijas.Length; i++)
            {
                Rectangle areaHit = Rectangle.Inflate(manijas[i], 5, 5);
                if (areaHit.Contains(p))
                {
                    return (ModoArrastre)(i + 2);
                }
            }

            if (_rectRecorte.Contains(p))
                return ModoArrastre.Mover;

            return ModoArrastre.Ninguno;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _imagenOriginal == null) return;

            _modoActual = DetectarZona(e.Location);
            _puntoInicioMouse = e.Location;
            _rectInicioArrastre = _rectRecorte;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_imagenOriginal == null) return;

            if (_modoActual == ModoArrastre.Ninguno)
            {
                ModoArrastre zona = DetectarZona(e.Location);
                switch (zona)
                {
                    case ModoArrastre.EsquinaNO:
                    case ModoArrastre.EsquinaSE:
                        Cursor = Cursors.SizeNWSE;
                        break;
                    case ModoArrastre.EsquinaNE:
                    case ModoArrastre.EsquinaSO:
                        Cursor = Cursors.SizeNESW;
                        break;
                    case ModoArrastre.Mover:
                        Cursor = Cursors.SizeAll;
                        break;
                    default:
                        Cursor = Cursors.Default;
                        break;
                }
                return;
            }

            if (_modoActual == ModoArrastre.Mover)
            {
                int dx = e.X - _puntoInicioMouse.X;
                int dy = e.Y - _puntoInicioMouse.Y;

                int nuevoX = Math.Max(_rectImagen.Left, Math.Min(_rectImagen.Right - _rectRecorte.Width, _rectInicioArrastre.X + dx));
                int nuevoY = Math.Max(_rectImagen.Top, Math.Min(_rectImagen.Bottom - _rectRecorte.Height, _rectInicioArrastre.Y + dy));

                _rectRecorte.Location = new Point(nuevoX, nuevoY);
                Invalidate();
                return;
            }

            RedimensionarDesdeEsquina(e.Location);
            Invalidate();
        }

        private void RedimensionarDesdeEsquina(Point mouse)
        {
            int anclaX, anclaY, anchoDeseado, maxW;

            switch (_modoActual)
            {
                case ModoArrastre.EsquinaSE:
                    anclaX = _rectInicioArrastre.Left;
                    anclaY = _rectInicioArrastre.Top;
                    anchoDeseado = mouse.X - anclaX;
                    maxW = Math.Min(_rectImagen.Right - anclaX, (int)Math.Floor((_rectImagen.Bottom - anclaY) * ProporcionObjetivo));
                    anchoDeseado = Math.Max(Math.Min(AnchoMinimoRecorte, maxW), Math.Min(maxW, anchoDeseado));
                    int altoSE = Math.Max(1, (int)Math.Round(anchoDeseado / ProporcionObjetivo));
                    _rectRecorte = new Rectangle(anclaX, anclaY, anchoDeseado, altoSE);
                    break;

                case ModoArrastre.EsquinaNO:
                    anclaX = _rectInicioArrastre.Right;
                    anclaY = _rectInicioArrastre.Bottom;
                    anchoDeseado = anclaX - mouse.X;
                    maxW = Math.Min(anclaX - _rectImagen.Left, (int)Math.Floor((anclaY - _rectImagen.Top) * ProporcionObjetivo));
                    anchoDeseado = Math.Max(Math.Min(AnchoMinimoRecorte, maxW), Math.Min(maxW, anchoDeseado));
                    int altoNO = Math.Max(1, (int)Math.Round(anchoDeseado / ProporcionObjetivo));
                    _rectRecorte = new Rectangle(anclaX - anchoDeseado, anclaY - altoNO, anchoDeseado, altoNO);
                    break;

                case ModoArrastre.EsquinaNE:
                    anclaX = _rectInicioArrastre.Left;
                    anclaY = _rectInicioArrastre.Bottom;
                    anchoDeseado = mouse.X - anclaX;
                    maxW = Math.Min(_rectImagen.Right - anclaX, (int)Math.Floor((anclaY - _rectImagen.Top) * ProporcionObjetivo));
                    anchoDeseado = Math.Max(Math.Min(AnchoMinimoRecorte, maxW), Math.Min(maxW, anchoDeseado));
                    int altoNE = Math.Max(1, (int)Math.Round(anchoDeseado / ProporcionObjetivo));
                    _rectRecorte = new Rectangle(anclaX, anclaY - altoNE, anchoDeseado, altoNE);
                    break;

                case ModoArrastre.EsquinaSO:
                    anclaX = _rectInicioArrastre.Right;
                    anclaY = _rectInicioArrastre.Top;
                    anchoDeseado = anclaX - mouse.X;
                    maxW = Math.Min(anclaX - _rectImagen.Left, (int)Math.Floor((_rectImagen.Bottom - anclaY) * ProporcionObjetivo));
                    anchoDeseado = Math.Max(Math.Min(AnchoMinimoRecorte, maxW), Math.Min(maxW, anchoDeseado));
                    int altoSO = Math.Max(1, (int)Math.Round(anchoDeseado / ProporcionObjetivo));
                    _rectRecorte = new Rectangle(anclaX - anchoDeseado, anclaY, anchoDeseado, altoSO);
                    break;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _modoActual = ModoArrastre.Ninguno;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_imagenOriginal == null) return;

            int delta = e.Delta > 0 ? 18 : -18;
            int maxW = Math.Min(_rectImagen.Width, (int)Math.Floor(_rectImagen.Height * ProporcionObjetivo));
            int nuevoW = Math.Max(Math.Min(AnchoMinimoRecorte, maxW), Math.Min(maxW, _rectRecorte.Width + delta));
            int nuevoH = Math.Max(1, (int)Math.Round(nuevoW / ProporcionObjetivo));

            int centroX = _rectRecorte.X + _rectRecorte.Width / 2;
            int centroY = _rectRecorte.Y + _rectRecorte.Height / 2;

            int nuevoX = Math.Max(_rectImagen.Left, Math.Min(_rectImagen.Right - nuevoW, centroX - nuevoW / 2));
            int nuevoY = Math.Max(_rectImagen.Top, Math.Min(_rectImagen.Bottom - nuevoH, centroY - nuevoH / 2));

            _rectRecorte = new Rectangle(nuevoX, nuevoY, nuevoW, nuevoH);
            Invalidate();
        }

        public Bitmap ObtenerImagenRecortada()
        {
            if (_imagenOriginal == null) return null;

            float factorX = (float)_imagenOriginal.Width / _rectImagen.Width;
            float factorY = (float)_imagenOriginal.Height / _rectImagen.Height;

            int srcX = Math.Max(0, (int)Math.Round((_rectRecorte.X - _rectImagen.X) * factorX));
            int srcY = Math.Max(0, (int)Math.Round((_rectRecorte.Y - _rectImagen.Y) * factorY));
            int srcW = Math.Max(1, Math.Min(_imagenOriginal.Width - srcX, (int)Math.Round(_rectRecorte.Width * factorX)));
            int srcH = Math.Max(1, Math.Min(_imagenOriginal.Height - srcY, (int)Math.Round(_rectRecorte.Height * factorY)));

            int salidaW = Math.Max(320, Math.Min(800, srcW));
            int salidaH = Math.Max(1, (int)Math.Round(salidaW / ProporcionObjetivo));

            Bitmap resultado = new Bitmap(salidaW, salidaH);
            using (Graphics g = Graphics.FromImage(resultado))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(_imagenOriginal, new Rectangle(0, 0, salidaW, salidaH), new Rectangle(srcX, srcY, srcW, srcH), GraphicsUnit.Pixel);
            }

            return resultado;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _imagenOriginal?.Dispose();
                _imagenOriginal = null;
            }
            base.Dispose(disposing);
        }
    }
}