using Control_Gym.Capa_de_datos;
using Control_Gym.Capa_de_presentacion;
using Control_Gym.ClasesAuxiliares;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Control_Gym
{
    public partial class FrmContenedor : Form
    {
        private Button botonSeleccionado = null;

        public FrmContenedor()
        {
            InitializeComponent();

            ConfigGimnasio.AplicarIconoVentana(this);

            this.DoubleBuffered = true;

            ConfigurarHoverLabels();
            lblMiPerfil.Paint += LblMiPerfil_Paint;
            lblCambiarPerfil.Paint += LblCambiarPerfil_Paint;
            BarraTitulo.Resize += (s, e) => ReposicionarControlesBarraTitulo();

            try
            {
                TemaManager.CargarTema();

                AplicarIdentidadGimnasio();
                ConfigGimnasio.DatosActualizados += AplicarIdentidadGimnasio;
                this.FormClosed += FrmContenedor_FormClosed;


                ConfigurarAccesoSegunRol();

                // 1. Precarga en RAM de todos los módulos del sistema (sin consultas SQL)
                PrecargarModulosSilenciosamente();

                // 2. Renderizado general del tema visual
                AplicarTema();
                AplicarModoInicio();

                // 3. Apertura de pantalla inicial
                NavegarA<FrmAcceso>(btnAcceso, "Acceso");

                ActualizarDatosSesionEnBarra();

                this.Shown += FrmContenedor_Shown;
            }
            catch (Exception ex)
            {
                MessageBox.Show("🚨 Error crítico al inicializar:\n" + ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmContenedor_FormClosed(object sender, FormClosedEventArgs e)
        {
            ConfigGimnasio.DatosActualizados -= AplicarIdentidadGimnasio;
            GestorBiometrico.Instancia.ApagarDispositivo();
        }

        private void ActualizarDatosSesionEnBarra()
        {
            labelNombre.Text = string.IsNullOrWhiteSpace(SesionUsuario.Nombre) ? "Usuario" : SesionUsuario.Nombre;
            labelRol.Text = string.IsNullOrWhiteSpace(SesionUsuario.Rol) ? "Sin Rol" : SesionUsuario.Rol;
            ReposicionarControlesBarraTitulo();
        }

        private void ReposicionarControlesBarraTitulo()
        {
            if (BarraTitulo == null || flpDatosUsuario == null || lblMinimizar == null) return;

            int margenDerecho = 16;
            int anchoBotonesVentana = 30;
            int separacionBotones = 5;

            lblCerrar.Location = new Point(BarraTitulo.Width - margenDerecho - anchoBotonesVentana, 8);
            lblRestaurar.Location = new Point(lblCerrar.Left - separacionBotones - anchoBotonesVentana, 8);
            lblMaximizar.Location = lblRestaurar.Location;
            lblMinimizar.Location = new Point(lblRestaurar.Left - separacionBotones - anchoBotonesVentana, 8);

            flpDatosUsuario.PerformLayout();
            int yCentrado = Math.Max(2, (BarraTitulo.Height - flpDatosUsuario.Height) / 2);
            int xDeseado = lblMinimizar.Left - 14 - flpDatosUsuario.Width;
            int xMinimo = lblFechaActual.Right + 14;

            flpDatosUsuario.Location = new Point(Math.Max(xMinimo, xDeseado), yCentrado);
        }

        private async void FrmContenedor_Shown(object sender, EventArgs e)
        {
            if (TutorialGuiadoManager.TutorialActivoEnCurso)
            {
                IniciarTutorialGuiado();
            }

            if (Properties.Settings.Default.BackupTelegramActivo)
            {
                string ultimo = Properties.Settings.Default.UltimoBackupTelegram ?? "";
                string hoy = DateTime.Now.ToString("yyyy-MM-dd");

                if (!ultimo.StartsWith(hoy))
                {
                    await BackupTelegramService.EjecutarBackupYEnviarAsync(ConfigGimnasio.Nombre);
                }
            }
        }

        private bool TieneAccesoAModulo(string modulo)
        {
            return SesionUsuario.TienePermiso(modulo, "Ver") ||
                   SesionUsuario.TienePermiso(modulo, "Crear") ||
                   SesionUsuario.TienePermiso(modulo, "Editar") ||
                   SesionUsuario.TienePermiso(modulo, "Desactivar") ||
                   SesionUsuario.TienePermiso(modulo, "Especial");
        }

        private void PrecargarModulosSilenciosamente()
        {
            panelContenedor.SuspendLayout();
            panelContenedor.AgregarFormularioOculto(new FrmAcceso());

            if (TieneAccesoAModulo("Socios")) panelContenedor.AgregarFormularioOculto(new FrmSocio(this));
            if (TieneAccesoAModulo("Membresías")) panelContenedor.AgregarFormularioOculto(new FrmMembresias());
            if (TieneAccesoAModulo("Asistencia")) panelContenedor.AgregarFormularioOculto(new FrmAsistencia());
            if (TieneAccesoAModulo("Ventas")) panelContenedor.AgregarFormularioOculto(new FrmVentas());
            if (TieneAccesoAModulo("Administración")) panelContenedor.AgregarFormularioOculto(new FrmAdministracion());
            if (TieneAccesoAModulo("Caja")) panelContenedor.AgregarFormularioOculto(new FrmCaja());
            if (TieneAccesoAModulo("Configuración")) panelContenedor.AgregarFormularioOculto(new FrmConfiguracion());

            panelContenedor.ResumeLayout();
        }

        public void ConfigurarAccesoSegunRol()
        {
            btnAcceso.Visible = true;
            btnSocios.Visible = TieneAccesoAModulo("Socios");
            btnMembresias.Visible = TieneAccesoAModulo("Membresías");
            btnAsistencia.Visible = TieneAccesoAModulo("Asistencia");
            btnVentas.Visible = TieneAccesoAModulo("Ventas");
            btnAdministracion.Visible = TieneAccesoAModulo("Administración");
            btnCaja.Visible = TieneAccesoAModulo("Caja");
            btnConfiguracion.Visible = TieneAccesoAModulo("Configuración");
        }

        public void IniciarTutorialGuiado()
        {
            var pasos = new List<PasoTutorial>
            {
                new PasoTutorial
                {
                    Modulo = "Bienvenida",
                    Titulo = "👋 Bienvenido a Control Gym",
                    Descripcion = "Este recorrido te guiará de arriba abajo por todos los módulos del sistema para enseñarte el flujo diario del gimnasio: control de acceso, socios, membresías, asistencia, ventas, caja, administración y configuración.",
                    Limitaciones = "Usa los botones 'Siguiente' y 'Anterior' para avanzar a tu ritmo o pulsa '✖' para salir en cualquier momento.",
                    NavegarAntesDeMostrar = null,
                    ObtenerControlObjetivo = () => null
                },
                new PasoTutorial
                {
                    Modulo = "Acceso",
                    Titulo = "👆 1. Control de Acceso",
                    Descripcion = "Valida en tiempo real si el socio que apoya su huella o ingresa su DNI tiene su cuota al día o vencida, y registra su ingreso.",
                    Limitaciones = "Si el socio tiene la membresía vencida o está inactivo, el sistema emite alerta visual y sonora denegando el paso.",
                    NavegarAntesDeMostrar = () => btnAcceso.PerformClick(),
                    ObtenerControlObjetivo = () => btnAcceso
                },
                new PasoTutorial
                {
                    Modulo = "Socios",
                    Titulo = "👥 2. Alta de Socios y Huella Digital",
                    Descripcion = "Aquí registras los datos personales de cada alumno y capturas su huella biométrica para el control de acceso en recepción.",
                    Limitaciones = "La eliminación de socios es lógica (pasa a Inactivo) para no perder el historial contable, pero libera su huella del reloj.",
                    NavegarAntesDeMostrar = () => btnSocios.PerformClick(),
                    ObtenerControlObjetivo = () => btnSocios
                },
                new PasoTutorial
                {
                    Modulo = "Membresías",
                    Titulo = "🎫 3. Asignación de Planes y Cobro de Cuotas",
                    Descripcion = "Asigna un plan (ej. Pase Libre Mensual) a un socio activo y registra el pago en efectivo o transferencia. Calcula automáticamente la fecha de vencimiento.",
                    Limitaciones = "Requiere tener una caja abierta. Cada modificación en una membresía queda registrada en la tabla de auditoría con el empleado responsable.",
                    NavegarAntesDeMostrar = () => btnMembresias.PerformClick(),
                    ObtenerControlObjetivo = () => btnMembresias
                },
                new PasoTutorial
                {
                    Modulo = "Asistencia",
                    Titulo = "📅 4. Registro y Consulta de Asistencias",
                    Descripcion = "Consulta el historial de ingresos y asistencias registradas de los socios para controlar la concurrencia diaria al gimnasio.",
                    Limitaciones = "Permite filtrar y revisar los registros de asistencia según el criterio y fecha seleccionados.",
                    NavegarAntesDeMostrar = () => btnAsistencia.PerformClick(),
                    ObtenerControlObjetivo = () => btnAsistencia
                },
                new PasoTutorial
                {
                    Modulo = "Ventas",
                    Titulo = "🛒 5. Punto de Venta y Control de Stock",
                    Descripcion = "Permite vender bebidas, suplementos o accesorios a socios o clientes ocasionales, aplicando descuentos y descontando stock automáticamente.",
                    Limitaciones = "Requiere caja abierta, no permite vender cantidades superiores al stock disponible y alerta cuando un producto llega a su stock mínimo.",
                    NavegarAntesDeMostrar = () => btnVentas.PerformClick(),
                    ObtenerControlObjetivo = () => btnVentas
                },
                new PasoTutorial
                {
                    Modulo = "Caja",
                    Titulo = "💰 6. Control y Cierre de Turno",
                    Descripcion = "Desde Caja puedes consultar en vivo el dinero recaudado por cuotas y ventas, registrar ingresos o retiros manuales y realizar el Cierre de Caja al finalizar la jornada.",
                    Limitaciones = "Al cerrar el turno, el sistema calculará el monto teórico esperado frente al dinero físico real.",
                    NavegarAntesDeMostrar = () => btnCaja.PerformClick(),
                    ObtenerControlObjetivo = () => btnCaja
                },
                new PasoTutorial
                {
                    Modulo = "Administración",
                    Titulo = "💼 7. Empleados, Roles y Permisos",
                    Descripcion = "Gestiona los usuarios del personal, los tipos de membresías, categorías de productos y permisos granulares (Ver, Crear, Editar, Eliminar) por rol.",
                    Limitaciones = "Solo los perfiles con permisos de Administración pueden modificar precios de planes o restringir botones a los empleados.",
                    NavegarAntesDeMostrar = () => btnAdministracion.PerformClick(),
                    ObtenerControlObjetivo = () => btnAdministracion
                },
                new PasoTutorial
                {
                    Modulo = "Configuración",
                    Titulo = "⚙️ 8. Personalización, Temas y Respaldo",
                    Descripcion = "Desde aquí puedes alternar entre Modo Claro y Modo Oscuro en tiempo real, configurar copias de seguridad de la base de datos y relanzar este tutorial.",
                    Limitaciones = "Se recomienda realizar respaldos periódicos de la base de datos antes de actualizaciones importantes.",
                    NavegarAntesDeMostrar = () => btnConfiguracion.PerformClick(),
                    ObtenerControlObjetivo = () => btnConfiguracion
                }
            };

            var _tutorialManager = new TutorialGuiadoManager(this, pasos)
            {
                PasoInicialGlobal = 4,
                TotalPasosGlobales = 3 + pasos.Count,
                TextoBotonFinal = "🎓 Finalizar Tour",
                EsEtapaIntermedia = false
            };
            _tutorialManager.Iniciar();
        }

        /* ===================================================== */
        /* NAVEGACIÓN Y SELECCIÓN UNIFICADA                      */
        /* ===================================================== */

        private void NavegarA<T>(object sender, string nombreModulo, Action<T> alAbrir = null) where T : Form
        {
            if (typeof(T) != typeof(FrmAcceso) &&
                GestorBiometrico.Instancia.ModoActual == ModoBiometrico.Verificacion)
            {
                GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Inactivo, -1);
            }

            panelContenedor.NavegarAFormularioCacheado<T>(
                sender as Button,
                alAbrir,
                btn => SeleccionarBoton(btn),
                nombreModulo
            );

            Form formActivo = panelContenedor.Controls.OfType<Form>().FirstOrDefault(f => f.Visible);
            CompatibilidadUI.SanitizarControlesRecursivo(formActivo ?? (Control)panelContenedor);
        }

        public void SeleccionarBoton(Button boton)
        {
            botonSeleccionado = boton;
            MetodosReutilizables.SeleccionarBotonMenu(MenuVertical, boton);
            CompatibilidadUI.SanitizarControlesRecursivo(MenuVertical);
        }

        public void SeleccionarBotonMembresias() => SeleccionarBoton(btnMembresias);

        public void AbrirFormMembresias(string dni) => NavegarA<FrmMembresias>(btnMembresias, "Membresías", frm => frm.RegistrarNuevaMembresiaDesdeSocio(dni));

        private void btnAcceso_Click(object sender, EventArgs e) =>
            NavegarA<FrmAcceso>(sender, "verificación", frm =>
            {
                frm.ActivarVerificacionSiCorresponde();
                frm.FocalizarInputDni();
            });

        private void btnSocios_Click(object sender, EventArgs e) =>
            NavegarA<FrmSocio>(sender, "Socios", frm => frm.InicializarFormulario());

        private void btnMembresias_Click(object sender, EventArgs e) =>
            NavegarA<FrmMembresias>(sender, "Membresías", frm => frm.InicializarFormulario());

        private void btnAsistencia_Click(object sender, EventArgs e) =>
            NavegarA<FrmAsistencia>(sender, "Asistencia", frm => frm.InicializarFormulario());

        private void btnVentas_Click(object sender, EventArgs e) =>
            NavegarA<FrmVentas>(sender, "Ventas", frm => frm.InicializarFormulario(SesionUsuario.Dni));

        private void btnAjustes_Click(object sender, EventArgs e) =>
            NavegarA<FrmConfiguracion>(sender, "Ajustes", frm => frm.InicializarFormulario());

        private void btnAdministracion_Click(object sender, EventArgs e) =>
            NavegarA<FrmAdministracion>(sender, "Administración", admin => admin.InicializarFormulario());

        private void btnCaja_Click(object sender, EventArgs e)
        {
            NavegarA<FrmCaja>(sender, "Caja", caja =>
            {
                ActualizarDatosSesionEnBarra();

                // 🌟 Le ordenamos a la Caja que actualice su submódulo actual
                caja.ActualizarSubModuloActivo();
            });
        }

        /* ===================================================== */
        /* OTROS MÉTODOS Y CONFIGURACIÓN                         */
        /* ===================================================== */

        private void AplicarIdentidadGimnasio()
        {
            this.Text = ConfigGimnasio.Nombre;
            CargarLogo();
        }

        private void CargarLogo()
        {
            ConfigGimnasio.CargarLogo(
                roundedPictureBox1,
                anchoMax: 216,
                altoMax: 81, // 216x81 (8:3 exacto)
                centrarHorizontal: true,
                posY: 12
            );
        }


        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        public void AplicarTema()
        {
            BarraTitulo.BackColor = TemaManager.FondoSecundario;
            flpDatosUsuario.BackColor = TemaManager.FondoSecundario;
            MenuVertical.BackColor = TemaManager.FondoSecundario;
            tlpMenuLateral.BackColor = TemaManager.FondoSecundario;
            tlpBotonesMenu.BackColor = TemaManager.FondoSecundario;
            tlpPiePerfil.BackColor = TemaManager.FondoSecundario;

            TemaManager.AplicarTemaGlobal(this);

            foreach (Control ctrl in panelContenedor.Controls)
            {
                if (ctrl is Form formHijo)
                {
                    TemaManager.AplicarTemaGlobal(formHijo);
                    if (formHijo is FrmAcceso acceso) acceso.AplicarEscalaAdaptativaAcceso();
                    if (formHijo is Capa_de_presentacion.FrmConfiguracion cfg) cfg.AplicarTemaLocal();
                    if (formHijo is Capa_de_presentacion.FrmCaja caja) caja.AplicarTemaLocal();
                    if (formHijo is FrmAdministracion admin) admin.AplicarTemaLocal();
                }
            }

            CompatibilidadUI.SanitizarControlesRecursivo(this);

            lblFechaActual.Font = TemaManager.ObtenerFuenteEscalada(lblFechaActual, 4f, FontStyle.Bold);
            lbluser.Font = TemaManager.ObtenerFuenteEscalada(lbluser, -1f, FontStyle.Bold);
            lblusuario.Font = TemaManager.ObtenerFuenteEscalada(lblusuario, -1f, FontStyle.Bold);
            label4.Font = TemaManager.ObtenerFuenteEscalada(label4, -1f, FontStyle.Bold);
            label5.Font = TemaManager.ObtenerFuenteEscalada(label5, -1f, FontStyle.Bold);
            labelNombre.Font = TemaManager.ObtenerFuenteEscalada(labelNombre, -1f, FontStyle.Bold);
            labelRol.Font = TemaManager.ObtenerFuenteEscalada(labelRol, -1f, FontStyle.Bold);
            lblMiPerfil.Font = TemaManager.ObtenerFuenteEscalada(lblMiPerfil, -1f, FontStyle.Bold);
            lblCambiarPerfil.Font = TemaManager.ObtenerFuenteEscalada(lblCambiarPerfil, -1f, FontStyle.Bold);

            CompatibilidadUI.AplicarEnControl(lbluser);
            CompatibilidadUI.AplicarEnControl(lblusuario);
            CompatibilidadUI.AplicarEnControl(lblMinimizar);
            CompatibilidadUI.AplicarEnControl(lblMaximizar);
            CompatibilidadUI.AplicarEnControl(lblRestaurar);
            CompatibilidadUI.AplicarEnControl(lblCerrar);

            AplicarColoresBarraTitulo();
            ReposicionarControlesBarraTitulo();

            if (botonSeleccionado != null)
            {
                SeleccionarBoton(botonSeleccionado);
            }

            this.Resize -= FrmContenedor_ResizeAdaptativo;
            this.Resize += FrmContenedor_ResizeAdaptativo;
            AjustarAnchoMenuLateralAdaptativo();
        }

        private void FrmContenedor_ResizeAdaptativo(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized) return;
            AjustarAnchoMenuLateralAdaptativo();
        }

        private void AplicarColoresBarraTitulo()
        {
            Color colorEtiquetaPerfil = Color.FromArgb(96, 165, 250);   // Celeste/azul suave para "Perfil"
            Color colorEtiquetaRol = Color.FromArgb(251, 191, 36);     // Ámbar/dorado suave para "Rol"
            Color colorSeparador = Color.FromArgb(148, 163, 184);     // Gris azulado suave para ":"
            Color colorValorDato = Color.White;                         // Nombre y rol en blanco limpio

            lbluser.ForeColor = colorEtiquetaPerfil;
            label4.ForeColor = colorSeparador;
            labelNombre.ForeColor = colorValorDato;

            lblusuario.ForeColor = colorEtiquetaRol;
            label5.ForeColor = colorSeparador;
            labelRol.ForeColor = colorValorDato;

            lblFechaActual.ForeColor = Color.FromArgb(226, 232, 240);

            // Botones de ventana en blanco como antes
            lblMinimizar.ForeColor = Color.White;
            lblMaximizar.ForeColor = Color.White;
            lblRestaurar.ForeColor = Color.White;
            lblCerrar.ForeColor = Color.White;
        }

        private void ConfigurarHoverLabels()
        {
            lblMinimizar.MouseEnter += (s, e) => lblMinimizar.BackColor = Color.FromArgb(40, Color.White);
            lblMinimizar.MouseLeave += (s, e) => lblMinimizar.BackColor = Color.Transparent;

            lblMaximizar.MouseEnter += (s, e) => lblMaximizar.BackColor = Color.FromArgb(40, Color.White);
            lblMaximizar.MouseLeave += (s, e) => lblMaximizar.BackColor = Color.Transparent;

            lblRestaurar.MouseEnter += (s, e) => lblRestaurar.BackColor = Color.FromArgb(40, Color.White);
            lblRestaurar.MouseLeave += (s, e) => lblRestaurar.BackColor = Color.Transparent;

            lblCerrar.MouseEnter += (s, e) =>
            {
                lblCerrar.BackColor = Color.FromArgb(220, 53, 69);
                lblCerrar.ForeColor = Color.White;
            };
            lblCerrar.MouseLeave += (s, e) =>
            {
                lblCerrar.BackColor = Color.Transparent;
                lblCerrar.ForeColor = Color.White;
            };

            lblMiPerfil.MouseEnter += (s, e) => lblMiPerfil.BackColor = TemaManager.FondoElemento;
            lblMiPerfil.MouseLeave += (s, e) => lblMiPerfil.BackColor = Color.Transparent;

            lblCambiarPerfil.MouseEnter += (s, e) => lblCambiarPerfil.BackColor = TemaManager.FondoElemento;
            lblCambiarPerfil.MouseLeave += (s, e) => lblCambiarPerfil.BackColor = Color.Transparent;
        }

        private void LblMiPerfil_Paint(object sender, PaintEventArgs e)
        {
            bool estaHover = lblMiPerfil.BackColor == TemaManager.FondoElemento;
            Color fondo = estaHover ? TemaManager.FondoElemento : TemaManager.FondoSecundario;

            e.Graphics.Clear(fondo);

            string texto = "Mi perfil";
            Font fuenteTexto = lblMiPerfil.Font;
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;

            if (CompatibilidadUI.EsWindows7OInferior)
            {
                Size szTxt = TextRenderer.MeasureText(e.Graphics, texto, fuenteTexto, Size.Empty, flags);
                int y = Math.Max(2, (lblMiPerfil.Height - szTxt.Height) / 2);
                TextRenderer.DrawText(e.Graphics, texto, fuenteTexto, new Rectangle(0, y, lblMiPerfil.Width, szTxt.Height), lblMiPerfil.ForeColor, flags);
                return;
            }

            string emoji = "👤";
            using (Font fuenteEmoji = new Font("Segoe UI Emoji", 16f, FontStyle.Regular))
            {
                Size szEmoji = TextRenderer.MeasureText(e.Graphics, emoji, fuenteEmoji, Size.Empty, flags);
                Size szTxt = TextRenderer.MeasureText(e.Graphics, texto, fuenteTexto, Size.Empty, flags);

                int separacion = 4;
                int altoTotal = szEmoji.Height + separacion + szTxt.Height;
                int y = Math.Max(2, (lblMiPerfil.Height - altoTotal) / 2);
                int ancho = lblMiPerfil.Width;

                TextRenderer.DrawText(e.Graphics, emoji, fuenteEmoji, new Rectangle(0, y, ancho, szEmoji.Height), lblMiPerfil.ForeColor, flags);
                y += szEmoji.Height + separacion;

                TextRenderer.DrawText(e.Graphics, texto, fuenteTexto, new Rectangle(0, y, ancho, szTxt.Height), lblMiPerfil.ForeColor, flags);
            }
        }

        private void LblCambiarPerfil_Paint(object sender, PaintEventArgs e)
        {
            bool estaHover = lblCambiarPerfil.BackColor == TemaManager.FondoElemento;
            Color fondo = estaHover ? TemaManager.FondoElemento : TemaManager.FondoSecundario;

            e.Graphics.Clear(fondo);

            string texto = "Cambiar perfil";
            Font fuenteTexto = lblCambiarPerfil.Font;
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;

            if (CompatibilidadUI.EsWindows7OInferior)
            {
                Size szTxt = TextRenderer.MeasureText(e.Graphics, texto, fuenteTexto, Size.Empty, flags);
                int y = Math.Max(2, (lblCambiarPerfil.Height - szTxt.Height) / 2);
                TextRenderer.DrawText(e.Graphics, texto, fuenteTexto, new Rectangle(0, y, lblCambiarPerfil.Width, szTxt.Height), lblCambiarPerfil.ForeColor, flags);
                return;
            }

            string emoji = "🔄";
            using (Font fuenteEmoji = new Font("Segoe UI Emoji", 16f, FontStyle.Regular))
            {
                Size szEmoji = TextRenderer.MeasureText(e.Graphics, emoji, fuenteEmoji, Size.Empty, flags);
                Size szTxt = TextRenderer.MeasureText(e.Graphics, texto, fuenteTexto, Size.Empty, flags);

                int separacion = 4;
                int altoTotal = szEmoji.Height + separacion + szTxt.Height;
                int y = Math.Max(2, (lblCambiarPerfil.Height - altoTotal) / 2);
                int ancho = lblCambiarPerfil.Width;

                TextRenderer.DrawText(e.Graphics, emoji, fuenteEmoji, new Rectangle(0, y, ancho, szEmoji.Height), lblCambiarPerfil.ForeColor, flags);
                y += szEmoji.Height + separacion;

                TextRenderer.DrawText(e.Graphics, texto, fuenteTexto, new Rectangle(0, y, ancho, szTxt.Height), lblCambiarPerfil.ForeColor, flags);
            }
        }

        private void AplicarModoInicio()
        {
            string modo = Properties.Settings.Default.IniciarEn;

            if (modo == "Pantalla Completa")
            {
                this.WindowState = FormWindowState.Maximized;
                lblRestaurar.Visible = true;
                lblMaximizar.Visible = false;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.ClientSize = new Size(1366, 768);
                lblRestaurar.Visible = false;
                lblMaximizar.Visible = true;
            }

            ReposicionarControlesBarraTitulo();
        }

        private bool ConfirmarYCerrarCaja()
        {
            try
            {
                var cajaRepo = new CajaRepositorio();
                DataTable dt = cajaRepo.VerificarCajaAbierta();

                if (dt == null || dt.Rows.Count == 0)
                    return true;

                DataRow fila = dt.Rows[0];

                int idCaja = 0;
                if (dt.Columns.Contains("id_sesion") && fila["id_sesion"] != DBNull.Value)
                    idCaja = Convert.ToInt32(fila["id_sesion"]);
                else if (dt.Columns.Contains("id_caja") && fila["id_caja"] != DBNull.Value)
                    idCaja = Convert.ToInt32(fila["id_caja"]);

                if (idCaja <= 0)
                    return true;

                long montoTeorico = 0;
                if (dt.Columns.Contains("monto_inicial") && fila["monto_inicial"] != DBNull.Value)
                    montoTeorico += Convert.ToInt64(fila["monto_inicial"]);
                if (dt.Columns.Contains("ingresos_efectivo") && fila["ingresos_efectivo"] != DBNull.Value)
                    montoTeorico += Convert.ToInt64(fila["ingresos_efectivo"]);
                if (dt.Columns.Contains("egresos_efectivo") && fila["egresos_efectivo"] != DBNull.Value)
                    montoTeorico -= Convert.ToInt64(fila["egresos_efectivo"]);

                MessageBox.Show(
                    "⚠️ Hay una caja abierta. Debe realizar el cierre de caja antes de salir del sistema.",
                    "Cierre de caja obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                using (FrmCerrarCaja frmCierre = new FrmCerrarCaja(idCaja, montoTeorico))
                {
                    OverlayHelper.MostrarDialogoConOverlay(this, frmCierre);
                }

                MessageBox.Show(
                    "ℹ️ Se canceló el cierre de caja. Se canceló la salida del sistema.",
                    "Cierre cancelado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 No se pudo verificar la caja abierta:\n{ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("🚨 Error al mover la ventana: " + ex.Message, "Error de Interfaz", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblMinimizar_Click(object sender, EventArgs e) => this.WindowState = FormWindowState.Minimized;

        private void lblRestaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            this.Size = new Size(1366, 768);
            lblRestaurar.Visible = false;
            lblMaximizar.Visible = true;
            ReposicionarControlesBarraTitulo();
        }

        private void lblMaximizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            lblRestaurar.Visible = true;
            lblMaximizar.Visible = false;
            ReposicionarControlesBarraTitulo();
        }

        private void lblCerrar_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("❓ ¿Está seguro de que desea salir del programa?", "Confirmación de salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (ConfirmarYCerrarCaja())
                {
                    Close();
                }
            }
        }

        private void timerFechaHora_Tick(object sender, EventArgs e)
        {
            string fecha = DateTime.Now.ToString("dddd d 'de' MMMM", new CultureInfo("es-AR"));
            string fechaCapitalizada = char.ToUpper(fecha[0]) + fecha.Substring(1);
            string hora = DateTime.Now.ToString("HH:mm:ss");

            string textoFecha = $"📅 {fechaCapitalizada}  |  ⏰ {hora}";
            lblFechaActual.Text = CompatibilidadUI.SanitizarTexto(textoFecha);
            ReposicionarControlesBarraTitulo();
        }

        private void lblMiPerfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SesionUsuario.Dni)) return;

            FrmPerfiles frmMiPerfil = new FrmPerfiles
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                Visible = false
            };

            this.Controls.Add(frmMiPerfil);

            frmMiPerfil.AbrirMiPerfil(() =>
            {
                ActualizarDatosSesionEnBarra();
                this.Controls.Remove(frmMiPerfil);
                frmMiPerfil.Dispose();
            });
        }

        private void lblCambiarPerfil_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("❓ ¿Desea cambiar de Perfil?", "Cambiar perfil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!CerrarCajaParaCambioPerfil())
                return;

            AbrirLoginYReiniciarSesion();
        }

        private bool CerrarCajaParaCambioPerfil()
        {
            try
            {
                var cajaRepo = new CajaRepositorio();
                DataTable dt = cajaRepo.VerificarCajaAbierta();

                if (dt == null || dt.Rows.Count == 0)
                    return true;

                DataRow fila = dt.Rows[0];

                int idCaja = 0;
                if (dt.Columns.Contains("id_sesion") && fila["id_sesion"] != DBNull.Value)
                    idCaja = Convert.ToInt32(fila["id_sesion"]);
                else if (dt.Columns.Contains("id_caja") && fila["id_caja"] != DBNull.Value)
                    idCaja = Convert.ToInt32(fila["id_caja"]);

                if (idCaja <= 0)
                    return true;

                long montoTeorico = 0;
                if (dt.Columns.Contains("monto_inicial") && fila["monto_inicial"] != DBNull.Value)
                    montoTeorico += Convert.ToInt64(fila["monto_inicial"]);
                if (dt.Columns.Contains("ingresos_efectivo") && fila["ingresos_efectivo"] != DBNull.Value)
                    montoTeorico += Convert.ToInt64(fila["ingresos_efectivo"]);
                if (dt.Columns.Contains("egresos_efectivo") && fila["egresos_efectivo"] != DBNull.Value)
                    montoTeorico -= Convert.ToInt64(fila["egresos_efectivo"]);

                MessageBox.Show(
                    "⚠️ Hay una caja abierta. Debe realizar el cierre de caja antes de cambiar de perfil.",
                    "Cierre de caja obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                using (FrmCerrarCaja frmCierre = new FrmCerrarCaja(idCaja, montoTeorico))
                {
                    frmCierre.CerrarAplicacionAlFinalizar = false;
                    OverlayHelper.MostrarDialogoConOverlay(this, frmCierre);

                    if (frmCierre.DialogResult == DialogResult.OK)
                        return true;
                }

                MessageBox.Show(
                    "ℹ️ Se canceló el cierre de caja. Se canceló el cambio de perfil.",
                    "Cierre cancelado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 No se pudo verificar la caja abierta:\n{ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void AbrirLoginYReiniciarSesion()
        {
            SesionUsuario.Dni = string.Empty;
            SesionUsuario.Nombre = string.Empty;
            SesionUsuario.Rol = string.Empty;
            SesionUsuario.IdRol = 0;
            SesionUsuario.IdSesionCaja = 0;

            GestorBiometrico.Instancia.EstablecerModo(ModoBiometrico.Inactivo, -1);

            timerFechaHora.Stop();

            FrmLogin loginExistente = Application.OpenForms.OfType<FrmLogin>().FirstOrDefault();
            if (loginExistente != null && !loginExistente.IsDisposed)
            {
                loginExistente.PrepararParaNuevoIngreso();
                loginExistente.Show();
                loginExistente.BringToFront();
            }
            else
            {
                FrmLogin nuevoLogin = new FrmLogin();
                nuevoLogin.Show();
            }

            this.Dispose();
        }

        public void AbrirFormMembresiasParaRenovar(string dni) =>
            NavegarA<FrmMembresias>(btnMembresias, "Membresías", frm => frm.RenovarMembresiaDesdeSocio(dni));

        private void AjustarAnchoMenuLateralAdaptativo()
        {
            if (MenuVertical == null || MenuVertical.IsDisposed) return;

            int anchoTotal = this.ClientSize.Width;
            int anchoMenu;

            if (anchoTotal <= 1060)
                anchoMenu = 190;
            else if (anchoTotal <= 1280)
                anchoMenu = 225;
            else
                anchoMenu = 280;

            if (MenuVertical.Width != anchoMenu)
            {
                MenuVertical.Width = anchoMenu;
            }

            int anchoLogo = Math.Max(140, anchoMenu - 18);
            int altoLogo = Math.Min(81, (int)(anchoLogo * 3.0 / 8.0));
            ConfigGimnasio.CargarLogo(
                roundedPictureBox1,
                anchoMax: anchoLogo,
                altoMax: altoLogo,
                centrarHorizontal: true,
                posY: 10
            );

            bool compacto = anchoTotal <= 1100;
            float deltaBtn = compacto ? -1.5f : 0f;

            foreach (Control ctrl in tlpBotonesMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Font = TemaManager.ObtenerFuenteEscalada(btn, deltaBtn, FontStyle.Bold);
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(compacto ? 4 : 8, 0, compacto ? 4 : 8, 0);
                }
            }

            ReposicionarControlesBarraTitulo();
        }
    }
}