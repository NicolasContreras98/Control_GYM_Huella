using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static Control_Gym.TemaManager;

namespace Control_Gym
{
    public enum ModoValidacionModal
    {
        Creacion,
        Edicion,
        SoloLectura
    }

    public class PrefijoPaisItem
    {
        public string Codigo { get; set; }
        public string Pais { get; set; }
        public string Bandera { get; set; }
        public string Display => $"{Bandera} {Codigo}  ({Pais})";

        public PrefijoPaisItem(string bandera, string codigo, string pais)
        {
            Bandera = bandera;
            Codigo = codigo;
            Pais = pais;
        }
    }

    public static class PrefijosTelefonicos
    {
        public static readonly List<PrefijoPaisItem> Lista = new List<PrefijoPaisItem>
        {
            new PrefijoPaisItem("🇦🇷", "+54", "Argentina"),
            new PrefijoPaisItem("🇧🇴", "+591", "Bolivia"),
            new PrefijoPaisItem("🇧🇷", "+55", "Brasil"),
            new PrefijoPaisItem("🇨🇱", "+56", "Chile"),
            new PrefijoPaisItem("🇨🇴", "+57", "Colombia"),
            new PrefijoPaisItem("🇨🇷", "+506", "Costa Rica"),
            new PrefijoPaisItem("🇨🇺", "+53", "Cuba"),
            new PrefijoPaisItem("🇪🇨", "+593", "Ecuador"),
            new PrefijoPaisItem("🇸🇻", "+503", "El Salvador"),
            new PrefijoPaisItem("🇬🇹", "+502", "Guatemala"),
            new PrefijoPaisItem("🇭🇳", "+504", "Honduras"),
            new PrefijoPaisItem("🇲🇽", "+52", "México"),
            new PrefijoPaisItem("🇳🇮", "+505", "Nicaragua"),
            new PrefijoPaisItem("🇵🇦", "+507", "Panamá"),
            new PrefijoPaisItem("🇵🇾", "+595", "Paraguay"),
            new PrefijoPaisItem("🇵🇪", "+51", "Perú"),
            new PrefijoPaisItem("🇵🇷", "+1787", "Puerto Rico"),
            new PrefijoPaisItem("🇵🇷", "+1939", "Puerto Rico (939)"),
            new PrefijoPaisItem("🇩🇴", "+1809", "Rep. Dominicana"),
            new PrefijoPaisItem("🇩🇴", "+1829", "Rep. Dominicana (829)"),
            new PrefijoPaisItem("🇩🇴", "+1849", "Rep. Dominicana (849)"),
            new PrefijoPaisItem("🇺🇾", "+598", "Uruguay"),
            new PrefijoPaisItem("🇻🇪", "+58", "Venezuela")
        };

        public static void CargarCombo(ComboBox cmb, string codigoPorDefecto = "+54")
        {
            if (cmb == null) return;

            cmb.DataSource = Lista.ToList();
            cmb.DisplayMember = "Display";
            cmb.ValueMember = "Codigo";
            cmb.DropDownWidth = 240;
            SeleccionarCodigo(cmb, codigoPorDefecto);
        }

