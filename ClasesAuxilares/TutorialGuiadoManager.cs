using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public class PasoTutorial
    {
        public string Modulo { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Limitaciones { get; set; }
        public Action NavegarAntesDeMostrar { get; set; }
        public Func<Control> ObtenerControlObjetivo { get; set; }
    }

    public class TutorialGuiadoManager : IDisposable
    {
        // Estado global para continuar el tour desde Abrir Caja hacia el Contenedor principal
        public static bool TutorialActivoEnCurso { get; set; } = false;

        private readonly Form _formPrincipal;
        private readonly List<PasoTutorial> _pasos;
        private int _indiceActual = 0;
        private bool _navegandoPaso = false;
        private bool _finalizado = false;
        private Rectangle _ultimoRecorte = Rectangle.Empty;

        public int PasoInicialGlobal { get; set; } = 1;
        public int TotalPasosGlobales { get; set; } = 0;
        public string TextoBotonFinal { get; set; } = "🎓 Finalizar Tour";
        public bool EsEtapaIntermedia { get; set; } = false;

        private Form _frmFondoOscuro;
        private Form _frmTarjeta;
        private Label _lblBadgePaso;
        private Label _lblTitulo;
        private Label _lblDescripcion;
        private Panel _pnlLimitacion;
        private Label _lblLimitacion;
        private Button _btnAnterior;
        private Button _btnSiguiente;
        private Button _btnCerrar;

        public TutorialGuiadoManager(Form formPrincipal, List<PasoTutorial> pasos)
        {
            _formPrincipal = formPrincipal ?? throw new ArgumentNullException(nameof(formPrincipal));
            _pasos = pasos ?? new List<PasoTutorial>();
            InicializarVentanasOverlay();
        }

        private void InicializarVentanasOverlay()
        {
            _frmFondoOscuro = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.Black,
                Opacity = 0.72,
                Bounds = _formPrincipal.Bounds
            };

            // Si el usuario hace clic en el fondo oscuro, devolvemos el foco a la tarjeta para que nunca quede oculta
            _frmFondoOscuro.Activated += (s, e) => AsegurarTarjetaAlFrente();
            _frmFondoOscuro.MouseDown += (s, e) => AsegurarTarjetaAlFrente();

            _frmTarjeta = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Size = new Size(440, 315),
                BackColor = TemaManager.FondoSecundario,
                KeyPreview = true
            };

            _frmTarjeta.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    e.Handled = true;
                    CancelarTourPorUsuario();
                }
            };

            _frmTarjeta.Paint += (s, e) =>
            {
                using (Pen p = new Pen(TemaManager.Acento, 2))
                    e.Graphics.DrawRectangle(p, 1, 1, _frmTarjeta.Width - 3, _frmTarjeta.Height - 3);
            };

            _lblBadgePaso = new Label
            {
                Location = new Point(18, 14),
                Size = new Size(365, 22),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TemaManager.Acento
            };

            _btnCerrar = new Button
            {
                Text = "✖",
                Location = new Point(396, 10),
                Size = new Size(30, 28),
                FlatStyle = FlatStyle.Flat,
                ForeColor = TemaManager.TextoSecundario,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnCerrar.FlatAppearance.BorderSize = 0;
            _btnCerrar.Click += (s, e) => CancelarTourPorUsuario();

            _lblTitulo = new Label
            {
                Location = new Point(18, 38),
                Size = new Size(404, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TemaManager.TextoPrincipal
            };

            _lblDescripcion = new Label
            {
                Location = new Point(18, 72),
                Size = new Size(404, 96),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = TemaManager.TextoPrincipal
            };

            _pnlLimitacion = new Panel
            {
                Location = new Point(18, 174),
                Size = new Size(404, 74),
                BackColor = TemaManager.EsModoOscuro ? Color.FromArgb(69, 39, 18) : Color.FromArgb(254, 243, 199),
                Padding = new Padding(10, 6, 10, 6)
            };

            _lblLimitacion = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TemaManager.EsModoOscuro ? Color.FromArgb(253, 224, 71) : Color.FromArgb(146, 64, 14)
            };
            _pnlLimitacion.Controls.Add(_lblLimitacion);

            _btnAnterior = new Button
            {
                Text = "⏮️ Anterior",
                Location = new Point(18, 262),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = TemaManager.FondoElemento,
                ForeColor = TemaManager.TextoPrincipal,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnAnterior.FlatAppearance.BorderSize = 0;
            _btnAnterior.Click += (s, e) =>
            {
                if (!_navegandoPaso && !_finalizado)
                    MostrarPaso(_indiceActual - 1);
            };

            _btnSiguiente = new Button
            {
                Text = "Siguiente ⏭️",
                Location = new Point(252, 262),
                Size = new Size(170, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSiguiente.FlatAppearance.BorderSize = 0;
            _btnSiguiente.Click += (s, e) =>
            {
                if (_navegandoPaso || _finalizado) return;

                if (_indiceActual < _pasos.Count - 1)
                {
                    MostrarPaso(_indiceActual + 1);
                }
                else
                {
                    if (!EsEtapaIntermedia)
                        TutorialActivoEnCurso = false;
                    CerrarDiferido();
                }
            };

            _frmTarjeta.Controls.AddRange(new Control[]
            {
                _lblBadgePaso, _btnCerrar, _lblTitulo, _lblDescripcion,
                _pnlLimitacion, _btnAnterior, _btnSiguiente
            });

            _formPrincipal.LocationChanged += SincronizarPosicionConPrincipal;
            _formPrincipal.SizeChanged += SincronizarPosicionConPrincipal;
            _formPrincipal.EnabledChanged += ManejarCambioHabilitacionPrincipal;
        }

        public void Iniciar()
        {
            if (_pasos.Count == 0 || _finalizado || _formPrincipal.IsDisposed) return;

            _frmFondoOscuro.Bounds = _formPrincipal.Bounds;
            _frmFondoOscuro.Show(_formPrincipal);
            // _frmTarjeta tiene como dueño a _frmFondoOscuro para garantizar que SIEMPRE quede por encima
            _frmTarjeta.Show(_frmFondoOscuro);

            MostrarPaso(0);
        }

        private void CancelarTourPorUsuario()
        {
            if (_finalizado) return;
            TutorialActivoEnCurso = false;
            CerrarDiferido();
        }

        private void CerrarDiferido()
        {
            if (_finalizado) return;
            _finalizado = true;

            if (_frmTarjeta != null && !_frmTarjeta.IsDisposed) _frmTarjeta.Hide();
            if (_frmFondoOscuro != null && !_frmFondoOscuro.IsDisposed) _frmFondoOscuro.Hide();

            if (!_formPrincipal.IsDisposed && _formPrincipal.IsHandleCreated)
            {
                try { _formPrincipal.BeginInvoke(new Action(Finalizar)); }
                catch { Finalizar(); }
            }
            else
            {
                Finalizar();
            }
        }

        private void MostrarPaso(int indice)
        {
            if (_finalizado || _navegandoPaso || indice < 0 || indice >= _pasos.Count) return;

            _navegandoPaso = true;
            _btnAnterior.Enabled = false;
            _btnSiguiente.Enabled = false;

            try
            {
                _indiceActual = indice;
                PasoTutorial paso = _pasos[indice];

                try
                {
                    paso.NavegarAntesDeMostrar?.Invoke();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al navegar paso {indice + 1}: {ex.Message}");
                }

                if (_finalizado || _formPrincipal.IsDisposed) return;

                _formPrincipal.PerformLayout();
                _formPrincipal.Update();

                int numeroGlobal = PasoInicialGlobal + indice;
                int totalGlobal = TotalPasosGlobales > 0 ? TotalPasosGlobales : _pasos.Count;
                string nombreModulo = string.IsNullOrWhiteSpace(paso.Modulo) ? "GENERAL" : paso.Modulo.ToUpper();

                _lblBadgePaso.Text = $"PASO {numeroGlobal} DE {totalGlobal}  •  MÓDULO: {nombreModulo}";
                _lblTitulo.Text = paso.Titulo ?? string.Empty;
                _lblDescripcion.Text = paso.Descripcion ?? string.Empty;

                bool tieneLimitacion = !string.IsNullOrWhiteSpace(paso.Limitaciones);
                _pnlLimitacion.Visible = tieneLimitacion;
                _lblLimitacion.Text = tieneLimitacion ? $"⚠️ Reglas y Limitaciones:\n{paso.Limitaciones}" : string.Empty;

                if (indice == _pasos.Count - 1)
                {
                    _btnSiguiente.Text = TextoBotonFinal;
                    _btnSiguiente.BackColor = Color.FromArgb(22, 163, 74);
                }
                else
                {
                    _btnSiguiente.Text = "Siguiente ⏭️";
                    _btnSiguiente.BackColor = Color.FromArgb(37, 99, 235);
                }

                Control objetivo = null;
                try { objetivo = paso.ObtenerControlObjetivo?.Invoke(); }
                catch { }

                ActualizarSpotlightYTarjeta(objetivo);
            }
            finally
            {
                _navegandoPaso = false;
                if (!_finalizado && _frmTarjeta != null && !_frmTarjeta.IsDisposed)
                {
                    _btnAnterior.Enabled = (_indiceActual > 0);
                    _btnSiguiente.Enabled = true;
                    AsegurarTarjetaAlFrente();
                }
            }
        }

        private void ActualizarSpotlightYTarjeta(Control objetivo)
        {
            if (_finalizado || _frmFondoOscuro == null || _frmFondoOscuro.IsDisposed ||
                _frmTarjeta == null || _frmTarjeta.IsDisposed || _formPrincipal.IsDisposed)
                return;

            if (_formPrincipal.WindowState == FormWindowState.Minimized ||
                _formPrincipal.Width <= 0 || _formPrincipal.Height <= 0)
                return;

            _frmFondoOscuro.Bounds = _formPrincipal.Bounds;

            Rectangle nuevoRecorte = Rectangle.Empty;
            Rectangle rectPantalla = Rectangle.Empty;
            bool tieneObjetivoValido = false;

            if (objetivo != null && !objetivo.IsDisposed && objetivo.Visible &&
                objetivo.Width > 0 && objetivo.Height > 0)
            {
                if (!objetivo.IsHandleCreated)
                {
                    IntPtr _ = objetivo.Handle;
                }

                rectPantalla = objetivo.RectangleToScreen(objetivo.ClientRectangle);
                Rectangle rectLocal = _frmFondoOscuro.RectangleToClient(rectPantalla);
                rectLocal.Inflate(6, 6);
                rectLocal.Intersect(new Rectangle(0, 0, _frmFondoOscuro.Width, _frmFondoOscuro.Height));

                if (rectLocal.Width > 0 && rectLocal.Height > 0)
                {
                    nuevoRecorte = rectLocal;
                    tieneObjetivoValido = true;
                }
            }

            if (nuevoRecorte != _ultimoRecorte || _frmFondoOscuro.Region == null)
            {
                _ultimoRecorte = nuevoRecorte;
                using (GraphicsPath path = new GraphicsPath(FillMode.Alternate))
                {
                    path.AddRectangle(new Rectangle(0, 0, _frmFondoOscuro.Width, _frmFondoOscuro.Height));
                    if (tieneObjetivoValido)
                        path.AddRectangle(nuevoRecorte);

                    Region regionAnterior = _frmFondoOscuro.Region;
                    _frmFondoOscuro.Region = new Region(path);
                    regionAnterior?.Dispose();
                }
            }

            if (tieneObjetivoValido)
            {
                int xTarjeta = rectPantalla.Right + 16;
                int yTarjeta = rectPantalla.Top;

                if (xTarjeta + _frmTarjeta.Width > _formPrincipal.Right - 16)
                    xTarjeta = Math.Max(_formPrincipal.Left + 16, rectPantalla.Left - _frmTarjeta.Width - 16);

                if (xTarjeta < _formPrincipal.Left + 16)
                {
                    xTarjeta = Math.Max(_formPrincipal.Left + 16, Math.Min(rectPantalla.Left, _formPrincipal.Right - _frmTarjeta.Width - 16));
                    yTarjeta = rectPantalla.Bottom + 16;
                }

                if (yTarjeta + _frmTarjeta.Height > _formPrincipal.Bottom - 16)
                    yTarjeta = Math.Max(_formPrincipal.Top + 16, rectPantalla.Top - _frmTarjeta.Height - 16);

                _frmTarjeta.Location = new Point(xTarjeta, yTarjeta);
            }
            else
            {
                _frmTarjeta.Location = new Point(
                    _formPrincipal.Left + (_formPrincipal.Width - _frmTarjeta.Width) / 2,
                    _formPrincipal.Top + (_formPrincipal.Height - _frmTarjeta.Height) / 2
                );
            }

            AsegurarTarjetaAlFrente();
        }

        private void AsegurarTarjetaAlFrente()
        {
            if (_finalizado || _frmTarjeta == null || _frmTarjeta.IsDisposed || !_frmTarjeta.Visible)
                return;

            _frmTarjeta.BringToFront();
            if (_btnSiguiente != null && !_btnSiguiente.IsDisposed && _btnSiguiente.CanFocus)
                _btnSiguiente.Focus();
        }

        private void ManejarCambioHabilitacionPrincipal(object sender, EventArgs e)
        {
            if (_finalizado || _frmFondoOscuro == null || _frmFondoOscuro.IsDisposed ||
                _frmTarjeta == null || _frmTarjeta.IsDisposed)
                return;

            // Si un diálogo modal (ShowDialog / MessageBox) deshabilita el form principal, ocultamos temporalmente el tour
            bool mostrar = _formPrincipal.Enabled;
            _frmFondoOscuro.Visible = mostrar;
            _frmTarjeta.Visible = mostrar;
            if (mostrar)
                AsegurarTarjetaAlFrente();
        }

        private void SincronizarPosicionConPrincipal(object sender, EventArgs e)
        {
            if (_finalizado || _navegandoPaso || _frmFondoOscuro == null ||
                _frmFondoOscuro.IsDisposed || !_frmFondoOscuro.Visible || _indiceActual >= _pasos.Count)
                return;

            Control objetivo = null;
            try { objetivo = _pasos[_indiceActual].ObtenerControlObjetivo?.Invoke(); }
            catch { }

            ActualizarSpotlightYTarjeta(objetivo);
        }

        public void Finalizar()
        {
            Dispose();
        }

        public void Dispose()
        {
            _finalizado = true;

            if (_formPrincipal != null)
            {
                _formPrincipal.LocationChanged -= SincronizarPosicionConPrincipal;
                _formPrincipal.SizeChanged -= SincronizarPosicionConPrincipal;
                _formPrincipal.EnabledChanged -= ManejarCambioHabilitacionPrincipal;
            }

            if (_frmTarjeta != null && !_frmTarjeta.IsDisposed)
            {
                _frmTarjeta.Close();
                _frmTarjeta.Dispose();
            }

            if (_frmFondoOscuro != null && !_frmFondoOscuro.IsDisposed)
            {
                _frmFondoOscuro.Close();
                _frmFondoOscuro.Dispose();
            }
        }
    }
}