using Control_Gym.Capa_de_datos;
using Control_Gym.ClasesAuxiliares;
using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmCerrarCaja : Form
    {
        private readonly int _idCaja;
        private readonly long _montoTeorico;
        private readonly CajaRepositorio cajaRepo = new CajaRepositorio();
        private readonly CultureInfo _cultureAr = new CultureInfo("es-AR");
        public bool CerrarAplicacionAlFinalizar { get; set; } = true;

        public FrmCerrarCaja(int idCaja, long montoTeorico)
        {
            InitializeComponent();
            _idCaja = idCaja;
            _montoTeorico = montoTeorico;

            ConfigGimnasio.AplicarIconoVentana(this);
            txtMontoReal.MaxLength = 15;

            AplicarTema();
            CargarResumenTeorico();
            ValidarYCalcularDiferencia();

            txtMontoReal.KeyPress += MetodosReutilizables.SoloNumeros_KeyPress;
            this.Load += (s, e) => txtMontoReal.Focus();
        }

        private void AplicarTema()
        {
            TemaManager.CargarTema();
            TemaManager.AplicarTemaGlobal(this);

            this.BackColor = TemaManager.FondoPrincipal;
            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            tableLayoutPanel1.BackColor = Color.Transparent;

            Color colorTexto = TemaManager.TextoPrincipal;
            Color colorSecundario = TemaManager.TextoSecundario;

            label2.ForeColor = colorTexto;
            lblCerrar.ForeColor = colorSecundario;

            GroupBox[] tarjetas = { groupBox1, groupBox2, gbEfectivoEsperado, groupBox3, gbObservaciones };
            foreach (var gb in tarjetas)
            {
                gb.BackColor = TemaManager.FondoSecundario;
                gb.ForeColor = colorTexto;
                gb.Font = TemaManager.ObtenerFuenteEscalada(gb, 0f, FontStyle.Bold);
            }

            panel1.BackColor = Color.Transparent;
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel4.BackColor = Color.Transparent;

            lblEfectivoEsperadoValor.ForeColor = colorTexto;
            lblEfectivoEsperadoValor.Font = TemaManager.ObtenerFuenteEscalada(lblEfectivoEsperadoValor, 2f, FontStyle.Bold);
            lblEfectivoEsperadoSub.ForeColor = colorSecundario;
            lblDiferencia.Font = TemaManager.ObtenerFuenteEscalada(lblDiferencia, 1.5f, FontStyle.Bold);
            lblMensaje.Font = TemaManager.ObtenerFuenteEscalada(lblMensaje, 0.5f, FontStyle.Bold);

            txtMontoReal.BackColor = TemaManager.FondoElemento;
            txtMontoReal.ForeColor = colorTexto;
            txtMontoReal.BorderStyle = BorderStyle.FixedSingle;
            txtMontoReal.Font = TemaManager.ObtenerFuenteEscalada(txtMontoReal, 1f, FontStyle.Bold);

            txtObservaciones.BackColor = TemaManager.FondoElemento;
            txtObservaciones.ForeColor = colorTexto;
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Font = TemaManager.ObtenerFuenteEscalada(txtObservaciones, 0f);

            btnCerrarCaja.BackColor = Color.FromArgb(220, 38, 38);
            btnCerrarCaja.ForeColor = Color.White;
            btnCerrarCaja.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnCerrarCaja.Font = TemaManager.ObtenerFuenteEscalada(btnCerrarCaja, 1f, FontStyle.Bold);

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

        private void CargarResumenTeorico()
        {
            lblEfectivoEsperadoValor.Text = $"$ {_montoTeorico.ToString("N0", _cultureAr)}";
        }

        private void txtMontoReal_TextChanged(object sender, EventArgs e)
        {
            txtMontoReal.TextChanged -= txtMontoReal_TextChanged;

            int offsetDesdeElFinal = txtMontoReal.Text.Length - txtMontoReal.SelectionStart;
            string rawText = Regex.Replace(txtMontoReal.Text, @"[^\d]", "");

            if (long.TryParse(rawText, out long valor))
            {
                txtMontoReal.Text = valor.ToString("N0", _cultureAr);
            }
            else
            {
                txtMontoReal.Text = "";
            }

            int nuevaPosicionCursor = txtMontoReal.Text.Length - offsetDesdeElFinal;
            txtMontoReal.SelectionStart = Math.Max(0, nuevaPosicionCursor);

            txtMontoReal.TextChanged += txtMontoReal_TextChanged;

            ValidarYCalcularDiferencia();
        }

        private void ValidarYCalcularDiferencia()
        {
            string rawText = Regex.Replace(txtMontoReal.Text, @"[^\d]", "");

            Color colorNormal = TemaManager.TextoPrincipal;
            Color colorVerde = TemaManager.EsModoOscuro
                ? Color.FromArgb(16, 185, 129)
                : Color.FromArgb(22, 163, 74);
            Color colorAdvertencia = TemaManager.EsModoOscuro
                ? Color.FromArgb(245, 158, 11)
                : Color.FromArgb(217, 119, 6);
            Color colorError = TemaManager.EsModoOscuro
                ? Color.FromArgb(248, 113, 113)
                : Color.FromArgb(220, 38, 38);

            if (!long.TryParse(rawText, out long montoReal))
            {
                lblMensaje.Text = "INGRESE UN MONTO";
                lblMensaje.ForeColor = colorAdvertencia;
                lblDiferencia.Text = "$ 0";
                lblDiferencia.ForeColor = colorNormal;
                return;
            }

            long diferencia = montoReal - _montoTeorico;

            if (diferencia == 0)
            {
                lblMensaje.Text = "CAJA CUADRADA";
                lblMensaje.ForeColor = colorVerde;
                lblDiferencia.Text = "$ 0";
                lblDiferencia.ForeColor = colorVerde;
            }
            else if (diferencia > 0)
            {
                lblMensaje.Text = "SOBRANTE";
                lblMensaje.ForeColor = colorVerde;
                lblDiferencia.Text = $"+ ${diferencia.ToString("N0", _cultureAr)}";
                lblDiferencia.ForeColor = colorVerde;
            }
            else
            {
                lblMensaje.Text = "FALTANTE";
                lblMensaje.ForeColor = colorError;
                lblDiferencia.Text = $"- ${Math.Abs(diferencia).ToString("N0", _cultureAr)}";
                lblDiferencia.ForeColor = colorError;
            }
        }

        private void iconcerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCerrarCaja_Click(object sender, EventArgs e)
        {
            if (_idCaja <= 0)
            {
                MessageBox.Show("🚨 No se encontró una sesión de caja válida para cerrar.", "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string rawText = Regex.Replace(txtMontoReal.Text, @"[^\d]", "");

            if (!long.TryParse(rawText, out long montoReal) || montoReal < 0)
            {
                MessageBox.Show("⚠️ Por favor, ingrese un monto real en efectivo válido.", "Monto Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoReal.Focus();
                return;
            }

            long diferencia = montoReal - _montoTeorico;
            string observaciones = txtObservaciones.Text.Trim();

            if (diferencia != 0 && string.IsNullOrWhiteSpace(observaciones))
            {
                string tipoDif = diferencia > 0 ? "SOBRANTE" : "FALTANTE";
                MessageBox.Show(
                    $"⚠️ Existe un {tipoDif} de {lblDiferencia.Text} respecto al efectivo esperado.\n\nPor control contable, debe detallar el motivo en el campo 'Observaciones' antes de cerrar la caja.",
                    "Observación Obligatoria por Diferencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtObservaciones.Focus();
                return;
            }

            string resumenConfirmacion =
                $"📋 RESUMEN DE ARQUEO DE CAJA\n\n" +
                $"• Efectivo esperado: $ {_montoTeorico.ToString("N0", _cultureAr)}\n" +
                $"• Efectivo real contado: $ {montoReal.ToString("N0", _cultureAr)}\n" +
                $"• Resultado: {lblMensaje.Text} ({lblDiferencia.Text})\n\n" +
                "Al confirmar, se cerrará definitivamente el turno y se saldrá del sistema.\n\n¿Desea continuar?";

            if (MessageBox.Show(resumenConfirmacion, "Confirmar Cierre de Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnCerrarCaja.Enabled = false;

            try
            {
                bool exito = cajaRepo.CerrarCaja(_idCaja, _montoTeorico, montoReal, observaciones);

                if (exito)
                {
                    SesionUsuario.IdSesionCaja = 0;
                    MessageBox.Show(
                        CerrarAplicacionAlFinalizar
                            ? "✨ Caja cerrada correctamente. ¡Hasta luego!"
                            : "✨ Caja cerrada correctamente.",
                        "Cierre Exitoso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    if (CerrarAplicacionAlFinalizar)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("🚨 No se pudo guardar el cierre de caja en la base de datos.", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Ocurrió un error al cerrar la caja:\n{ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnCerrarCaja.Enabled = true;
            }
        }
    }
}