        public static void SeleccionarCodigo(ComboBox cmb, string codigo)
        {
            if (cmb == null || cmb.Items.Count == 0) return;

            for (int i = 0; i < cmb.Items.Count; i++)
            {
                if (cmb.Items[i] is PrefijoPaisItem item &&
                    string.Equals(item.Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }

            cmb.SelectedIndex = 0;
        }

        public static string FormatearCompleto(ComboBox cmbPrefijo, string numeroLocal)
        {
            string limpio = new string((numeroLocal ?? string.Empty).Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(limpio)) return string.Empty;

            string codigo = (cmbPrefijo?.SelectedValue?.ToString() ?? "+54").Trim();
            if (!codigo.StartsWith("+")) codigo = "+" + codigo;

            return $"{codigo} {limpio}";
        }

        public static (string Codigo, string NumeroLocal) SepararTelefono(string telefonoGuardado, string codigoPorDefecto = "+54")
        {
            if (string.IsNullOrWhiteSpace(telefonoGuardado))
                return (codigoPorDefecto, string.Empty);

            string texto = telefonoGuardado.Trim();
            if (texto.StartsWith("+"))
            {
                string compactado = "+" + new string(texto.Skip(1).Where(char.IsDigit).ToArray());

                var match = Lista
                    .OrderByDescending(p => p.Codigo.Length)
                    .FirstOrDefault(p => compactado.StartsWith(p.Codigo, StringComparison.Ordinal));

                if (match != null)
                {
                    string resto = compactado.Substring(match.Codigo.Length);
                    return (match.Codigo, resto);
                }
            }

            string soloDigitos = new string(texto.Where(char.IsDigit).ToArray());
            return (codigoPorDefecto, soloDigitos);
        }
    }

    public class ReglaCampoModal
    {
        public Control Control { get; set; }
        public bool Obligatorio { get; set; }
        public bool ObligatorioEnEdicion { get; set; }
        public Func<string, bool> ValidadorFormato { get; set; }
        public string MensajeFormatoInvalido { get; set; }
        public Func<string, bool> EsDuplicado { get; set; }
        public string MensajeDuplicado { get; set; }
        public EstadoValidacionCampo EstadoActual { get; set; } = EstadoValidacionCampo.Neutro;
        public Func<bool> ValidadorPersonalizado { get; set; }
        public Func<object> ObtenerSnapshotValor { get; set; }
        public bool OcultarEstadoValido { get; set; } = false;

        internal string UltimoValorConsultado { get; set; }
        internal bool UltimoResultadoDuplicado { get; set; }
        internal object ValorInicialEdicion { get; set; }
    }

    public class ValidadorCamposModal
    {
        private static readonly Regex RegexEmail = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly List<ReglaCampoModal> _reglas = new List<ReglaCampoModal>();
        private readonly List<Action> _cancelarDebounces = new List<Action>();
        private readonly Dictionary<Control, object> _valoresInicialesContenedor = new Dictionary<Control, object>();
        private readonly HashSet<Control> _controlesSuscritos = new HashSet<Control>();
        private readonly HashSet<Form> _formsShownSuscritos = new HashSet<Form>();
        private readonly ToolTip _toolTip = new ToolTip
        {
            IsBalloon = true,
            ToolTipIcon = ToolTipIcon.Warning,
            ToolTipTitle = "Validación de Campo"
        };

        private ModoValidacionModal _modoActual = ModoValidacionModal.Creacion;
        private Control _btnGuardarVinculado;
        private Control _contenedorObservado;
        private int _pendientesDebounce = 0;
        private bool _modoConfigurado = false;
        private bool _snapshotEdicionCapturado = false;

        public event Action<bool> EstadoGeneralCambiado;

        public bool EsTodoValido
        {
            get
            {
                if (_modoActual == ModoValidacionModal.SoloLectura) return false;
                if (_pendientesDebounce > 0) return false;
                if (_reglas.Count == 0) return true;

                return _reglas.All(r => r.EstadoActual != EstadoValidacionCampo.Invalido);
            }
        }

        public bool HayCambiosEnEdicion
        {
            get
            {
                if (_modoActual != ModoValidacionModal.Edicion) return true;
                if (!_snapshotEdicionCapturado) return false;

                foreach (var regla in _reglas)
                {
                    object actual = ObtenerValorSnapshotRegla(regla);
                    if (!SonValoresIguales(regla.ValorInicialEdicion, actual))
                        return true;
                }

                foreach (var kvp in _valoresInicialesContenedor)
                {
                    if (kvp.Key == null || kvp.Key.IsDisposed) continue;
                    object actual = ObtenerValorSnapshotControl(kvp.Key);
                    if (!SonValoresIguales(kvp.Value, actual))
                        return true;
                }

                return false;
            }
        }

        public bool PuedeGuardar => EsTodoValido && HayCambiosEnEdicion;

        /// <summary>
        /// Vincula el botón Guardar del modal (y opcionalmente el contenedor de campos)
        /// para que solo sea visible cuando todos los campos sean válidos y, en Edición,
        /// exista al menos una modificación respecto a los datos cargados.
        /// </summary>
        public void VincularBotonGuardar(Control btnGuardar, Control contenedorCampos = null)
        {
            _btnGuardarVinculado = btnGuardar;

            if (contenedorCampos != null)
            {
                _contenedorObservado = contenedorCampos;
                SuscribirControlesContenedor(_contenedorObservado);
            }

            Form frm = btnGuardar?.FindForm() ?? contenedorCampos?.FindForm();
            if (frm != null && !_formsShownSuscritos.Contains(frm))
            {
                _formsShownSuscritos.Add(frm);
                frm.Shown += (s, e) =>
                {
                    if (_modoActual == ModoValidacionModal.Edicion)
                        ConfirmarEstadoInicialEdicion();
                    else
                        ActualizarBotonGuardar();
                };
            }

            if (!_modoConfigurado && _reglas.Count > 0 && _modoActual != ModoValidacionModal.SoloLectura)
            {
                ConfigurarModo(_modoActual);
                return;
            }

            if (_modoActual == ModoValidacionModal.Edicion && !_snapshotEdicionCapturado)
            {
                CapturarEstadoInicialEdicion();
            }

            ActualizarBotonGuardar();
        }

        /// <summary>
        /// Recaptura la instantánea inicial en modo Edición una vez que todos los controles
        /// del modal terminaron de cargarse y mostrarse en pantalla.
        /// </summary>
        public void ConfirmarEstadoInicialEdicion()
        {
            if (_modoActual != ModoValidacionModal.Edicion) return;
            CapturarEstadoInicialEdicion();
            ActualizarBotonGuardar();
        }

        private void ActualizarBotonGuardar()
        {
            bool visible = PuedeGuardar;

            if (_btnGuardarVinculado != null && !_btnGuardarVinculado.IsDisposed)
            {
                if (_btnGuardarVinculado.Visible != visible)
                    _btnGuardarVinculado.Visible = visible;
            }

            EstadoGeneralCambiado?.Invoke(visible);
        }

        /* ===================================================== */
        /* 1) REGISTRO GENÉRICO DE REGLAS                        */
        /* ===================================================== */

        public void RegistrarCampo(
            Control control,
            bool obligatorio = true,
            Func<string, bool> validadorFormato = null,
            string mensajeFormatoInvalido = "Dato inválido o incompleto.",
            Func<string, bool> esDuplicado = null,
            string mensajeDuplicado = "Este valor ya se encuentra registrado en el sistema.",
            bool? obligatorioEnEdicion = null,
            bool ocultarEstadoValido = false)
        {
            if (control == null) return;

            var regla = new ReglaCampoModal
            {
                Control = control,
                Obligatorio = obligatorio,
                ObligatorioEnEdicion = obligatorioEnEdicion ?? obligatorio,
                ValidadorFormato = validadorFormato,
                MensajeFormatoInvalido = mensajeFormatoInvalido,
                EsDuplicado = esDuplicado,
                MensajeDuplicado = mensajeDuplicado,
                OcultarEstadoValido = ocultarEstadoValido
            };

            _reglas.Add(regla);
            _controlesSuscritos.Add(control);

            if (control is ComboBox cbo)
            {
                cbo.SelectedIndexChanged += (s, e) => ValidarRegla(regla, mostrarAviso: false);
                cbo.Leave += (s, e) => ValidarRegla(regla, mostrarAviso: true);
            }
            else if (control is NumericUpDown nud)
            {
                nud.ValueChanged += (s, e) => ValidarRegla(regla, mostrarAviso: false);
                nud.Leave += (s, e) => ValidarRegla(regla, mostrarAviso: true);
            }
            else
            {
                bool esperandoDebounce = false;
                Timer debounceTimer = new Timer { Interval = 350 };

                Action cancelarDebounce = () =>
                {
                    debounceTimer.Stop();
                    if (esperandoDebounce)
                    {
                        esperandoDebounce = false;
                        _pendientesDebounce = Math.Max(0, _pendientesDebounce - 1);
                    }
                };
                _cancelarDebounces.Add(cancelarDebounce);

                debounceTimer.Tick += (s, e) =>
                {
                    cancelarDebounce();
                    ValidarRegla(regla, mostrarAviso: false);
                };

                control.Disposed += (s, e) =>
                {
                    cancelarDebounce();
                    debounceTimer.Dispose();
                };

                control.TextChanged += (s, e) =>
                {
                    if (regla.EsDuplicado != null)
                    {
                        if (!esperandoDebounce)
                        {
                            esperandoDebounce = true;
                            _pendientesDebounce++;
                            ActualizarBotonGuardar();
                        }
                        debounceTimer.Stop();
                        debounceTimer.Start();
                    }
                    else
                    {
                        ValidarRegla(regla, mostrarAviso: false);
                    }
                };

                control.Leave += (s, e) =>
                {
                    cancelarDebounce();
                    ValidarRegla(regla, mostrarAviso: true);
                };
            }
        }

        public void RegistrarCampoPersonalizado(
            Control controlVisual,
            Func<bool> validadorPersonalizado,
            string mensajeInvalido,
            bool ocultarEstadoValido = false,
            Func<object> obtenerSnapshotValor = null)
        {
            if (controlVisual == null) return;

            var regla = new ReglaCampoModal
            {
                Control = controlVisual,
                Obligatorio = true,
                ObligatorioEnEdicion = true,
                ValidadorPersonalizado = validadorPersonalizado,
                MensajeFormatoInvalido = mensajeInvalido,
                OcultarEstadoValido = ocultarEstadoValido,
                ObtenerSnapshotValor = obtenerSnapshotValor ?? (() => ObtenerFirmaContenedor(controlVisual))
            };

            _reglas.Add(regla);
            SuscribirCambiosInternos(controlVisual, () => ValidarRegla(regla, mostrarAviso: false));
        }

        /* ===================================================== */
        /* 2) PRESETS ESTANDARIZADOS PARA TODOS LOS MÓDULOS      */
        /* ===================================================== */

        /// <summary>
        /// Valida cualquier documento de identidad de Latinoamérica o pasaporte
        /// (5 a 20 caracteres alfanuméricos o guion, ej: DNI, CPF, RUT con K, CURP, Cédula, Pasaporte).
        /// </summary>
        public void RegistrarDni(
            TextBoxBase txtDni,
            Func<string, bool> esDuplicado = null,
            string mensajeDuplicado = "⚠️ Este documento ya se encuentra registrado.")
        {
            RegistrarCampo(
                txtDni,
                obligatorio: true,
                validadorFormato: v =>
                {
                    string limpio = MetodosReutilizables.LimpiarDocumento(v);
                    return limpio.Length >= 5 &&
                           limpio.Length <= 20 &&
                           limpio.Any(char.IsDigit) &&
                           limpio.All(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-');
                },
                mensajeFormatoInvalido: "Ingresa un documento válido (5 a 20 caracteres: letras, números o guion).",
                esDuplicado: esDuplicado == null
                    ? (Func<string, bool>)null
                    : v => esDuplicado(MetodosReutilizables.LimpiarDocumento(v)),
                mensajeDuplicado: mensajeDuplicado
            );
        }

        /// <summary>
        /// Valida formato de correo electrónico y verifica unicidad en la base de datos.
        /// </summary>
        public void RegistrarEmail(
            TextBoxBase txtEmail,
            bool obligatorio = true,
            Func<string, bool> esDuplicado = null,
            string mensajeDuplicado = "⚠️ Este correo electrónico ya está en uso.")
        {
            RegistrarCampo(
                txtEmail,
                obligatorio: obligatorio,
                validadorFormato: v => RegexEmail.IsMatch(v),
                mensajeFormatoInvalido: "Ingresa un correo electrónico válido (ej: usuario@dominio.com).",
                esDuplicado: esDuplicado,
                mensajeDuplicado: mensajeDuplicado
            );
        }

        /// <summary>
        /// Valida número de teléfono/celular internacional LATAM (estándar E.164 hasta 15 dígitos)
        /// y verifica unicidad.
        /// </summary>
        public void RegistrarTelefono(
            TextBoxBase txtTelefono,
            bool obligatorio = true,
            Func<string, bool> esDuplicado = null,
            string mensajeDuplicado = "⚠️ Este número de teléfono/celular ya está registrado.",
            ComboBox cmbPrefijo = null)
        {
            if (cmbPrefijo != null)
            {
                cmbPrefijo.SelectedIndexChanged += (s, e) => RevalidarControl(txtTelefono);
            }

            RegistrarCampo(
                txtTelefono,
                obligatorio: obligatorio,
                validadorFormato: v =>
                {
                    string soloDigitosLocal = new string(v.Where(char.IsDigit).ToArray());
                    if (cmbPrefijo != null)
                    {
                        string prefijoDigitos = new string((cmbPrefijo.SelectedValue?.ToString() ?? "+54").Where(char.IsDigit).ToArray());
                        int totalE164 = prefijoDigitos.Length + soloDigitosLocal.Length;
                        return soloDigitosLocal.Length >= 6 && totalE164 >= 8 && totalE164 <= 15;
                    }

                    return soloDigitosLocal.Length >= 7 && soloDigitosLocal.Length <= 15;
                },
                mensajeFormatoInvalido: cmbPrefijo != null
                    ? "Ingresa un teléfono local válido (entre 6 y 13 dígitos según el país)."
                    : "Ingresa un teléfono o celular válido (entre 7 y 15 dígitos).",
                esDuplicado: esDuplicado == null
                    ? (Func<string, bool>)null
                    : v =>
                    {
                        string valorConsulta = cmbPrefijo != null
                            ? PrefijosTelefonicos.FormatearCompleto(cmbPrefijo, v)
                            : v;
                        return esDuplicado(valorConsulta);
                    },
                mensajeDuplicado: mensajeDuplicado
            );
        }

        /// <summary>
        /// Valida textos generales (Nombre, Apellido, Domicilio, Producto, Plan, Rol).
        /// </summary>
        public void RegistrarTexto(
            TextBoxBase txt,
            string nombreCampo,
            int minLength = 2,
            bool obligatorio = true,
            Func<string, bool> esDuplicado = null,
            string mensajeDuplicado = null,
            bool capitalizar = false)
        {
            if (txt != null && capitalizar)
            {
                txt.Leave += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(txt.Text))
                        txt.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txt.Text.Trim().ToLower());
                };
            }

            RegistrarCampo(
                txt,
                obligatorio: obligatorio,
                validadorFormato: v => v.Length >= minLength,
                mensajeFormatoInvalido: $"{nombreCampo} debe tener al menos {minLength} caracteres.",
                esDuplicado: esDuplicado,
                mensajeDuplicado: mensajeDuplicado ?? $"⚠️ {nombreCampo} ya se encuentra registrado."
            );
        }

