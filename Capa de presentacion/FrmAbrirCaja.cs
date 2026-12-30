using Control_Gym.Capa_de_datos;
using Control_Gym.ClasesAuxiliares;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAbrirCaja : Form
    {
        private readonly CajaRepositorio cajaRepo = new CajaRepositorio();
        private TutorialGuiadoManager _tutorialAbrirCaja;
        private long _ultimoMontoCierre = 0;

        public FrmAbrirCaja()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);

            CargarIconoVentana();
            this.Text = "Control Gym — Apertura de Caja";

            txtMontoInicial.MaxLength = 15;
            AplicarTema();
            CargarUltimoMontoInicial();

            txtMontoInicial.KeyPress += MetodosReutilizables.SoloNumeros_KeyPress;
            this.Shown += FrmAbrirCaja_Shown;
            this.FormClosed += (s, e) => _tutorialAbrirCaja?.Dispose();
        }

        private void CargarIconoVentana()
        {
            try
            {
                string rutaIco = System.IO.Path.Combine(Application.StartupPath, "icono_logo.ico");
                if (System.IO.File.Exists(rutaIco))
                {
                    this.Icon = new Icon(rutaIco, new Size(48, 48));
                    return;
                }

                var resLogin = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
                if (resLogin.GetObject("$this.Icon") is Icon icoLogin)
                {
                    this.Icon = (Icon)icoLogin.Clone();
                    return;
                }

                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }
        }

        private void FrmAbrirCaja_Shown(object sender, EventArgs e)
        {
            if (TutorialGuiadoManager.TutorialActivoEnCurso)
            {
                IniciarTutorialAperturaCaja();
            }
        }

        private void IniciarTutorialAperturaCaja()
        {
            var pasosApertura = new List<PasoTutorial>
            {
                new PasoTutorial
                {
                    Modulo = "Apertura de Caja",
                    Titulo = "1. Fondo Inicial del Turno",
                    Descripcion = "Antes de operar en el sistema, debes declarar el dinero físico con el que inicia la caja para dar vueltos. El sistema sugiere automáticamente el saldo real del último cierre.",
                    Limitaciones = "Es obligatorio tener una sesión de caja abierta para cobrar membresías o registrar ventas.",
                    ObtenerControlObjetivo = () => txtMontoInicial
                },
                new PasoTutorial
                {
                    Modulo = "Apertura de Caja",
                    Titulo = "2. Observaciones de Apertura",
                    Descripcion = "Puedes dejar una nota opcional sobre el estado inicial del turno (por ejemplo: detalle de billetes chicos o novedades recibidas del turno anterior).",
                    Limitaciones = "Esta nota quedará asociada a tu sesión de caja y se conservará junto al cierre.",
                    ObtenerControlObjetivo = () => txtObservaciones
                },
                new PasoTutorial
                {
                    Modulo = "Apertura de Caja",
                    Titulo = "3. Confirmar Apertura de Turno",
                    Descripcion = "Al presionar 'ABRIR CAJA', tu turno quedará activo y entrarás al panel principal donde continuará este recorrido guiado.",
                    Limitaciones = "Cada sesión queda vinculada a tu DNI de usuario para auditoría de movimientos.",
                    ObtenerControlObjetivo = () => btnAbrirCaja
                }
            };

            _tutorialAbrirCaja = new TutorialGuiadoManager(this, pasosApertura)
            {
                PasoInicialGlobal = 1,
                TotalPasosGlobales = 10,
                TextoBotonFinal = "Continuar Tour ➡️",
                EsEtapaIntermedia = true
            };
            _tutorialAbrirCaja.Iniciar();
        }

        private void AplicarTema()
        {
            TemaManager.CargarTema();
            TemaManager.AplicarTemaGlobal(this);

            this.BackColor = TemaManager.FondoPrincipal;
            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            groupBox1.BackColor = TemaManager.FondoSecundario;

            groupBox1.ForeColor = TemaManager.Acento;
            label2.ForeColor = TemaManager.TextoPrincipal;
            label1.ForeColor = TemaManager.TextoPrincipal;
            lblObservaciones.ForeColor = TemaManager.TextoPrincipal;
            label5.ForeColor = TemaManager.Acento;

            Color fondoInputs = TemaManager.FondoElemento;
            Color textoInputs = TemaManager.TextoPrincipal;

            txtMontoInicial.BackColor = fondoInputs;
            txtMontoInicial.ForeColor = textoInputs;
            txtMontoInicial.BorderStyle = BorderStyle.FixedSingle;
            txtMontoInicial.Font = TemaManager.ObtenerFuenteEscalada(txtMontoInicial, 1f, FontStyle.Bold);

            txtObservaciones.BackColor = fondoInputs;
            txtObservaciones.ForeColor = textoInputs;
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Font = TemaManager.ObtenerFuenteEscalada(txtObservaciones, 0f);

            btnAbrirCaja.BackColor = TemaManager.Acento;
            btnAbrirCaja.ForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
            btnAbrirCaja.Font = TemaManager.ObtenerFuenteEscalada(btnAbrirCaja, 1f, FontStyle.Bold);

            lblCerrar.MouseEnter -= LblCerrar_MouseEnter;
            lblCerrar.MouseLeave -= LblCerrar_MouseLeave;
            lblCerrar.MouseEnter += LblCerrar_MouseEnter;
            lblCerrar.MouseLeave += LblCerrar_MouseLeave;

            CompatibilidadUI.SanitizarControlesRecursivo(this);
        }

        private void LblCerrar_MouseEnter(object sender, EventArgs e)
        {
            lblCerrar.BackColor = Color.FromArgb(232, 17, 35);
            lblCerrar.ForeColor = Color.White;
        }

        private void LblCerrar_MouseLeave(object sender, EventArgs e)
        {
            lblCerrar.BackColor = Color.Transparent;
            lblCerrar.ForeColor = TemaManager.TextoSecundario;
        }

        private void CargarUltimoMontoInicial()
        {
            _ultimoMontoCierre = Math.Max(0, cajaRepo.ObtenerUltimoMontoFinal());

            if (_ultimoMontoCierre > 0)
                txtMontoInicial.Text = _ultimoMontoCierre.ToString("#,##0", new CultureInfo("es-AR"));
            else
                txtMontoInicial.Text = "0";
        }

        private void txtMontoInicial_TextChanged(object sender, EventArgs e)
        {
            txtMontoInicial.TextChanged -= txtMontoInicial_TextChanged;

            int offsetDesdeElFinal = txtMontoInicial.Text.Length - txtMontoInicial.SelectionStart;
            string soloNumeros = new string(txtMontoInicial.Text.Where(char.IsDigit).ToArray());

            if (long.TryParse(soloNumeros, out long monto))
            {
                txtMontoInicial.Text = monto.ToString("#,##0", new CultureInfo("es-AR"));
            }
            else
            {
                txtMontoInicial.Text = "";
            }

            int nuevaPosicionCursor = txtMontoInicial.Text.Length - offsetDesdeElFinal;
            txtMontoInicial.SelectionStart = Math.Max(0, nuevaPosicionCursor);

            txtMontoInicial.TextChanged += txtMontoInicial_TextChanged;
        }

        private void iconcerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAbrirCaja_Click(object sender, EventArgs e)
        {
            string soloNumeros = new string(txtMontoInicial.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(SesionUsuario.Dni))
            {
                MessageBox.Show("⚠️ Sesión de usuario inválida. Vuelva a iniciar sesión.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!long.TryParse(soloNumeros, out long montoInicial) || montoInicial < 0)
            {
                MessageBox.Show("⚠️ Por favor ingrese un monto inicial válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoInicial.Focus();
                return;
            }

            CultureInfo culturaAr = new CultureInfo("es-AR");

            if (montoInicial == 0)
            {
                DialogResult respCero = MessageBox.Show(
                    "⚠️ Está por abrir la caja con $ 0 de fondo inicial.\n\n¿Confirma abrir el turno sin efectivo inicial?",
                    "Confirmar Apertura en $ 0",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respCero != DialogResult.Yes)
                {
                    txtMontoInicial.Focus();
                    txtMontoInicial.SelectAll();
                    return;
                }
            }
            else if (_ultimoMontoCierre > 0 && montoInicial != _ultimoMontoCierre)
            {
                DialogResult respDif = MessageBox.Show(
                    $"ℹ️ El último cierre finalizó con $ {_ultimoMontoCierre.ToString("N0", culturaAr)}, pero está abriendo con $ {montoInicial.ToString("N0", culturaAr)}.\n\n¿Confirma abrir la caja con este monto inicial?",
                    "Diferencia con Cierre Anterior",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respDif != DialogResult.Yes)
                {
                    txtMontoInicial.Focus();
                    txtMontoInicial.SelectAll();
                    return;
                }
            }

            btnAbrirCaja.Enabled = false;

            try
            {
                DataTable dtAbierta = cajaRepo.VerificarCajaAbierta();
                if (dtAbierta != null && dtAbierta.Rows.Count > 0)
                {
                    MessageBox.Show(
                        "⚠️ Ya existe una sesión de caja abierta en el sistema.\n\nNo se puede abrir otra caja simultáneamente.",
                        "Caja Ya Abierta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                int idSesion = cajaRepo.AbrirCaja(SesionUsuario.Dni, montoInicial, txtObservaciones.Text);

                if (idSesion > 0)
                {
                    _tutorialAbrirCaja?.Dispose();
                    SesionUsuario.IdSesionCaja = idSesion;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("🚨 No se pudo registrar la apertura de caja en la base de datos.", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Ocurrió un error al abrir la caja:\n{ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnAbrirCaja.Enabled = true;
            }
        }
    }
}