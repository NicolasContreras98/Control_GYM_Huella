using Control_Gym.Capa_de_datos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmConfiguracionInicial : Form
    {
        private readonly ConfiguracionInicialRepositorio _repo = new ConfiguracionInicialRepositorio();
        private readonly ValidadorCamposModal _validadorPaso1 = new ValidadorCamposModal();
        private readonly ValidadorCamposModal _validadorPaso2 = new ValidadorCamposModal();
        private int _pasoActual = 1;

        public bool IniciarTutorialAlFinalizar { get; private set; } = false;
        public string DniAdministradorCreado { get; private set; } = string.Empty;
        public string EmailAdministradorCreado { get; private set; } = "";

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);
        private object _valorCeldaAnterior;

        public FrmConfiguracionInicial()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);

            txtDni.MaxLength = 20;
            txtHardwareIdEquipo.Text = LicenciaManager.ObtenerHardwareIdEquipo();

            CargarLogo();
            ConfigurarBarraTitulo();
            ConfigurarValidacionEnVivo();
            CargarDatosDinamicosIniciales();

            TemaManager.AplicarTemaGlobal(this);
            ConfigurarEdicionGrillaPlanes();

            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            lblMinimizar.ForeColor = TemaManager.TextoPrincipal;
            lblCerrar.ForeColor = TemaManager.TextoSecundario;
            picFoto.BackColor = TemaManager.FondoElemento;
            txtHardwareIdEquipo.BackColor = TemaManager.FondoElemento;
            txtHardwareIdEquipo.ForeColor = TemaManager.TextoPrincipal;
            dtpFechaNac.AplicarColoresTema();

            _validadorPaso1.ReaplicarColoresTema();
            _validadorPaso2.ReaplicarColoresTema();
            MostrarPaso(1);

            ConfigurarLeyendaEstado(
                lblLeyendaPaso1,
                "Licencia oficial pendiente de activación",
                "Licencia válida para continuar",
                Color.FromArgb(245, 158, 11) // Ámbar
            );

            ConfigurarLeyendaEstado(
                lblLeyendaValidacion,
                "Campos o foto obligatorios pendientes",
                "Datos válidos para continuar",
                Color.FromArgb(220, 53, 69) // Rojo
            );

            lblEstadoFoto.Text = "📷 Selecciona una fotografía de perfil.";
            lblEstadoFoto.ForeColor = TemaManager.TextoSecundario;
            _validadorPaso2.RevalidarControl(pnlMarcoFoto);
        }

        private void CargarUsuarioGenericoInicial()
        {
            // Paso 1: Licencia base
            txtClaveLicenciaInicial.Text = "CGYM-TWVuc3VhbHwyMDI2MTEyM3wyMDI2MTIyM3w1QTVEQ0VDNS03NjNELTQyMUQtOEQyOS1DNTMyN0ZBRDc1RUY=.nPr5JfB1LmpuqxtUw6AUus4XTPNFKTaRrMyL07lHcbp8KSHA1IN6H6MwTNcNlceN45VDVM9Z9I2beDkvMnqTPrz/1jDQmhKp/te+bUosv230GWW+Ho4s1i+drR7yGjnCrL5Y77hHoLcmqQzutwmkO3zbx8bnQHJUl6OBXM4hNxM=";
            _validadorPaso1.RevalidarControl(txtClaveLicenciaInicial);

            // Paso 2: Usuario Administrador Genérico listo para configuración inicial
            txtDni.Text = "12345678";
            txtNombre.Text = "Admin";
            txtApellido.Text = "General";
            txtEmail.Text = "admin@controlgym.com";
            txtTelefono.Text = "3815000000";
            txtDomicilio.Text = "San Miguel de Tucumán";
            txtPassword.Text = "Admin123";
            txtConfirmarPass.Text = "Admin123";

            Bitmap avatar = new Bitmap(200, 200);
            using (Graphics g = Graphics.FromImage(avatar))
            {
                g.Clear(TemaManager.Acento);
                using (Font f = new Font("Segoe UI", 48F, FontStyle.Bold))
                using (Brush b = new SolidBrush(TemaManager.ColorTextoContraste(TemaManager.Acento)))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("AG", f, b, new RectangleF(0, 0, 200, 200), sf);
                }
            }
            picFoto.Image = avatar;
            lblEstadoFoto.Text = "✅ Avatar genérico listo (puedes cambiar la foto).";
            _validadorPaso2.RevalidarControl(pnlMarcoFoto);
        }

        private void ConfigurarEdicionGrillaPlanes()
        {
            dgvPlanes.ReadOnly = false;
            colPlan.ReadOnly = false;
            colPrecio.ReadOnly = false;
            colDias.ReadOnly = false;
            dgvPlanes.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;

            dgvPlanes.CellBeginEdit += (s, e) =>
            {
                _valorCeldaAnterior = dgvPlanes.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            };

            dgvPlanes.CellEndEdit += (s, e) =>
            {
                var fila = dgvPlanes.Rows[e.RowIndex];
                var celda = fila.Cells[e.ColumnIndex];
                string texto = celda.Value?.ToString().Trim() ?? "";

                if (e.ColumnIndex == colPlan.Index)
                {
                    if (string.IsNullOrWhiteSpace(texto))
                    {
                        celda.Value = _valorCeldaAnterior;
                        return;
                    }

                    foreach (DataGridViewRow r in dgvPlanes.Rows)
                    {
                        if (r.Index != e.RowIndex &&
                            string.Equals(r.Cells["colPlan"].Value?.ToString(), texto, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("⚠️ Ya existe otro plan con ese nombre.", "Plan duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            celda.Value = _valorCeldaAnterior;
                            return;
                        }
                    }
                    celda.Value = texto;
                }
                else if (e.ColumnIndex == colPrecio.Index)
                {
                    string soloDigitos = new string(texto.Where(char.IsDigit).ToArray());
                    if (long.TryParse(soloDigitos, out long nuevoPrecio) && nuevoPrecio > 0)
                        celda.Value = nuevoPrecio;
                    else
                        celda.Value = _valorCeldaAnterior;
                }
                else if (e.ColumnIndex == colDias.Index)
                {
                    string soloDigitos = new string(texto.Where(char.IsDigit).ToArray());
                    if (int.TryParse(soloDigitos, out int nuevosDias) && nuevosDias >= 1 && nuevosDias <= 3650)
                        celda.Value = nuevosDias;
                    else
                        celda.Value = _valorCeldaAnterior;
                }
            };
        }

        private void ConfigurarLeyendaEstado(Label lbl, string textoPendiente, string textoValido, Color colorPendiente)
        {
            lbl.Tag = null;
            lbl.ForeColor = TemaManager.TextoPrincipal;
            string prefijo = $"      {textoPendiente}     •     ";
            lbl.Text = $"{prefijo}      {textoValido}";

            lbl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int y = (lbl.Height - 10) / 2;

                using (var brushPendiente = new SolidBrush(colorPendiente))
                    e.Graphics.FillEllipse(brushPendiente, 2, y, 10, 10);

                float xSegundoCirculo = TextRenderer.MeasureText(e.Graphics, prefijo, lbl.Font).Width - 4;
                using (var brushValida = new SolidBrush(Color.FromArgb(22, 163, 74)))
                    e.Graphics.FillEllipse(brushValida, xSegundoCirculo, y, 10, 10);
            };
        }

        private void CargarLogo()
        {
            ConfigGimnasio.CargarLogo(
                roundedPictureBox1,
                anchoMax: 120,
                altoMax: 45, // 120x45 (8:3 exacto)
                centrarHorizontal: false,
                posX: 24,
                posY: 9,
                escucharCambios: true
            );
        }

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
            roundedPictureBox1.MouseDown += arrastrar;
        }

        private void ConfigurarValidacionEnVivo()
        {
            // Validación Paso 1: Licencia Oficial
            _validadorPaso1.RegistrarCampo(
                txtClaveLicenciaInicial,
                obligatorio: true,
                validadorFormato: v =>
                {
                    string limpia = v.Trim();
                    if (!limpia.StartsWith("CGYM-")) return false;
                    return LicenciaManager.ValidarClaveLicencia(limpia).EsValida;
                },
                mensajeFormatoInvalido: "Debes ingresar una Clave de Licencia oficial (CGYM-...) válida para este equipo."
            );
            _validadorPaso1.ConfigurarModo(ModoValidacionModal.Creacion);

            // Validación Paso 2: Datos del Administrador
            _validadorPaso2.RegistrarDni(
                txtDni,
                esDuplicado: v => _repo.ExisteDniPerfil(v),
                mensajeDuplicado: "⚠️ Este documento ya pertenece a un perfil registrado."
            );

            _validadorPaso2.RegistrarCampo(
                txtNombre,
                obligatorio: true,
                validadorFormato: v => v.Length >= 2,
                mensajeFormatoInvalido: "Ingresa un nombre válido."
            );

            _validadorPaso2.RegistrarCampo(
                txtApellido,
                obligatorio: true,
                validadorFormato: v => v.Length >= 2,
                mensajeFormatoInvalido: "Ingresa un apellido válido."
            );

            _validadorPaso2.RegistrarCampo(
                txtEmail,
                obligatorio: true,
                validadorFormato: v => v.Contains("@") && v.Contains(".") && v.Length >= 5,
                mensajeFormatoInvalido: "Ingresa un correo electrónico válido.",
                esDuplicado: v => _repo.ExisteEmailPerfil(v),
                mensajeDuplicado: "⚠️ Este correo electrónico ya está en uso."
            );

            _validadorPaso2.RegistrarCampo(
                txtTelefono,
                obligatorio: false,
                validadorFormato: v => v.Length >= 7 && v.All(char.IsDigit),
                mensajeFormatoInvalido: "Ingresa un número de teléfono válido (solo dígitos)."
            );

            _validadorPaso2.RegistrarCampo(
                txtDomicilio,
                obligatorio: true,
                validadorFormato: v => v.Length >= 4,
                mensajeFormatoInvalido: "Ingresa el domicilio."
            );

            _validadorPaso2.RegistrarCampo(
                txtPassword,
                obligatorio: true,
                validadorFormato: v => v.Length >= 6 && v.Any(char.IsLetter) && v.Any(char.IsDigit),
                mensajeFormatoInvalido: "La contraseña debe tener al menos 6 caracteres e incluir al menos una letra y un número."
            );

            _validadorPaso2.RegistrarCampo(
                txtConfirmarPass,
                obligatorio: true,
                validadorFormato: v => v.Length >= 6 && v == txtPassword.Text,
                mensajeFormatoInvalido: "Las contraseñas no coinciden o tienen menos de 6 caracteres."
            );

            _validadorPaso2.RegistrarCampoPersonalizado(
                pnlMarcoFoto,
                validadorPersonalizado: () => picFoto.Image != null,
                mensajeInvalido: "Debes cargar una fotografía de perfil obligatoria para el administrador."
            );

            _validadorPaso2.ConfigurarModo(ModoValidacionModal.Creacion);
        }

        private void CargarDatosDinamicosIniciales()
        {
            dgvPlanes.Columns["colPrecio"].DefaultCellStyle.Format = "N0";
            dgvPlanes.Rows.Clear();
            dgvPlanes.Rows.Add("MES", 25000L, 30);

            for (int i = 0; i < clbRubros.Items.Count; i++)
                clbRubros.SetItemChecked(i, false);
        }

        private void BtnCargarFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp", Title = "Seleccionar Fotografía del Administrador" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Image imgTemp = Image.FromFile(ofd.FileName))
                    {
                        picFoto.Image = new Bitmap(imgTemp);
                    }
                    lblEstadoFoto.Text = "✅ Fotografía cargada correctamente.";
                    lblEstadoFoto.ForeColor = TemaManager.EsModoOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
                    _validadorPaso2.RevalidarControl(pnlMarcoFoto);
                }
            }
        }

        private byte[] ObtenerBytesFoto()
        {
            if (picFoto.Image == null) return null;

            int maxLado = 300;
            int ancho = picFoto.Image.Width;
            int alto = picFoto.Image.Height;

            if (ancho > maxLado || alto > maxLado)
            {
                double escala = Math.Min((double)maxLado / ancho, (double)maxLado / alto);
                ancho = (int)(ancho * escala);
                alto = (int)(alto * escala);
            }

            using (Bitmap bmpReducido = new Bitmap(ancho, alto))
            using (Graphics g = Graphics.FromImage(bmpReducido))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(picFoto.Image, 0, 0, ancho, alto);

                using (MemoryStream ms = new MemoryStream())
                {
                    bmpReducido.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }

        private void lblMinimizar_Click(object sender, EventArgs e) => this.WindowState = FormWindowState.Minimized;

        private void lblCerrar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("❓ ¿Está seguro de que desea salir de la configuración inicial?", "Confirmación de salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void txtDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
                return;
            }

            if (!char.IsControl(e.KeyChar) && txtDni.Text.Length >= 20 && txtDni.SelectionLength == 0)
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void txtTelefono_Enter(object sender, EventArgs e) => MetodosReutilizables.MoverCursorAlInicio(txtTelefono);

        private void FormatearNombres_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && !string.IsNullOrWhiteSpace(txt.Text))
                txt.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt.Text.Trim().ToLower());
        }

        private void txtPrecioPlan_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void txtPrecioPlan_TextChanged(object sender, EventArgs e) => txtPrecioPlan.FormatearTextoAMiles("$");

        private void BtnAgregarPlan_Click(object sender, EventArgs e)
        {
            string nombre = txtNombrePlan.Text.Trim();
            long precio = txtPrecioPlan.ObtenerMontoEntero();
            int dias = (int)nudDiasPlan.Value;

            if (string.IsNullOrEmpty(nombre) || precio <= 0)
            {
                MessageBox.Show("⚠️ Ingresa un nombre y un precio válido mayor a $ 0.", "Dato incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow r in dgvPlanes.Rows)
            {
                if (string.Equals(r.Cells["colPlan"].Value?.ToString(), nombre, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("⚠️ Ya agregaste un plan con ese nombre.", "Plan duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            dgvPlanes.Rows.Add(nombre, precio, dias);
            txtNombrePlan.Clear();
            txtPrecioPlan.Clear();
            txtNombrePlan.Focus();
        }

        private void BtnQuitarPlan_Click(object sender, EventArgs e)
        {
            if (dgvPlanes.SelectedRows.Count > 0)
                dgvPlanes.Rows.RemoveAt(dgvPlanes.SelectedRows[0].Index);
            else if (dgvPlanes.CurrentRow != null) dgvPlanes.Rows.RemoveAt(dgvPlanes.CurrentRow.Index);
        }

        private void BtnAgregarRubro_Click(object sender, EventArgs e)
        {
            string r = txtNuevoRubro.Text.Trim();
            if (!string.IsNullOrEmpty(r))
            {
                clbRubros.Items.Add(r, true);
                txtNuevoRubro.Clear();
            }
        }

        private void BtnAnterior_Click(object sender, EventArgs e) => MostrarPaso(_pasoActual - 1);

        private void MostrarPaso(int paso)
        {
            _pasoActual = paso;
            pnlPaso1.Visible = (paso == 1);
            pnlPaso2.Visible = (paso == 2);
            pnlPaso3.Visible = (paso == 3);
            pnlPaso4.Visible = (paso == 4);

            btnAnterior.Visible = (paso > 1);
            btnAnterior.Enabled = (paso > 1);

            if (paso == 1)
            {
                lblTituloPaso.Text = "Paso 1 de 4 — Activación de Licencia del Sistema";
                lblSubtituloPaso.Text = "Copia el ID de tu equipo, solicita tu clave oficial y pégala abajo para activar Control Gym.";
                btnSiguiente.Text = "Siguiente ➡️";
                btnSiguiente.Width = 210;
                btnSiguiente.Tag = "Primario";
            }
            else if (paso == 2)
            {
                lblTituloPaso.Text = "Paso 2 de 4 — Cuenta del Administrador";
                lblSubtituloPaso.Text = "Crea tu usuario dueño/administrador con acceso total al sistema (ingresarás con tu correo y contraseña).";
                btnSiguiente.Text = "Siguiente ➡️";
                btnSiguiente.Width = 210;
                btnSiguiente.Tag = "Primario";
            }
            else if (paso == 3)
            {
                lblTituloPaso.Text = "Paso 3 de 4 — Planes de Membresía";
                lblSubtituloPaso.Text = "Define los abonos iniciales que ofrecerás a tus socios.";
                btnSiguiente.Text = "Siguiente ➡️";
                btnSiguiente.Width = 210;
                btnSiguiente.Tag = "Primario";
            }
            else
            {
                lblTituloPaso.Text = "Paso 4 de 4 — Categorías de Productos y Tutorial";
                lblSubtituloPaso.Text = "Finaliza la puesta en marcha y elige si deseas iniciar el recorrido guiado.";
                btnSiguiente.Text = "✅ FINALIZAR Y ENTRAR";
                btnSiguiente.Width = 265;
                btnSiguiente.Tag = "Exito";
            }

            TemaManager.AplicarTemaAControl(btnSiguiente);
        }

        private void BtnSiguiente_Click(object sender, EventArgs e)
        {
            if (_pasoActual == 1)
            {
                if (!_validadorPaso1.ValidarTodo(out string mensajeError))
                {
                    MessageBox.Show($"⚠️ {mensajeError}", "Validación de Licencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MostrarPaso(2);
            }
            else if (_pasoActual == 2)
            {
                if (!_validadorPaso2.ValidarTodo(out string mensajeError))
                {
                    MessageBox.Show($"⚠️ {mensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MostrarPaso(3);
            }
            else if (_pasoActual == 3)
            {
                if (dgvPlanes.Rows.Count == 0)
                {
                    MessageBox.Show("⚠️ Agrega al menos un tipo de membresía para poder inscribir socios.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MostrarPaso(4);
            }
            else
            {
                FinalizarConfiguracion();
            }
        }

        private async void FinalizarConfiguracion()
        {
            btnSiguiente.Enabled = false;
            btnAnterior.Enabled = false;
            string textoAnterior = btnSiguiente.Text;
            btnSiguiente.Text = "⏳ Guardando...";
            Cursor = Cursors.WaitCursor;

            try
            {
                string dni = txtDni.Text.Trim().ToUpperInvariant();
                string passPlano = txtPassword.Text;
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();
                string telefono = txtTelefono.Text.Trim();
                DateTime fechaNac = dtpFechaNac.Value.Date;
                string domicilio = txtDomicilio.Text.Trim();
                string email = txtEmail.Text.Trim();
                string claveOficial = txtClaveLicenciaInicial.Text.Trim();
                byte[] fotoBytes = ObtenerBytesFoto();

                var listaPlanes = new List<(string Nombre, long Precio, int Dias)>();
                foreach (DataGridViewRow r in dgvPlanes.Rows)
                {
                    listaPlanes.Add((
                        r.Cells["colPlan"].Value.ToString(),
                        Convert.ToInt64(r.Cells["colPrecio"].Value),
                        Convert.ToInt32(r.Cells["colDias"].Value)
                    ));
                }

                var listaRubros = new List<string>();
                foreach (var item in clbRubros.CheckedItems)
                    listaRubros.Add(item.ToString());

                bool guardado = await Task.Run(() =>
                {
                    string hash = BCrypt.Net.BCrypt.HashPassword(passPlano);
                    bool ok = _repo.GuardarConfiguracionInicial(
                        dni, nombre, apellido, telefono, fechaNac, domicilio, email, hash, fotoBytes, listaPlanes, listaRubros
                    );

                    if (ok)
                    {
                        DatosLicencia datosLic = LicenciaManager.ValidarClaveLicencia(claveOficial);
                        if (datosLic.EsValida)
                            new LoginRepositorio().RenovarClaveLicencia(dni, claveOficial, datosLic);
                    }
                    return ok;
                });

                if (guardado)
                {
                    DniAdministradorCreado = dni;
                    EmailAdministradorCreado = email;
                    IniciarTutorialAlFinalizar = chkIniciarTutorial.Checked;
                    TutorialGuiadoManager.TutorialActivoEnCurso = chkIniciarTutorial.Checked;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 {ex.Message}", "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnSiguiente.Enabled = true;
                    btnAnterior.Enabled = (_pasoActual > 1);
                    btnSiguiente.Text = textoAnterior;
                    Cursor = Cursors.Default;
                }
            }
        }

        private async void BtnCopiarHwid_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHardwareIdEquipo.Text)) return;

            Clipboard.SetText(txtHardwareIdEquipo.Text.Trim());
            string textoOriginal = btnCopiarHwid.Text;
            btnCopiarHwid.Text = "✅ ¡Copiado!";
            await Task.Delay(1500);
            if (!IsDisposed) btnCopiarHwid.Text = textoOriginal;
        }

        private void BtnPegarClaveInicial_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                txtClaveLicenciaInicial.Text = Clipboard.GetText().Trim();
                txtClaveLicenciaInicial.Focus();
            }
            else
            {
                MessageBox.Show("⚠️ El portapapeles no contiene texto.", "Portapapeles vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TxtClaveLicenciaInicial_TextChanged(object sender, EventArgs e)
        {
            string clave = txtClaveLicenciaInicial.Text.Trim();
            if (string.IsNullOrWhiteSpace(clave))
            {
                lblEstadoLicenciaInicial.Text = "⚠️ Pega tu clave oficial para habilitar el siguiente paso.";
                lblEstadoLicenciaInicial.ForeColor = TemaManager.TextoSecundario;
                return;
            }

            DatosLicencia res = LicenciaManager.ValidarClaveLicencia(clave);
            if (res.EsValida)
            {
                lblEstadoLicenciaInicial.Text = $"✅ Licencia válida: Plan {res.Plan} (Válida hasta: {res.FechaExpiracion:dd/MM/yyyy})";
                lblEstadoLicenciaInicial.ForeColor = TemaManager.EsModoOscuro ? Color.FromArgb(74, 222, 128) : Color.DarkGreen;
            }
            else
            {
                lblEstadoLicenciaInicial.Text = $"❌ {res.MensajeError}";
                lblEstadoLicenciaInicial.ForeColor = Color.FromArgb(220, 53, 69);
            }
        }
    }
}