        public void RegistrarPassword(
            TextBoxBase txtPassword,
            bool obligatorioEnCreacion = true,
            bool obligatorioEnEdicion = false,
            int minLength = 4,
            TextBoxBase txtConfirmacionDependiente = null)
        {
            RegistrarCampo(
                txtPassword,
                obligatorio: obligatorioEnCreacion,
                obligatorioEnEdicion: obligatorioEnEdicion,
                validadorFormato: v => v.Length >= minLength,
                mensajeFormatoInvalido: $"La contraseña debe tener al menos {minLength} caracteres."
            );

            if (txtConfirmacionDependiente != null)
            {
                txtPassword.TextChanged += (s, e) => RevalidarControl(txtConfirmacionDependiente);
            }
        }

        public void RegistrarConfirmacionPassword(
            TextBoxBase txtConfirmar,
            TextBoxBase txtPasswordOriginal,
            bool obligatorioEnCreacion = true,
            bool obligatorioEnEdicion = false)
        {
            RegistrarCampo(
                txtConfirmar,
                obligatorio: obligatorioEnCreacion,
                obligatorioEnEdicion: obligatorioEnEdicion,
                validadorFormato: v => v == (txtPasswordOriginal?.Text ?? string.Empty),
                mensajeFormatoInvalido: "Las contraseñas no coinciden."
            );

            if (txtPasswordOriginal != null)
            {
                txtPasswordOriginal.TextChanged += (s, e) => RevalidarControl(txtConfirmar);
            }
        }

