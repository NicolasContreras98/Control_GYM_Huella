using Control_Gym.Capa_de_datos;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmAgregarCliente : Form
    {
        /* ===================================================== */
        /* 1) CAMPOS Y PROPIEDADES                               */
        /* ===================================================== */

        private readonly ClienteRepositorio _clienteRepo = new ClienteRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        public string DniCliente
        {
            get { return txtDniCliente.Text.Trim().ToUpperInvariant(); }
            set { txtDniCliente.Text = (value ?? string.Empty).Trim().ToUpperInvariant(); }
        }

        public string Nombre
        {
            get { return txtNombre.Text.Trim(); }
            set { txtNombre.Text = value; }
        }

        public string Apellido
        {
            get { return txtApellido.Text.Trim(); }
            set { txtApellido.Text = value; }
        }

        public string Telefono
        {
            get { return txtTelefono.Text.Trim(); }
            set { txtTelefono.Text = value; }
        }

        public string Domicilio
        {
            get { return txtDomicilio.Text.Trim(); }
            set { txtDomicilio.Text = value; }
        }

        public string Email
        {
            get { return txtEmail.Text.Trim(); }
            set { txtEmail.Text = value; }
        }

        /* ===================================================== */
        /* 2) CONSTRUCTORES                                      */
        /* ===================================================== */

        public FrmAgregarCliente() : this(string.Empty)
        {
        }

        public FrmAgregarCliente(string dni_cliente)
        {
            InitializeComponent();
            ConfigGimnasio.AplicarIconoVentana(this);

            txtDniCliente.MaxLength = 20;

            ConfigurarBarraTitulo();
            ConfigurarValidacionEnVivo();
            ConfigurarLeyendaValidacion();

            TemaManager.CargarTema();
            TemaManager.AplicarTemaGlobal(this);
            AplicarTemaLocal();

            if (!string.IsNullOrWhiteSpace(dni_cliente))
            {
                txtDniCliente.Text = dni_cliente.Trim().ToUpperInvariant();
            }

            _validador.ValidarTodo(out _);
        }

        /* ===================================================== */
        /* 3) CONFIGURACIÓN DE INTERFAZ Y VALIDACIÓN             */
        /* ===================================================== */

        private void ConfigurarBarraTitulo()
        {
            lblMinimizar.MouseEnter += (s, e) => lblMinimizar.BackColor = Color.FromArgb(40, Color.White);
            lblMinimizar.MouseLeave += (s, e) => lblMinimizar.BackColor = Color.Transparent;

            lblCerrar.MouseEnter += (s, e) =>
            {
                lblCerrar.BackColor = Color.FromArgb(220, 53, 69);
                lblCerrar.ForeColor = Color.White;
            };
            lblCerrar.MouseLeave += (s, e) =>
            {
                lblCerrar.BackColor = Color.Transparent;
                lblCerrar.ForeColor = TemaManager.TextoSecundario;
            };

            MouseEventHandler arrastrar = (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0x112, 0xf012, 0);
                }
            };

            BarraTitulo.MouseDown += arrastrar;
            lblTitulo.MouseDown += arrastrar;
        }

        private void AplicarTemaLocal()
        {
            this.BackColor = TemaManager.FondoPrincipal;
            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            pnlPie.BackColor = TemaManager.FondoSecundario;
            groupBox1.BackColor = TemaManager.FondoSecundario;
            groupBox1.ForeColor = TemaManager.TextoPrincipal;

            lblTitulo.ForeColor = TemaManager.TextoPrincipal;
            lblMinimizar.ForeColor = TemaManager.TextoPrincipal;
            lblCerrar.ForeColor = TemaManager.TextoSecundario;
            lblLeyendaValidacion.ForeColor = TemaManager.TextoPrincipal;

            btnAgregarCliente.BackColor = TemaManager.Acento;
            btnAgregarCliente.ForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);

            _validador.ReaplicarColoresTema();
        }

        private void ConfigurarValidacionEnVivo()
        {
            // Campos obligatorios: Rojo (pendiente / inválido / duplicado) -> Verde (OK)
            _validador.RegistrarDni(
                txtDniCliente,
                esDuplicado: v => _clienteRepo.ExisteDni(v),
                mensajeDuplicado: "⚠️ Ya existe un cliente registrado con este documento."
            );

            _validador.RegistrarCampo(
                txtNombre,
                obligatorio: true,
                validadorFormato: v => v.Length >= 2,
                mensajeFormatoInvalido: "👤 El nombre es obligatorio (mínimo 2 caracteres)."
            );

            _validador.RegistrarCampo(
                txtApellido,
                obligatorio: true,
                validadorFormato: v => v.Length >= 2,
                mensajeFormatoInvalido: "👥 El apellido es obligatorio (mínimo 2 caracteres)."
            );

            // Campos opcionales: Gris (vacío) -> Verde (OK) / Rojo (formato inválido o duplicado)
            _validador.RegistrarCampo(
                txtTelefono,
                obligatorio: false,
                validadorFormato: v => v.Length >= 7 && v.All(char.IsDigit),
                mensajeFormatoInvalido: "📱 Ingresa un número de teléfono válido (mínimo 7 dígitos)."
            );

            _validador.RegistrarCampo(
                txtDomicilio,
                obligatorio: false,
                validadorFormato: v => v.Length >= 4,
                mensajeFormatoInvalido: "🏠 El domicilio debe tener al menos 4 caracteres."
            );

            _validador.RegistrarCampo(
                txtEmail,
                obligatorio: false,
                validadorFormato: v => v.Contains("@") && v.Contains(".") && v.Length >= 5,
                mensajeFormatoInvalido: "📧 Ingresa un correo electrónico válido (ej: cliente@correo.com).",
                esDuplicado: v => _clienteRepo.ExisteEmail(v),
                mensajeDuplicado: "⚠️ Este correo electrónico ya pertenece a otro cliente."
            );

            _validador.ConfigurarModo(ModoValidacionModal.Creacion);
        }

        private void ConfigurarLeyendaValidacion()
        {
            lblLeyendaValidacion.Tag = null;
            string tramo1 = "      Obligatorio pendiente     •     ";
            string tramo2 = "      Dato válido (OK)     •     ";
            lblLeyendaValidacion.Text = $"{tramo1}{tramo2}      Campo opcional";

            lblLeyendaValidacion.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int y = (lblLeyendaValidacion.Height - 10) / 2;

                // Círculo Rojo: Obligatorio
                using (var brushRojo = new SolidBrush(Color.FromArgb(220, 53, 69)))
                    e.Graphics.FillEllipse(brushRojo, 2, y, 10, 10);

                // Círculo Verde: OK
                float xVerde = TextRenderer.MeasureText(e.Graphics, tramo1, lblLeyendaValidacion.Font).Width - 4;
                using (var brushVerde = new SolidBrush(Color.FromArgb(22, 163, 74)))
                    e.Graphics.FillEllipse(brushVerde, xVerde, y, 10, 10);

                // Círculo Gris: Opcional
                float xGris = TextRenderer.MeasureText(e.Graphics, tramo1 + tramo2, lblLeyendaValidacion.Font).Width - 6;
                using (var brushGris = new SolidBrush(Color.FromArgb(148, 163, 184)))
                    e.Graphics.FillEllipse(brushGris, xGris, y, 10, 10);
            };
        }

        /* ===================================================== */
        /* 4) EVENTOS DE CONTROLES                               */
        /* ===================================================== */

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            if (!_validador.ValidarTodo(out string mensajeError))
            {
                MessageBox.Show($"⚠️ {mensajeError}", "📋 Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_clienteRepo.Guardar(DniCliente, Nombre, Apellido, Telefono, Domicilio, Email))
                {
                    MessageBox.Show("✅ Cliente registrado exitosamente.", "🎉 Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("🚨 No se pudo registrar el cliente en la base de datos.", "❌ Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al registrar el cliente: {ex.Message}", "❌ Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lblMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void lblCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FormatearNombres_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && !string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt.Text.Trim().ToLower());
            }
        }

        private void txtDniCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
                return;
            }

            if (!char.IsControl(e.KeyChar) && txtDniCliente.Text.Length >= 20 && txtDniCliente.SelectionLength == 0)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}