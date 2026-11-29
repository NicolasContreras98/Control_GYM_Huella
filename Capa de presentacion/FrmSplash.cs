using Control_Gym.Capa_de_datos;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public class FrmSplash : Form
    {
        private readonly Label _lblEstado;
        private readonly ProgressBar _barraProgreso;

        public bool RequiereConfiguracionInicial { get; private set; }
        public Exception ErrorInicializacion { get; private set; }

        private readonly RoundedPictureBox _picLogo;

        public FrmSplash()
        {
            ConfigGimnasio.AplicarIconoVentana(this);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(490, 270);
            BackColor = TemaManager.FondoSecundario;
            ShowInTaskbar = true;
            Text = "Control Gym — Iniciando...";
            CargarIconoVentana();

            Panel pnlBorde = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24),
                BackColor = TemaManager.FondoSecundario
            };
            pnlBorde.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(TemaManager.Acento, 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlBorde.Width - 1, pnlBorde.Height - 1);
                }
            };

            _picLogo = new RoundedPictureBox
            {
                CornerRadius = 16
            };

            Label lblTitulo = new Label
            {
                Text = $"Iniciando {ConfigGimnasio.Nombre}",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = TemaManager.TextoPrincipal,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 108),
                Size = new Size(Width - 40, 28)
            };

            _lblEstado = new Label
            {
                Text = "🔍 Conectando con el servidor de base de datos...",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TemaManager.TextoSecundario,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(24, 140),
                Size = new Size(Width - 48, 44) // 2 líneas completas sin recorte
            };

            _barraProgreso = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 28,
                Location = new Point(45, 196),
                Size = new Size(Width - 90, 14)
            };

            pnlBorde.Controls.Add(_picLogo);
            pnlBorde.Controls.Add(lblTitulo);
            pnlBorde.Controls.Add(_lblEstado);
            pnlBorde.Controls.Add(_barraProgreso);
            Controls.Add(pnlBorde);

            CargarLogo();

            Shown += FrmSplash_Shown;
        }

        private void CargarLogo()
        {
            ConfigGimnasio.CargarLogo(
                _picLogo,
                anchoMax: 192,
                altoMax: 72,
                centrarHorizontal: false,
                posX: (this.Width - 192) / 2,
                posY: 18
            );
        }

        private void CargarIconoVentana()
        {
            try
            {
                string rutaIco = Path.Combine(Application.StartupPath, "icono_logo.ico");
                if (File.Exists(rutaIco))
                {
                    this.Icon = new Icon(rutaIco, new Size(48, 48));
                    return;
                }

                var resLogin = new ComponentResourceManager(typeof(FrmLogin));
                if (resLogin.GetObject("$this.Icon") is Icon icoLogin)
                {
                    this.Icon = (Icon)icoLogin.Clone();
                    return;
                }

                var resContenedor = new ComponentResourceManager(typeof(FrmContenedor));
                if (resContenedor.GetObject("$this.Icon") is Icon icoContenedor)
                {
                    this.Icon = (Icon)icoContenedor.Clone();
                    return;
                }

                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }
        }

        private async void FrmSplash_Shown(object sender, EventArgs e)
        {
            try
            {
                RequiereConfiguracionInicial = await Task.Run(() =>
                {
                    InicializadorBaseDatos.AsegurarBaseDeDatosCreada(ActualizarEstado);
                    ActualizarEstado("🔐 Verificando configuración del sistema...");
                    var repoInicio = new ConfiguracionInicialRepositorio();
                    return repoInicio.RequiereConfiguracionInicial();
                });

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ErrorInicializacion = ex;
                string detalle = ex.InnerException != null ? $"\n\nDetalle técnico: {ex.InnerException.Message}" : "";
                MessageBox.Show(
                    $"No se pudo inicializar el sistema:\n\n{ex.Message}{detalle}",
                    "Error de Inicio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                DialogResult = DialogResult.Abort;
            }
            finally
            {
                Close();
            }
        }

        private void ActualizarEstado(string mensaje)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => _lblEstado.Text = mensaje)); }
                catch { }
            }
            else
            {
                _lblEstado.Text = mensaje;
            }
        }
    }
}