        public void RegistrarCombo(ComboBox cbo, string nombreCampo, bool obligatorio = true)
        {
            RegistrarCampo(
                cbo,
                obligatorio: obligatorio,
                validadorFormato: v => !string.IsNullOrWhiteSpace(v),
                mensajeFormatoInvalido: $"Debes seleccionar {nombreCampo}."
            );
        }

        public void RegistrarMontoONumero(Control ctrl, string nombreCampo, decimal minimo = 1, bool obligatorio = true)
        {
            RegistrarCampo(
                ctrl,
                obligatorio: obligatorio,
                validadorFormato: v =>
                {
                    if (ctrl is TextBox txt)
                    {
                        long entero = txt.ObtenerMontoEntero();
                        if (entero >= minimo) return true;
                    }
                    string limpio = v.Replace("$", "").Replace(".", "").Replace(",", ".").Trim();
                    return decimal.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal num) && num >= minimo;
                },
                mensajeFormatoInvalido: $"{nombreCampo} debe ser mayor o igual a {minimo}."
            );
        }

        public void RegistrarFoto(
            PictureBox picFoto,
            bool obligatorio = true,
            Control marcoContenedor = null,
            string mensajeInvalido = "📷 La fotografía es obligatoria.")
        {
            if (picFoto == null) return;

            Control objetivoVisual = marcoContenedor ?? picFoto;

            var regla = new ReglaCampoModal
            {
                Control = objetivoVisual,
                Obligatorio = obligatorio,
                ObligatorioEnEdicion = obligatorio,
                ValidadorPersonalizado = () => !obligatorio || picFoto.Image != null,
                ObtenerSnapshotValor = () => picFoto.Image,
                MensajeFormatoInvalido = mensajeInvalido
            };

            _reglas.Add(regla);
            _controlesSuscritos.Add(picFoto);
            _controlesSuscritos.Add(objetivoVisual);

            Image ultimaImagenObservada = picFoto.Image;
            picFoto.Paint += (s, e) =>
            {
                if (!ReferenceEquals(ultimaImagenObservada, picFoto.Image))
                {
                    ultimaImagenObservada = picFoto.Image;
                    if (picFoto.IsHandleCreated)
                    {
                        picFoto.BeginInvoke(new Action(() => ValidarRegla(regla, mostrarAviso: false)));
                    }
                }

                if (marcoContenedor == null &&
                    _modoActual != ModoValidacionModal.SoloLectura &&
                    regla.EstadoActual != EstadoValidacionCampo.Neutro)
                {
                    Color colorBorde = regla.EstadoActual == EstadoValidacionCampo.Valido
                        ? Color.FromArgb(22, 163, 74)
                        : Color.FromArgb(220, 53, 69);

                    using (Pen pen = new Pen(colorBorde, 3))
                    {
                        e.Graphics.DrawRectangle(pen, 1, 1, picFoto.Width - 3, picFoto.Height - 3);
                    }
                }
            };
        }

        /* ===================================================== */
        /* 3) CICLO DE VIDA DEL MODAL Y EVALUACIÓN               */
        /* ===================================================== */

        public void ConfigurarModo(ModoValidacionModal modo)
        {
            _modoActual = modo;
            _modoConfigurado = true;
            _snapshotEdicionCapturado = false;
            _valoresInicialesContenedor.Clear();

            foreach (var cancelar in _cancelarDebounces)
                cancelar();
            _pendientesDebounce = 0;

            foreach (var regla in _reglas)
            {
                regla.UltimoValorConsultado = null;
                regla.ValorInicialEdicion = null;
                _toolTip.SetToolTip(regla.Control, string.Empty);

                if (modo == ModoValidacionModal.SoloLectura)
                {
                    regla.EstadoActual = EstadoValidacionCampo.Neutro;
                    AplicarVisual(regla.Control, EstadoValidacionCampo.Neutro);
                }
                else if (modo == ModoValidacionModal.Creacion)
                {
                    if (regla.ValidadorPersonalizado != null || regla.Obligatorio)
                    {
                        ValidarRegla(regla, mostrarAviso: false, notificarBoton: false);
                    }
                    else
                    {
                        regla.EstadoActual = EstadoValidacionCampo.Neutro;
                        AplicarVisual(regla.Control, EstadoValidacionCampo.Neutro);
                    }
                }
                else if (modo == ModoValidacionModal.Edicion)
                {
                    ValidarRegla(regla, mostrarAviso: false, notificarBoton: false);
                }
            }

            if (modo == ModoValidacionModal.Edicion)
            {
                CapturarEstadoInicialEdicion();
            }

            ActualizarBotonGuardar();
        }

        private void CapturarEstadoInicialEdicion()
        {
            foreach (var regla in _reglas)
            {
                if (regla.Control != null && !regla.Control.IsDisposed)
                {
                    SuscribirCambiosInternos(regla.Control, () => ValidarRegla(regla, mostrarAviso: false));
                }
                regla.ValorInicialEdicion = ObtenerValorSnapshotRegla(regla);
            }

            _valoresInicialesContenedor.Clear();
            if (_contenedorObservado != null && !_contenedorObservado.IsDisposed)
            {
                SuscribirControlesContenedor(_contenedorObservado);
                CapturarControlesDescendientes(_contenedorObservado);
            }

            _snapshotEdicionCapturado = true;
        }

        private void CapturarControlesDescendientes(Control padre)
        {
            foreach (Control ctrl in padre.Controls)
            {
                if (ctrl is DataGridView) continue;

                if (EsControlDeEntrada(ctrl))
                {
                    _valoresInicialesContenedor[ctrl] = ObtenerValorSnapshotControl(ctrl);
                }

                if (ctrl.HasChildren)
                {
                    CapturarControlesDescendientes(ctrl);
                }
            }
        }

        private void SuscribirControlesContenedor(Control padre)
        {
            if (padre == null || padre.IsDisposed) return;

            foreach (Control ctrl in padre.Controls)
            {
                if (ctrl is DataGridView) continue;

                if (EsControlDeEntrada(ctrl) && !_controlesSuscritos.Contains(ctrl))
                {
                    _controlesSuscritos.Add(ctrl);
                    SuscribirControlIndividual(ctrl, ActualizarBotonGuardar);
                }

                if (ctrl.HasChildren)
                {
                    SuscribirControlesContenedor(ctrl);
                }
            }
        }

        private void SuscribirCambiosInternos(Control raiz, Action alCambiar)
        {
            if (raiz == null || raiz.IsDisposed) return;

            if (EsControlDeEntrada(raiz) && !_controlesSuscritos.Contains(raiz))
            {
                _controlesSuscritos.Add(raiz);
                SuscribirControlIndividual(raiz, alCambiar);
            }

            foreach (Control hijo in raiz.Controls)
            {
                if (hijo is DataGridView) continue;
                SuscribirCambiosInternos(hijo, alCambiar);
            }
        }

        private static bool EsControlDeEntrada(Control ctrl)
        {
            return ctrl is TextBoxBase ||
                   ctrl is ComboBox ||
                   ctrl is NumericUpDown ||
                   ctrl is CheckBox ||
                   ctrl is RadioButton ||
                   ctrl is DateTimePicker ||
                   ctrl is PictureBox;
        }

        private static void SuscribirControlIndividual(Control ctrl, Action alCambiar)
        {
            if (ctrl is TextBoxBase txt)
                txt.TextChanged += (s, e) => alCambiar();
            else if (ctrl is ComboBox cbo)
                cbo.SelectedIndexChanged += (s, e) => alCambiar();
            else if (ctrl is NumericUpDown nud)
                nud.ValueChanged += (s, e) => alCambiar();
            else if (ctrl is CheckBox chk)
                chk.CheckedChanged += (s, e) => alCambiar();
            else if (ctrl is RadioButton rb)
                rb.CheckedChanged += (s, e) => alCambiar();
            else if (ctrl is DateTimePicker dtp)
                dtp.ValueChanged += (s, e) => alCambiar();
            else if (ctrl is PictureBox pic)
            {
                Image ultimaImagen = pic.Image;
                pic.Paint += (s, e) =>
                {
                    if (!ReferenceEquals(ultimaImagen, pic.Image))
                    {
                        ultimaImagen = pic.Image;
                        if (pic.IsHandleCreated)
                            pic.BeginInvoke(alCambiar);
                    }
                };
            }
        }

        private object ObtenerValorSnapshotRegla(ReglaCampoModal regla)
        {
            if (regla == null || regla.Control == null || regla.Control.IsDisposed)
                return null;

            if (regla.ObtenerSnapshotValor != null)
                return regla.ObtenerSnapshotValor();

            return ObtenerValorSnapshotControl(regla.Control);
        }

        private static object ObtenerValorSnapshotControl(Control ctrl)
        {
            if (ctrl == null || ctrl.IsDisposed) return null;

            if (ctrl is PictureBox pic)
                return pic.Image;

            if (ctrl is ComboBox cbo)
            {
                if (cbo.SelectedIndex < 0)
                    return $"-1|{cbo.Text ?? string.Empty}";

                if (cbo.SelectedItem is PrefijoPaisItem prefijo)
                    return $"{cbo.SelectedIndex}|{prefijo.Codigo}";

                if (cbo.SelectedItem is DataRowView drv && !string.IsNullOrEmpty(cbo.ValueMember) && drv.Row.Table.Columns.Contains(cbo.ValueMember))
                    return $"{cbo.SelectedIndex}|{drv[cbo.ValueMember]}";

                return $"{cbo.SelectedIndex}|{cbo.Text ?? string.Empty}";
            }

            if (ctrl is NumericUpDown nud)
                return nud.Value;

            if (ctrl is CheckBox chk)
                return chk.Checked;

            if (ctrl is RadioButton rb)
                return rb.Checked;

            if (ctrl is DateTimePicker dtp)
                return $"{dtp.Checked}|{dtp.Value.Ticks}";

            if (ctrl is TextBoxBase txt)
                return txt.Text ?? string.Empty;

            if (ctrl.HasChildren)
                return ObtenerFirmaContenedor(ctrl);

            return ctrl.Text ?? string.Empty;
        }

        private static string ObtenerFirmaContenedor(Control raiz)
        {
            if (raiz == null || raiz.IsDisposed) return string.Empty;

            var sb = new StringBuilder();
            AgregarFirmaRecursiva(raiz, sb);
            return sb.ToString();
        }

        private static void AgregarFirmaRecursiva(Control actual, StringBuilder sb)
        {
            foreach (Control hijo in actual.Controls)
            {
                if (hijo is DataGridView) continue;

                if (EsControlDeEntrada(hijo))
                {
                    object val = ObtenerValorSnapshotControl(hijo);
                    sb.Append(hijo.Name).Append('=').Append(val?.GetHashCode() ?? 0).Append(':').Append(val).Append(';');
                }

                if (hijo.HasChildren)
                {
                    AgregarFirmaRecursiva(hijo, sb);
                }
            }
        }

        private static bool SonValoresIguales(object inicial, object actual)
        {
            if (inicial is Image || actual is Image)
                return ReferenceEquals(inicial, actual);

            if (ReferenceEquals(inicial, actual))
                return true;

            if (inicial == null || actual == null)
                return false;

            return Equals(inicial, actual);
        }

        public bool ValidarRegla(ReglaCampoModal regla, bool mostrarAviso = false)
        {
            return ValidarRegla(regla, mostrarAviso, notificarBoton: true);
        }

        private bool ValidarRegla(ReglaCampoModal regla, bool mostrarAviso, bool notificarBoton)
        {
            if (_modoActual == ModoValidacionModal.SoloLectura)
            {
                if (notificarBoton) ActualizarBotonGuardar();
                return true;
            }

            EstadoValidacionCampo estadoCuandoEsValido = regla.OcultarEstadoValido
                ? EstadoValidacionCampo.Neutro
                : EstadoValidacionCampo.Valido;

            if (regla.ValidadorPersonalizado != null)
            {
                bool ok = regla.ValidadorPersonalizado();
                MarcarEstado(
                    regla,
                    ok ? estadoCuandoEsValido : EstadoValidacionCampo.Invalido,
                    ok ? string.Empty : regla.MensajeFormatoInvalido,
                    mostrarAviso,
                    notificarBoton);
                return ok;
            }

            bool esObligatorioAhora = (_modoActual == ModoValidacionModal.Edicion)
                ? regla.ObligatorioEnEdicion
                : regla.Obligatorio;

            string valor = ExtraerValorLimpio(regla.Control);
            bool estaVacio = string.IsNullOrWhiteSpace(valor) || valor == "@";

            if (estaVacio)
            {
                regla.UltimoValorConsultado = null;

                if (esObligatorioAhora)
                {
                    MarcarEstado(regla, EstadoValidacionCampo.Invalido, "Este campo es obligatorio.", mostrarAviso, notificarBoton);
                    return false;
                }
                else
                {
                    MarcarEstado(regla, EstadoValidacionCampo.Neutro, string.Empty, false, notificarBoton);
                    return true;
                }
            }

            if (regla.ValidadorFormato != null && !regla.ValidadorFormato(valor))
            {
                MarcarEstado(regla, EstadoValidacionCampo.Invalido, regla.MensajeFormatoInvalido, mostrarAviso, notificarBoton);
                return false;
            }

            if (regla.EsDuplicado != null)
            {
                bool duplicado;
                if (string.Equals(regla.UltimoValorConsultado, valor, StringComparison.OrdinalIgnoreCase))
                {
                    duplicado = regla.UltimoResultadoDuplicado;
                }
                else
                {
                    duplicado = regla.EsDuplicado(valor);
                    regla.UltimoValorConsultado = valor;
                    regla.UltimoResultadoDuplicado = duplicado;
                }

                if (duplicado)
                {
                    MarcarEstado(regla, EstadoValidacionCampo.Invalido, regla.MensajeDuplicado, mostrarAviso, notificarBoton);
                    return false;
                }
            }

            MarcarEstado(regla, estadoCuandoEsValido, string.Empty, false, notificarBoton);
            return true;
        }

        private void MarcarEstado(ReglaCampoModal regla, EstadoValidacionCampo estado, string mensaje, bool mostrarAviso, bool notificarBoton)
        {
            regla.EstadoActual = estado;
            AplicarVisual(regla.Control, estado);
            _toolTip.SetToolTip(regla.Control, estado == EstadoValidacionCampo.Invalido ? mensaje : string.Empty);

            if (mostrarAviso && estado == EstadoValidacionCampo.Invalido && regla.Control.Visible && regla.Control.Focused)
            {
                _toolTip.Show(mensaje, regla.Control, 0, regla.Control.Height + 4, 3000);
            }

            if (notificarBoton)
                ActualizarBotonGuardar();
        }

        private static void AplicarVisual(Control ctrl, EstadoValidacionCampo estado)
        {
            if (ctrl == null) return;

            if (ctrl is PictureBox)
            {
                ctrl.Invalidate();
                return;
            }

            TemaManager.AplicarEstadoValidacionControl(ctrl, estado);
            ctrl.Invalidate();
        }

        private string ExtraerValorLimpio(Control ctrl)
        {
            if (ctrl is ComboBox cbo)
                return cbo.SelectedIndex >= 0 ? (cbo.SelectedValue?.ToString() ?? cbo.Text) : string.Empty;

            if (ctrl is NumericUpDown nud)
                return nud.Value > 0 ? nud.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;

            if (ctrl is MaskedTextBox mtxt)
                return mtxt.Text.Trim();

            return ctrl.Text?.Trim() ?? string.Empty;
        }

        public bool ValidarTodo(out string primerMensajeError)
        {
            primerMensajeError = string.Empty;
            bool todoOk = true;
            Control primerInvalido = null;

            foreach (var cancelar in _cancelarDebounces)
                cancelar();
            _pendientesDebounce = 0;

            foreach (var regla in _reglas)
            {
                regla.UltimoValorConsultado = null;

                if (!ValidarRegla(regla, mostrarAviso: false, notificarBoton: false))
                {
                    if (todoOk)
                    {
                        todoOk = false;
                        primerInvalido = regla.Control;
                        primerMensajeError = _toolTip.GetToolTip(regla.Control);
                    }
                }
            }

            ActualizarBotonGuardar();

            if (!todoOk && primerInvalido != null)
                primerInvalido.Focus();

            return todoOk;
        }

        public void ReaplicarColoresTema()
        {
            foreach (var regla in _reglas)
                AplicarVisual(regla.Control, regla.EstadoActual);
        }

        public void RevalidarControl(Control controlVisual)
        {
            var regla = _reglas.Find(r => r.Control == controlVisual);
            if (regla != null)
            {
                regla.UltimoValorConsultado = null;
                ValidarRegla(regla, mostrarAviso: false);
            }
            else
            {
                ActualizarBotonGuardar();
            }
        }

        public void LimpiarCacheDuplicados()
        {
            foreach (var regla in _reglas)
                regla.UltimoValorConsultado = null;
        }

        /* ===================================================== */
        /* 4) LEYENDA VISUAL DE ESTADO ROJO / VERDE              */
        /* ===================================================== */

        public static void ConfigurarLeyendaEstado(
            Label lbl,
            string textoPendiente = "Campos obligatorios o duplicados",
            string textoValido = "Datos válidos para guardar",
            Color? colorPendiente = null)
        {
            if (lbl == null) return;

            Color cPendiente = colorPendiente ?? Color.FromArgb(220, 53, 69);
            lbl.Tag = null;
            lbl.ForeColor = TemaManager.TextoPrincipal;
            lbl.BackColor = Color.Transparent;

            string prefijo = $"      {textoPendiente}     •    ";
            lbl.Text = $"{prefijo}     {textoValido}";

            lbl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int y = (lbl.Height - 10) / 2;

                using (var brushPendiente = new SolidBrush(cPendiente))
                    e.Graphics.FillEllipse(brushPendiente, 2, y, 10, 10);

                float xSegundoCirculo = TextRenderer.MeasureText(e.Graphics, prefijo, lbl.Font).Width + 2;
                using (var brushValida = new SolidBrush(Color.FromArgb(22, 163, 74)))
                    e.Graphics.FillEllipse(brushValida, xSegundoCirculo, y, 10, 10);
            };
        }

        public static Label CrearLeyendaEnPanel(
            Control panelContenedor,
            string textoPendiente = "Campos obligatorios o duplicados",
            string textoValido = "Datos válidos para guardar")
        {
            if (panelContenedor == null) return null;

            const string nombreLeyenda = "lblLeyendaValidacionModal";
            if (panelContenedor.Controls[nombreLeyenda] is Label existente)
            {
                existente.ForeColor = TemaManager.TextoPrincipal;
                existente.Invalidate();
                return existente;
            }

            var lbl = new Label
            {
                Name = nombreLeyenda,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(16, Math.Max(8, (panelContenedor.Height - 20) / 2)),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };

            ConfigurarLeyendaEstado(lbl, textoPendiente, textoValido);
            panelContenedor.Controls.Add(lbl);
            return lbl;
        }

        public void RegistrarHuella(
            PictureBox picHuella,
            Func<bool> tieneHuellaEnModoActual,
            string mensajeInvalido = "👆 Debe registrar la huella del socio.")
        {
            if (picHuella == null) return;

            var regla = new ReglaCampoModal
            {
                Control = picHuella,
                Obligatorio = true,
                ObligatorioEnEdicion = false,
                ValidadorPersonalizado = () => tieneHuellaEnModoActual == null || tieneHuellaEnModoActual(),
                ObtenerSnapshotValor = () => picHuella.Image,
                MensajeFormatoInvalido = mensajeInvalido,
                OcultarEstadoValido = true
            };

            _reglas.Add(regla);
            _controlesSuscritos.Add(picHuella);
        }

        public void NotificarCambioHuella(PictureBox picHuella)
        {
            if (picHuella == null) return;
            var regla = _reglas.Find(r => r.Control == picHuella);
            if (regla != null)
                ValidarRegla(regla, mostrarAviso: false, notificarBoton: true);
            else
                ActualizarBotonGuardar();
        }
    }
}