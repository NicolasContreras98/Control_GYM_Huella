using Control_Gym.ClasesAuxiliares;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmBaseCRUD : Form
    {
        protected enum ModoOperacion { Registrando, Modificando }
        protected ModoOperacion modoActual;
        public enum TipoFiltroFecha { Dia, Mes, Anio, Todos }
        protected TipoFiltroFecha filtroFechaActual = TipoFiltroFecha.Todos;
        protected string EntidadFiltro { get; set; } = "registros";
        protected bool FiltroFechaActivo { get; set; } = true;
        protected bool FiltroEstadoActivo { get; set; } = true;
        protected TipoFiltroFecha FiltroFechaPorDefecto { get; set; } = TipoFiltroFecha.Mes;
        protected bool _inicializado = false;
        private float _tamanoFuenteTituloBase = 16f;
        private bool _ajustandoTitulo = false;
        private bool _puedeVer = true;
        private Label _lblSinPermisoVer;
        private Form _formOverlay;
        private Form _formModalHost;
        private int _anchoModalOriginal;
        private int _altoModalOriginal;
        private int _anchoHostModal;
        private int _altoHostModal;
        private bool _cerrandoModalInternamente = false;
        private bool _modalAbiertoOEnCola = false;
        private List<ValidadorCamposModal> _validadoresVinculados;
        protected virtual Size ObtenerTamanoMinimoModal() => new Size(520, 300);
        protected bool _mostrarBotonVolverPorDefecto = false;

        protected bool PuedeVer
        {
            get => _puedeVer;
            set
            {
                _puedeVer = value;
                AplicarEstadoVistaGrilla();
                if (!_puedeVer)
                {
                    AplicarPermisoFiltros(false);
                }
                EvaluarEstadoBotones();
            }
        }

        protected bool PuedeNuevo { get; set; } = true;
        protected bool PuedeEditar { get; set; } = true;
        protected bool PuedeDesactivar { get; set; } = true;
        protected bool PuedeEspecial { get; set; } = true;
        protected bool EstadoActivoSeleccionado { get; set; } = true;
        protected int CriterioFechaSeleccionado { get; set; } = 1;

        public FrmBaseCRUD()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Eventos de visibilidad para ajustar tamaño de botones CRUD
            this.btnNuevo.VisibleChanged += new System.EventHandler((s, e) => this.AjustarTamañoBotonesCRUD());
            this.btnEditar.VisibleChanged += new System.EventHandler((s, e) => this.AjustarTamañoBotonesCRUD());
            this.btnDesactivar.VisibleChanged += new System.EventHandler((s, e) => this.AjustarTamañoBotonesCRUD());
            this.btnEspecial.VisibleChanged += new System.EventHandler((s, e) => this.AjustarTamañoBotonesCRUD());
            if (this.flpBotonesCRUD != null)
            {
                this.flpBotonesCRUD.VisibleChanged += (s, e) =>
                {
                    if (this.flpBotonesCRUD.Visible)
                        this.AjustarTamañoBotonesCRUD();
                };
            }

            _tamanoFuenteTituloBase = this.lblTituloModulo.Font?.Size ?? 16f;
            this.lblTituloModulo.TextChanged += (s, e) => this.AjustarTituloModulo();
            this.lblTituloModulo.FontChanged += (s, e) =>
            {
                if (!_ajustandoTitulo && this.lblTituloModulo.Font != null)
                    _tamanoFuenteTituloBase = this.lblTituloModulo.Font.Size;
                this.AjustarTituloModulo();
            };
            this.pnlTituloModulo.Resize += (s, e) => this.AjustarTituloModulo();

            if (dgvGrilla != null)
            {
                dgvGrilla.DataSourceChanged += (s, e) =>
                {
                    if (!_aplicandoPagina)
                    {
                        InterceptarFuenteDatosParaPaginar();
                    }
                };

                dgvGrilla.Resize += (s, e) =>
                {
                    if (_inicializado && (_dvOriginalReferencia != null || _listaOriginalReferencia != null) && !_aplicandoPagina)
                    {
                        RecalcularPaginacionPorCambioTamano();
                    }
                };

                dgvGrilla.DataBindingComplete += (s, e) =>
                {
                    OcultarColumnasID(); // 🌟 Inyección automática para todas las grillas heredadas
                    CompatibilidadUI.AplicarEnControl(dgvGrilla);
                    dgvGrilla.ClearSelection();
                    EvaluarEstadoBotones();
                };

                dgvGrilla.SelectionChanged += (s, e) =>
                {
                    EvaluarEstadoBotones();
                };
            }

            if (tlpCalendarioDias != null)
            {
                typeof(TableLayoutPanel).InvokeMember("DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                    null, tlpCalendarioDias, new object[] { true });
            }

            this.Load += (s, e) =>
            {
                if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                {
                    InicializarFormulario();
                    AjustarTamañoBotonesCRUD();
                }
            };

            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible && !this.DesignMode && _inicializado && PuedeVer)
                {
                    CargarGrilla();
                }
            };
        }

        internal void RefrescarTemaCRUD()
        {
            ConstruirCalendarioCustom();
            ActualizarUISelectores();
            CompatibilidadUI.SanitizarControlesRecursivo(this);
        }

        protected bool TieneBotonesCRUDVisibles()
        {
            return PuedeNuevo || PuedeEditar || PuedeDesactivar || PuedeEspecial;
        }

        private void AjustarTituloModulo()
        {
            if (_ajustandoTitulo || tlpHeaderSuperior == null || lblTituloModulo == null) return;

            _ajustandoTitulo = true;
            try
            {
                bool pantallaChica = EsPantallaChica();
                bool expandirEnHeader = TieneBotonesCRUDVisibles() || (pnlSidebarFiltros != null && !pnlSidebarFiltros.Visible);

                float delta = pantallaChica ? -2f : 0f;
                Font fuenteObjetivo = TemaManager.ObtenerFuenteEscalada(lblTituloModulo, delta, FontStyle.Bold);

                if (lblTituloModulo.Font == null ||
                    !string.Equals(lblTituloModulo.Font.FontFamily.Name, fuenteObjetivo.FontFamily.Name, StringComparison.OrdinalIgnoreCase) ||
                    Math.Abs(lblTituloModulo.Font.Size - fuenteObjetivo.Size) > 0.05f ||
                    lblTituloModulo.Font.Style != fuenteObjetivo.Style)
                {
                    lblTituloModulo.Font = fuenteObjetivo;
                }
                else
                {
                    fuenteObjetivo.Dispose();
                }

                if (expandirEnHeader)
                {
                    int anchoTexto = TextRenderer.MeasureText(lblTituloModulo.Text ?? string.Empty, lblTituloModulo.Font).Width;
                    float anchoMinimo = pantallaChica ? 220f : 320f;
                    float anchoPorTexto = anchoTexto + (pantallaChica ? 28f : 44f);

                    tlpHeaderSuperior.ColumnStyles[0].SizeType = SizeType.Absolute;
                    tlpHeaderSuperior.ColumnStyles[0].Width = Math.Max(anchoMinimo, anchoPorTexto);
                    tlpHeaderSuperior.ColumnStyles[1].SizeType = SizeType.Percent;
                    tlpHeaderSuperior.ColumnStyles[1].Width = 100f;
                }
                else
                {
                    tlpHeaderSuperior.ColumnStyles[0].SizeType = SizeType.Percent;
                    tlpHeaderSuperior.ColumnStyles[0].Width = 100f;
                    tlpHeaderSuperior.ColumnStyles[1].SizeType = SizeType.Absolute;
                    tlpHeaderSuperior.ColumnStyles[1].Width = 0f;
                }
            }
            finally
            {
                _ajustandoTitulo = false;
            }
        }

        protected void ActualizarLayoutSuperiorYGrilla()
        {
            if (tlpContenedorPrincipal == null || tlpHeaderSuperior == null || pnlGrilla == null) return;

            bool tieneCRUD = TieneBotonesCRUDVisibles();
            bool sidebarVisible = pnlSidebarFiltros != null && pnlSidebarFiltros.Visible;

            if (flpBotonesCRUD != null)
            {
                flpBotonesCRUD.Visible = tieneCRUD;
            }

            tlpContenedorPrincipal.SuspendLayout();
            try
            {
                if (!tieneCRUD && sidebarVisible)
                {
                    // Sin botones CRUD y con filtros laterales: el título queda sobre los filtros y la grilla sube hasta arriba
                    if (tlpContenedorPrincipal.GetColumnSpan(tlpHeaderSuperior) != 1)
                        tlpContenedorPrincipal.SetColumnSpan(tlpHeaderSuperior, 1);

                    if (tlpContenedorPrincipal.GetRow(pnlGrilla) != 0 || tlpContenedorPrincipal.GetColumn(pnlGrilla) != 1)
                        tlpContenedorPrincipal.SetCellPosition(pnlGrilla, new TableLayoutPanelCellPosition(1, 0));

                    if (tlpContenedorPrincipal.GetRowSpan(pnlGrilla) != 2)
                        tlpContenedorPrincipal.SetRowSpan(pnlGrilla, 2);

                    pnlGrilla.Margin = new Padding(10, 0, 0, 18);
                }
                else
                {
                    // Con botones CRUD (o sin filtros laterales): el header superior ocupa todo el ancho y la grilla va debajo
                    if (tlpContenedorPrincipal.GetRowSpan(pnlGrilla) != 1)
                        tlpContenedorPrincipal.SetRowSpan(pnlGrilla, 1);

                    if (tlpContenedorPrincipal.GetRow(pnlGrilla) != 1 || tlpContenedorPrincipal.GetColumn(pnlGrilla) != 1)
                        tlpContenedorPrincipal.SetCellPosition(pnlGrilla, new TableLayoutPanelCellPosition(1, 1));

                    if (tlpContenedorPrincipal.GetColumnSpan(tlpHeaderSuperior) != 2)
                        tlpContenedorPrincipal.SetColumnSpan(tlpHeaderSuperior, 2);

                    pnlGrilla.Margin = sidebarVisible
                        ? new Padding(10, 10, 0, 18)
                        : new Padding(0, 10, 0, 18);
                }
            }
            finally
            {
                tlpContenedorPrincipal.ResumeLayout(true);
            }

            AjustarTituloModulo();

            if (tieneCRUD)
            {
                tlpHeaderSuperior.PerformLayout();
                AjustarTamañoBotonesCRUD();
            }
        }

        protected string ConstruirFiltroFechaSQL(string nombreColumnaFecha)
        {
            if (!FiltroFechaActivo || filtroFechaActual == TipoFiltroFecha.Todos || string.IsNullOrEmpty(nombreColumnaFecha))
                return string.Empty;

            DateTime fIni, fFin;

            if (filtroFechaActual == TipoFiltroFecha.Dia)
            {
                fIni = dtpFiltroMes.Value.Date;
                fFin = fIni;
            }
            else if (filtroFechaActual == TipoFiltroFecha.Mes)
            {
                fIni = new DateTime(dtpFiltroMes.Value.Year, dtpFiltroMes.Value.Month, 1);
                fFin = fIni.AddMonths(1).AddDays(-1);
            }
            else // Anio
            {
                fIni = new DateTime(dtpFiltroMes.Value.Year, 1, 1);
                fFin = new DateTime(dtpFiltroMes.Value.Year, 12, 31);
            }

            string strIni = fIni.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
            string strFin = fFin.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

            return $"{nombreColumnaFecha} >= #{strIni}# AND {nombreColumnaFecha} <= #{strFin} 23:59:59#";
        }

        protected virtual void EvaluarEstadoBotones()
        {
            if (dgvGrilla == null) return;

            bool haySeleccion = PuedeVer && dgvGrilla.SelectedRows.Count > 0;

            btnNuevo.Visible = PuedeNuevo;
            btnEditar.Visible = haySeleccion && PuedeEditar;
            btnDesactivar.Visible = haySeleccion && PuedeDesactivar;
            btnEspecial.Visible = haySeleccion && PuedeEspecial;

            ActualizarLayoutSuperiorYGrilla();
        }

        protected virtual void OcultarColumnasID()
        {
            if (dgvGrilla == null) return;

            foreach (DataGridViewColumn col in dgvGrilla.Columns)
            {
                // 🌟 Oculta si el nombre del control empieza con "colId",
                // si el texto de la cabecera es "ID", o si el mapeo de BD empieza con "id_"
                if (col.Name.StartsWith("colId", StringComparison.OrdinalIgnoreCase) ||
                    col.HeaderText.Equals("ID", StringComparison.OrdinalIgnoreCase) ||
                    col.DataPropertyName.StartsWith("id_", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = false;
                }
            }
        }

        private void flpBotonesCRUD_Resize(object sender, EventArgs e) => AjustarTamañoBotonesCRUD();

        protected virtual void AjustarTamañoBotonesCRUD()
        {
            if (flpBotonesCRUD == null || flpBotonesCRUD.ClientSize.Width <= 0) return;

            flpBotonesCRUD.SuspendLayout();
            flpBotonesCRUD.FlowDirection = FlowDirection.LeftToRight;
            flpBotonesCRUD.WrapContents = false;

            Control[] todosLosBotones = { btnNuevo, btnEditar, btnEspecial, btnDesactivar };
            int botonesVisibles = todosLosBotones.Count(b => b != null && b.Visible);
            if (botonesVisibles == 0)
            {
                flpBotonesCRUD.ResumeLayout();
                return;
            }

            bool pantallaChica = EsPantallaChica();
            int anchoDisponible = Math.Max(200, flpBotonesCRUD.ClientSize.Width - flpBotonesCRUD.Padding.Horizontal - (botonesVisibles * (pantallaChica ? 8 : 15)));
            int anchoIdeal = pantallaChica ? 145 : 200;
            int anchoMinimo = pantallaChica ? 105 : 140;
            int anchoBotonFijo = Math.Min(anchoIdeal, Math.Max(anchoMinimo, anchoDisponible / botonesVisibles));
            int altoBotonFijo = pantallaChica ? 38 : 45;

            int margenTop = (flpBotonesCRUD.ClientSize.Height - altoBotonFijo) / 2;
            if (margenTop < 0) margenTop = 0;

            int indice = 0;
            if (flpBotonesCRUD.Controls.Contains(btnNuevo)) flpBotonesCRUD.Controls.SetChildIndex(btnNuevo, indice++);
            if (flpBotonesCRUD.Controls.Contains(btnEditar)) flpBotonesCRUD.Controls.SetChildIndex(btnEditar, indice++);
            if (flpBotonesCRUD.Controls.Contains(btnEspecial)) flpBotonesCRUD.Controls.SetChildIndex(btnEspecial, indice++);
            if (flpBotonesCRUD.Controls.Contains(btnDesactivar)) flpBotonesCRUD.Controls.SetChildIndex(btnDesactivar, indice++);

            int separacionDerecha = pantallaChica ? 8 : 15;
            foreach (Control btn in todosLosBotones)
            {
                if (btn != null && btn.Visible)
                {
                    btn.Width = anchoBotonFijo;
                    btn.Height = altoBotonFijo;
                    btn.Margin = new Padding(0, margenTop, separacionDerecha, 0);
                }
            }

            flpBotonesCRUD.ResumeLayout();
        }

        protected void ConfigurarFiltros(bool mostrarEstado, bool mostrarFechas, string nombreEntidadPlural)
        {
            EntidadFiltro = nombreEntidadPlural;
            FiltroEstadoActivo = mostrarEstado;
            FiltroFechaActivo = mostrarFechas;

            lblFiltroEstadoBase.Visible = mostrarEstado;
            tlpFiltroEstado.Visible = mostrarEstado;
            if (mostrarEstado) EstadoActivoSeleccionado = true;

            lblCriterioFecha.Visible = mostrarFechas;
            tlpFiltroFecha.Visible = mostrarFechas;
            pnlContenedorCalendario.Visible = mostrarFechas;

            ReordenarLayoutFiltros();
            ActualizarUISelectores();
        }

        public virtual void ReordenarLayoutFiltros()
        {
            bool pantallaChica = EsPantallaChica();
            float anchoSidebar = pantallaChica ? 245f : 320f;

            if (tlpContenedorPrincipal != null && tlpContenedorPrincipal.ColumnStyles.Count > 0)
            {
                tlpContenedorPrincipal.ColumnStyles[0].SizeType = SizeType.Absolute;
                tlpContenedorPrincipal.ColumnStyles[0].Width = (pnlSidebarFiltros != null && pnlSidebarFiltros.Visible) ? anchoSidebar : 0f;
            }

            if (pnlSidebarFiltros != null && pnlSidebarFiltros.Parent is TableLayoutPanel tlpMain)
            {
                int col = tlpMain.GetColumn(pnlSidebarFiltros);
                if (col >= 0 && col < tlpMain.ColumnStyles.Count)
                {
                    tlpMain.ColumnStyles[col].SizeType = SizeType.Absolute;
                    tlpMain.ColumnStyles[col].Width = pnlSidebarFiltros.Visible ? anchoSidebar : 0f;
                }

                ActualizarLayoutSuperiorYGrilla();
            }

            if (tlpContenedorPrincipal != null && tlpContenedorPrincipal.RowStyles.Count > 0)
            {
                tlpContenedorPrincipal.Padding = pantallaChica
                    ? new Padding(10, 10, 10, 4)
                    : new Padding(18, 18, 18, 5);
                tlpContenedorPrincipal.RowStyles[0].SizeType = SizeType.Absolute;
                tlpContenedorPrincipal.RowStyles[0].Height = pantallaChica ? 56f : 75f;
            }

            bool verBuscar = true;
            bool verEstado = FiltroEstadoActivo;
            bool verCriterio = FiltroFechaActivo;

            if (tlpFiltrosTop.RowStyles.Count >= 6)
            {
                float altoLabel = pantallaChica ? 22f : 28f;
                float altoInput = pantallaChica ? 32f : 40f;
                float altoGrupo = pantallaChica ? 38f : 50f;

                tlpFiltrosTop.RowStyles[0].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[0].Height = verBuscar ? altoLabel : 0f;
                tlpFiltrosTop.RowStyles[1].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[1].Height = verBuscar ? altoInput : 0f;
                tlpFiltrosTop.RowStyles[2].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[2].Height = verEstado ? altoLabel : 0f;
                tlpFiltrosTop.RowStyles[3].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[3].Height = verEstado ? altoGrupo : 0f;
                tlpFiltrosTop.RowStyles[4].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[4].Height = verCriterio ? altoLabel : 0f;
                tlpFiltrosTop.RowStyles[5].SizeType = SizeType.Absolute; tlpFiltrosTop.RowStyles[5].Height = verCriterio ? altoGrupo : 0f;
            }

            float alturaFiltrosTopCalc = pantallaChica ? 12f : 20f;
            if (verBuscar) alturaFiltrosTopCalc += pantallaChica ? 54f : 68f;
            if (verEstado) alturaFiltrosTopCalc += pantallaChica ? 60f : 78f;
            if (verCriterio) alturaFiltrosTopCalc += pantallaChica ? 60f : 78f;

            pnlFiltrosTop.Visible = (verBuscar || verEstado || verCriterio);

            tlpSidebarFiltros.Padding = pantallaChica ? new Padding(8) : new Padding(14);
            tlpSidebarFiltros.RowStyles[0].SizeType = SizeType.Absolute;
            tlpSidebarFiltros.RowStyles[0].Height = pantallaChica ? 42f : 55f;

            tlpSidebarFiltros.RowStyles[1].SizeType = SizeType.Absolute;
            tlpSidebarFiltros.RowStyles[1].Height = pnlFiltrosTop.Visible ? alturaFiltrosTopCalc : 0f;

            // Calendario un poco más compacto para liberar espacio abajo
            bool verCalendario = FiltroFechaActivo;
            tlpSidebarFiltros.RowStyles[2].SizeType = SizeType.Absolute;
            tlpSidebarFiltros.RowStyles[2].Height = verCalendario ? (pantallaChica ? 195f : 225f) : 0f;

            bool verBotonExtra = btnAdministrarExtra != null && btnAdministrarExtra.Visible;
            // No usar btnVolver.Visible: da false mientras el formulario (o su padre) esta oculto.
            bool verVolver = _mostrarBotonVolverPorDefecto;
            float altoFilaBottom = pantallaChica ? 42f : 48f;
            int filasBottomVisibles = 1 + (verBotonExtra ? 1 : 0) + (verVolver ? 1 : 0);

            float alturaFiltrosBottom = (filasBottomVisibles * altoFilaBottom) + 12f;

            tlpSidebarFiltros.RowStyles[3].SizeType = SizeType.Absolute;
            tlpSidebarFiltros.RowStyles[3].Height = alturaFiltrosBottom;

            tlpContenedorCalendario.RowStyles[0].SizeType = SizeType.Absolute; tlpContenedorCalendario.RowStyles[0].Height = pantallaChica ? 26f : 30f;
            tlpContenedorCalendario.RowStyles[1].SizeType = SizeType.Percent; tlpContenedorCalendario.RowStyles[1].Height = 100f;
            tlpContenedorCalendario.RowStyles[2].SizeType = SizeType.Absolute; tlpContenedorCalendario.RowStyles[2].Height = pantallaChica ? 30f : 34f;

            // Cada boton tiene su fila fija: 0 = Limpiar, 1 = Extra, 2 = Volver.
            bool[] filaVisible = { true, verBotonExtra, verVolver };
            for (int i = 0; i < tlpFiltrosBottom.RowStyles.Count && i < filaVisible.Length; i++)
            {
                tlpFiltrosBottom.RowStyles[i].SizeType = SizeType.Absolute;
                tlpFiltrosBottom.RowStyles[i].Height = filaVisible[i] ? altoFilaBottom : 0f;
            }
        }

        protected string ObtenerEstadoFiltroActual() => FiltroEstadoActivo ? (EstadoActivoSeleccionado ? "Activos" : "Inactivos") : "Todos";
        protected string ObtenerCriterioFechaActual() => FiltroFechaActivo ? (CriterioFechaSeleccionado == 1 ? rbFecha1.Text.Replace("🗓️ ", "") : rbFecha2.Text.Replace("🗓️ ", "")) : "";

        protected void AgregarCriterioFecha(string criterio)
        {
            string criterioConEmoji = $"🗓️ {criterio}";

            if (string.IsNullOrEmpty(rbFecha1.Text) || rbFecha1.Text == criterioConEmoji)
            {
                rbFecha1.Text = criterioConEmoji;
                rbFecha1.Visible = true;
                CriterioFechaSeleccionado = 1;
                tlpFiltroFecha.ColumnStyles[0].SizeType = SizeType.Percent;
                tlpFiltroFecha.ColumnStyles[0].Width = 100f;
                tlpFiltroFecha.ColumnStyles[1].SizeType = SizeType.Percent;
                tlpFiltroFecha.ColumnStyles[1].Width = 0f;
            }
            else if (string.IsNullOrEmpty(rbFecha2.Text) || rbFecha2.Text == criterioConEmoji)
            {
                rbFecha2.Text = criterioConEmoji;
                rbFecha2.Visible = true;
                tlpFiltroFecha.ColumnStyles[0].SizeType = SizeType.Percent;
                tlpFiltroFecha.ColumnStyles[0].Width = 50f;
                tlpFiltroFecha.ColumnStyles[1].SizeType = SizeType.Percent;
                tlpFiltroFecha.ColumnStyles[1].Width = 50f;
            }
            ActualizarUISelectores();
        }

        private void FiltrosModificados()
        {
            if (FiltroEstadoActivo)
            {
                btnDesactivar.SetTextoSanitizado(EstadoActivoSeleccionado ? "🚫 Desactivar" : "✅ Activar");
                btnDesactivar.Tag = EstadoActivoSeleccionado ? "Desactivar" : "Activar";
                TemaManager.AplicarTemaAControl(btnDesactivar);
            }

            FiltrarDatos();
        }

        protected void ConstruirCalendarioCustom()
        {
            if (tlpCalendarioDias == null) return;
            tlpCalendarioDias.SuspendLayout();

            for (int i = tlpCalendarioDias.Controls.Count - 1; i >= 0; i--)
            {
                Control c = tlpCalendarioDias.Controls[i];
                if (tlpCalendarioDias.GetRow(c) > 0)
                {
                    tlpCalendarioDias.Controls.Remove(c);
                    c.Dispose();
                }
            }

            DateTime fechaActual = dtpFiltroMes.Value;
            DateTime primerDiaMes = new DateTime(fechaActual.Year, fechaActual.Month, 1);
            int diasEnMes = DateTime.DaysInMonth(fechaActual.Year, fechaActual.Month);

            int offset = (int)primerDiaMes.DayOfWeek - 1;
            if (offset < 0) offset = 6;

            int dia = 1;
            for (int row = 1; row < 7; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    if (row == 1 && col < offset) continue;
                    if (dia > diasEnMes) break;

                    Label lblDia = new Label
                    {
                        Text = dia.ToString(),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = TemaManager.ObtenerFuente("Regular", -1f),
                        Cursor = Cursors.Hand,
                        Tag = dia,
                        Margin = new Padding(1)
                    };

                    if (dia == fechaActual.Day && filtroFechaActual == TipoFiltroFecha.Dia)
                    {
                        lblDia.BackColor = TemaManager.Acento;
                        lblDia.ForeColor = TemaManager.ColorTextoContraste(TemaManager.Acento);
                        lblDia.Font = TemaManager.ObtenerFuente("Bold", 0f);
                    }
                    else
                    {
                        lblDia.BackColor = Color.Transparent;
                        lblDia.ForeColor = TemaManager.TextoPrincipal;

                        // 🌟 4. FIX: Hover del calendario cambia el BackColor en vez del ForeColor
                        lblDia.MouseEnter += (s, e) =>
                        {
                            Label l = (Label)s;
                            if (l.BackColor != TemaManager.Acento)
                            {
                                l.BackColor = TemaManager.AcentoHover;
                                l.ForeColor = TemaManager.ColorTextoContraste(TemaManager.AcentoHover);
                            }
                        };
                        lblDia.MouseLeave += (s, e) =>
                        {
                            Label l = (Label)s;
                            if (l.BackColor != TemaManager.Acento)
                            {
                                l.BackColor = Color.Transparent;
                                l.ForeColor = TemaManager.TextoPrincipal;
                            }
                        };
                    }

                    lblDia.Click += (s, e) =>
                    {
                        int d = (int)((Label)s).Tag;
                        DateTime nueva = new DateTime(fechaActual.Year, fechaActual.Month, d);
                        CambiarFechaOculta(nueva, TipoFiltroFecha.Dia);
                    };

                    tlpCalendarioDias.Controls.Add(lblDia, col, row);
                    dia++;
                }
            }
            tlpCalendarioDias.ResumeLayout(true);
        }

        public virtual void InicializarFormulario()
        {
            ActualizarLayoutSuperiorYGrilla();
            ActualizarUISelectores();
            ReordenarLayoutFiltros();
            AplicarEstadoVistaGrilla();

            if (PuedeVer)
                CargarGrilla();

            pnlOverlay.Visible = false;
            pnlFormulario.Visible = false;
            EvaluarEstadoBotones();
            if (_mostrarBotonVolverPorDefecto && btnVolver != null)
            {
                btnVolver.Visible = true;
                ReordenarLayoutFiltros();
            }
            _inicializado = true;
        }

        private void AplicarEstadoVistaGrilla()
        {
            if (pnlGrilla == null || dgvGrilla == null) return;

            if (_puedeVer)
            {
                dgvGrilla.Visible = true;
                if (_lblSinPermisoVer != null) _lblSinPermisoVer.Visible = false;
            }
            else
            {
                dgvGrilla.DataSource = null;
                dgvGrilla.Visible = false;
                if (pnlPaginacion != null) pnlPaginacion.Visible = false;

                if (_lblSinPermisoVer == null)
                {
                    _lblSinPermisoVer = new Label
                    {
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    pnlGrilla.Controls.Add(_lblSinPermisoVer);
                }

                _lblSinPermisoVer.Font = TemaManager.ObtenerFuenteEscalada(_lblSinPermisoVer, 0f, FontStyle.Regular);
                _lblSinPermisoVer.SetTextoSanitizado("🔒 Vista de registros oculta según los permisos de su rol.\n\nUtilice el botón '➕ Nuevo' en la barra superior para cargar un registro.");
                _lblSinPermisoVer.ForeColor = TemaManager.TextoSecundario;
                _lblSinPermisoVer.Visible = true;
                _lblSinPermisoVer.BringToFront();
            }
        }

        protected virtual void CargarGrilla() { }
        protected virtual void FiltrarDatos() { }
        protected virtual void GuardarNueva() { }
        protected virtual void GuardarEdicion() { }
        protected virtual void ActivarSeleccionado() { }
        protected virtual void DesactivarSeleccionado() { }
        protected virtual void LimpiarFormularioModal() { }

        protected void VincularValidadorAlBotonGuardar(ValidadorCamposModal validador)
        {
            if (validador == null || btnGuardarModal == null) return;
            validador.VincularBotonGuardar(btnGuardarModal, pnlModalContenido);
        }

        private List<ValidadorCamposModal> ObtenerValidadoresDelFormulario()
        {
            var resultado = new List<ValidadorCamposModal>();
            Type tipo = this.GetType();

            while (tipo != null && tipo != typeof(FrmBaseCRUD) && tipo != typeof(Form))
            {
                FieldInfo[] campos = tipo.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
                foreach (FieldInfo campo in campos)
                {
                    if (typeof(ValidadorCamposModal).IsAssignableFrom(campo.FieldType))
                    {
                        if (campo.GetValue(this) is ValidadorCamposModal val && !resultado.Contains(val))
                            resultado.Add(val);
                    }
                }
                tipo = tipo.BaseType;
            }

            return resultado;
        }

        private void VincularValidadoresAutomaticamente()
        {
            if (btnGuardarModal == null) return;

            if (_validadoresVinculados == null || _validadoresVinculados.Count == 0)
            {
                _validadoresVinculados = ObtenerValidadoresDelFormulario();

                if (_validadoresVinculados.Count == 1)
                {
                    _validadoresVinculados[0].VincularBotonGuardar(btnGuardarModal, pnlModalContenido);
                }
                else if (_validadoresVinculados.Count > 1)
                {
                    foreach (var val in _validadoresVinculados)
                    {
                        val.VincularBotonGuardar(null, pnlModalContenido);
                        val.EstadoGeneralCambiado += _ => SincronizarBotonGuardarConValidadores();
                    }
                }
            }

            SincronizarBotonGuardarConValidadores();
        }

        private void SincronizarBotonGuardarConValidadores()
        {
            if (btnGuardarModal == null) return;

            if (_validadoresVinculados == null || _validadoresVinculados.Count == 0)
            {
                btnGuardarModal.Visible = true;
                return;
            }

            if (_validadoresVinculados.Count == 1)
            {
                _validadoresVinculados[0].VincularBotonGuardar(btnGuardarModal, pnlModalContenido);
            }
            else
            {
                btnGuardarModal.Visible = true;
                btnGuardarModal.Enabled = _validadoresVinculados.All(v => v.PuedeGuardar);
            }
        }

        protected virtual void AbrirModal(ModoOperacion modo, string titulo)
        {
            modoActual = modo;
            lblTituloModal.SetTextoSanitizado(titulo);

            if (modo == ModoOperacion.Registrando)
            {
                LimpiarFormularioModal();
                btnGuardarModal.SetTextoSanitizado("💾 Registrar");
                btnGuardarModal.Tag = "Exito";
            }
            else
            {
                btnGuardarModal.SetTextoSanitizado("💾 Guardar Cambios");
                btnGuardarModal.Tag = "Primario";
            }

            TemaManager.AplicarTemaGlobal(pnlFormulario);
            VincularValidadoresAutomaticamente();

            btnDesactivar.Visible = false;
            btnNuevo.Visible = false;
            btnEditar.Visible = false;
            btnEspecial.Visible = false;

            pnlModalContenido.AutoScroll = false;
            pnlModalContenido.AutoScrollPosition = Point.Empty;

            pnlFormulario.PerformLayout();

            // Permitir que el formulario hijo acomode sus controles
            // antes de calcular el tamaño definitivo del modal.
            PrepararControlesModalAntesDeMedir();

            pnlFormulario.PerformLayout();
            pnlModalContenido.PerformLayout();

            // OJO: en este punto pnlFormulario esta dentro de pnlOverlay (oculto),
            // por eso Control.Visible devuelve false en todos sus hijos. No filtrar por Visible.
            int maxRight = 480;
            int maxBottom = 220;
            foreach (Control ctrl in pnlModalContenido.Controls)
            {
                // Los controles con Dock=Fill todavia tienen el tamano viejo: se miden aparte.
                if (ctrl.Dock == DockStyle.Fill) continue;
                if (ctrl.Right > maxRight) maxRight = ctrl.Right;
                if (ctrl.Bottom > maxBottom) maxBottom = ctrl.Bottom;
            }

            int headerAlto = pnlModalHeader.Height;
            int footerAlto = pnlModalFooter.Height;
            int borde = pnlFormulario.BorderStyle != BorderStyle.None ? 2 : 0;

            TableLayoutPanel tlpModal = pnlModalContenido.Controls
                .OfType<TableLayoutPanel>()
                .FirstOrDefault(t => t.Dock == DockStyle.Fill);

            if (tlpModal != null)
            {
                // Medir sin forzar 780 para que tome el ancho real de sus columnas
                Size pref = tlpModal.GetPreferredSize(Size.Empty);
                maxRight = Math.Max(maxRight, pref.Width);
                maxBottom = Math.Max(maxBottom, pref.Height);
            }

            int anchoDeseado = maxRight + pnlModalContenido.Padding.Horizontal + borde + 24;
            int altoDeseado = maxBottom + pnlModalContenido.Padding.Vertical + headerAlto + footerAlto + borde + 12;

            Size minModal = ObtenerTamanoMinimoModal();
            anchoDeseado = Math.Max(anchoDeseado, minModal.Width);  
            altoDeseado = Math.Max(altoDeseado, Math.Min(minModal.Height, 440));

            Rectangle areaVentana = ObtenerAreaDisponibleModal();

            int maxAncho = Math.Max(480, areaVentana.Width - 48);
            int maxAlto = Math.Max(360, areaVentana.Height - 48);

            _anchoHostModal = Math.Min(anchoDeseado, maxAncho);
            _altoHostModal = Math.Min(altoDeseado, maxAlto);

            int contenidoClienteAncho = _anchoHostModal - borde - pnlModalContenido.Padding.Horizontal;
            int contenidoClienteAlto = _altoHostModal - borde - headerAlto - footerAlto - pnlModalContenido.Padding.Vertical;

            pnlModalContenido.AutoScroll = (maxRight > contenidoClienteAncho) || (maxBottom > contenidoClienteAlto);

            if (!_modalAbiertoOEnCola)
            {
                _modalAbiertoOEnCola = true;
                this.BeginInvoke(new Action(MostrarModalConOverlayHost));
            }
        }

        private void MostrarModalConOverlayHost()
        {
            if (!_modalAbiertoOEnCola) return;

            VincularValidadoresAutomaticamente();

            Form ventanaPadre = OverlayHelper.ObtenerVentanaPadre(this) ?? this;
            Rectangle areaVentana = ObtenerAreaDisponibleModal();

            _anchoModalOriginal = pnlFormulario.Width;
            _altoModalOriginal = pnlFormulario.Height;

            int anchoModal = _anchoHostModal > 0 ? _anchoHostModal : Math.Min(_anchoModalOriginal, areaVentana.Width - 48);
            int altoModal = _altoHostModal > 0 ? _altoHostModal : Math.Min(_altoModalOriginal, areaVentana.Height - 48);

            _formOverlay = OverlayHelper.CrearOverlay(this);

            _formModalHost = new Form
            {
                AutoScaleMode = AutoScaleMode.None,
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = pnlFormulario.BackColor,
                Size = new Size(anchoModal, altoModal),
                Location = new Point(
                    areaVentana.Left + (areaVentana.Width - anchoModal) / 2,
                    areaVentana.Top + (areaVentana.Height - altoModal) / 2
                )
            };

            pnlOverlay.Controls.Remove(pnlFormulario);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Visible = true;
            _formModalHost.Controls.Add(pnlFormulario);

            _formModalHost.Shown += (s, e) =>
            {
                pnlFormulario.PerformLayout();

                // Ajustar el panel al ancho real del formulario.
                if (this is FrmPerfiles perfiles)
                    perfiles.AjustarPanelContenidoAlAnchoDelModal();

                pnlModalContenido.PerformLayout();

                RecalcularScrollModalConViewportReal();

                if (_validadoresVinculados != null && modoActual == ModoOperacion.Modificando)
                {
                    foreach (var val in _validadoresVinculados)
                        val.ConfirmarEstadoInicialEdicion();
                }
                SincronizarBotonGuardarConValidadores();
            };

            _formModalHost.FormClosing += (s, e) =>
            {
                if (!_cerrandoModalInternamente)
                {
                    e.Cancel = true;
                    OcultarModal();
                }
            };

            try
            {
                _formModalHost.ShowDialog(_formOverlay);
            }
            finally
            {
                LimpiarRecursosOverlayYModal(ventanaPadre);
            }
        }

        protected virtual void OcultarModal()
        {
            if (_formModalHost != null && _formModalHost.Visible)
            {
                _cerrandoModalInternamente = true;
                _formModalHost.DialogResult = DialogResult.Cancel;
                return;
            }

            Form ventanaPadre = OverlayHelper.ObtenerVentanaPadre(this) ?? this;
            LimpiarRecursosOverlayYModal(ventanaPadre);
        }

        private void LimpiarRecursosOverlayYModal(Form ventanaPadre)
        {
            _cerrandoModalInternamente = true;
            try
            {
                if (_formModalHost != null)
                {
                    _formModalHost.Controls.Remove(pnlFormulario);
                }

                pnlFormulario.Dock = DockStyle.None;
                if (_anchoModalOriginal > 0) pnlFormulario.Width = _anchoModalOriginal;
                if (_altoModalOriginal > 0) pnlFormulario.Height = _altoModalOriginal;
                pnlFormulario.Visible = false;
                pnlOverlay.Visible = false;

                if (!pnlOverlay.Controls.Contains(pnlFormulario))
                {
                    pnlOverlay.Controls.Add(pnlFormulario);
                }

                if (_formModalHost != null)
                {
                    _formModalHost.Dispose();
                    _formModalHost = null;
                }

                if (_formOverlay != null)
                {
                    OverlayHelper.CerrarOverlay(_formOverlay, ventanaPadre ?? this);
                    _formOverlay = null;
                }
            }
            finally
            {
                _cerrandoModalInternamente = false;
                _modalAbiertoOEnCola = false;
            }

            LimpiarFormularioModal();
            AlCerrarModal();
            ActualizarLayoutSuperiorYGrilla();
            ActualizarUISelectores();
            ReordenarLayoutFiltros();
            AplicarEstadoVistaGrilla();
            EvaluarEstadoBotones();
        }

        protected virtual void AlCerrarModal() { }

        protected virtual void FinalizarAccionModal(string mensaje)
        {
            OcultarModal();
        }

        private void btnNuevo_Click(object sender, EventArgs e) => AbrirModal(ModoOperacion.Registrando, "➕ Nuevo Registro");
        private void btnEditar_Click(object sender, EventArgs e) { if (CargarDatosDeFilaSeleccionada()) AbrirModal(ModoOperacion.Modificando, "✏️ Editar Registro"); }
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (btnDesactivar.Tag?.ToString() == "Activar")
            {
                ActivarSeleccionado();
            }
            else
            {
                DesactivarSeleccionado();
            }
        }
        private void btnGuardarModal_Click(object sender, EventArgs e) => ProcesarGuardado();
        private void btnCancelarModal_Click(object sender, EventArgs e) => OcultarModal();
        private void txtBuscar_TextChanged(object sender, EventArgs e) => FiltrarDatos();
        private void btnFiltroHoy_Click(object sender, EventArgs e) => CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Dia);

        // 🌟 Eventos de clic para los nuevos botones de filtro (reemplazando a los RadioButtons)
        private void rbEstadoActivo_Click(object sender, EventArgs e)
        {
            EstadoActivoSeleccionado = true;
            ActualizarUISelectores();
            if (_inicializado) FiltrosModificados();
        }

        private void rbEstadoInactivo_Click(object sender, EventArgs e)
        {
            EstadoActivoSeleccionado = false;
            ActualizarUISelectores();
            if (_inicializado) FiltrosModificados();
        }

        private void rbFecha1_Click(object sender, EventArgs e)
        {
            CriterioFechaSeleccionado = 1;
            ActualizarUISelectores();
            if (_inicializado) FiltrosModificados();
        }

        private void rbFecha2_Click(object sender, EventArgs e)
        {
            CriterioFechaSeleccionado = 2;
            ActualizarUISelectores();
            if (_inicializado) FiltrosModificados();
        }

        private void ActualizarUISelectores()
        {
            CultureInfo cultura = new CultureInfo("es-ES");

            string textoMes = cultura.TextInfo.ToTitleCase(dtpFiltroMes.Value.ToString("MMMM", cultura));
            string textoAnio = dtpFiltroMes.Value.ToString("yyyy");

            lblMesText.Text = textoMes;
            lblAnioText.Text = textoAnio;

            Color fondoActivo = TemaManager.Acento;
            Color textoActivo = TemaManager.ColorTextoContraste(fondoActivo);

            // 1. Selector de Mes / Año / Hoy
            lblMesText.BackColor = Color.Transparent;
            lblMesText.ForeColor = TemaManager.TextoPrincipal;
            lblAnioText.BackColor = Color.Transparent;
            lblAnioText.ForeColor = TemaManager.TextoPrincipal;

            btnFiltroHoy.BackColor = TemaManager.FondoSecundario;
            btnFiltroHoy.ForeColor = TemaManager.TextoPrincipal;

            if (filtroFechaActual == TipoFiltroFecha.Mes)
            {
                lblMesText.BackColor = fondoActivo;
                lblMesText.ForeColor = textoActivo;
                lblMesText.Text = textoMes;
            }
            else if (filtroFechaActual == TipoFiltroFecha.Anio)
            {
                lblAnioText.BackColor = fondoActivo;
                lblAnioText.ForeColor = textoActivo;
                lblAnioText.Text = textoAnio;
            }
            else if (filtroFechaActual == TipoFiltroFecha.Dia && dtpFiltroMes.Value.Date == DateTime.Today)
            {
                btnFiltroHoy.BackColor = fondoActivo;
                btnFiltroHoy.ForeColor = textoActivo;
            }

            // 🌟 2. Pintado de Botones de Estado (Centralizado)
            Button[] botonesEstado = { rbEstadoActivo, rbEstadoInactivo };
            foreach (Button btn in botonesEstado)
            {
                if (btn != null && btn.Visible)
                {
                    bool seleccionado = (btn == rbEstadoActivo && EstadoActivoSeleccionado) || (btn == rbEstadoInactivo && !EstadoActivoSeleccionado);
                    btn.Tag = seleccionado ? "FiltroTopSeleccionado" : "FiltroTop";
                    TemaManager.AplicarTemaAControl(btn);
                }
            }

            // 🌟 3. Pintado de Botones de Criterio de Fecha (Centralizado)
            Button[] botonesFecha = { rbFecha1, rbFecha2 };
            foreach (Button btn in botonesFecha)
            {
                if (btn != null && btn.Visible)
                {
                    bool seleccionado = (btn == rbFecha1 && CriterioFechaSeleccionado == 1) || (btn == rbFecha2 && CriterioFechaSeleccionado == 2);
                    btn.Tag = seleccionado ? "FiltroTopSeleccionado" : "FiltroTop";
                    TemaManager.AplicarTemaAControl(btn);
                }
            }
        }

        protected void CambiarFechaOculta(DateTime nuevaFecha, TipoFiltroFecha nuevoFiltro)
        {
            filtroFechaActual = nuevoFiltro;
            dtpFiltroMes.Value = nuevaFecha.Date;
            ConstruirCalendarioCustom();
            ActualizarUISelectores();
            if (_inicializado) FiltrosModificados();
        }

        private void lblMesText_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value, TipoFiltroFecha.Mes);
        private void lblAnioText_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value, TipoFiltroFecha.Anio);
        private void btnMesAnt_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value.AddMonths(-1), TipoFiltroFecha.Mes);
        private void btnMesSig_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value.AddMonths(1), TipoFiltroFecha.Mes);
        private void btnAnioAnt_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value.AddYears(-1), TipoFiltroFecha.Anio);
        private void btnAnioSig_Click(object sender, EventArgs e) => CambiarFechaOculta(dtpFiltroMes.Value.AddYears(1), TipoFiltroFecha.Anio);

        private void btnLimpiarFiltros_Click(object sender, EventArgs e) => LimpiarFiltros();

        protected virtual void LimpiarFiltros()
        {
            txtBuscar.Clear();
            EstadoActivoSeleccionado = true;
            CriterioFechaSeleccionado = 1;

            // 🌟 Estandarización: Volver a la fecha de hoy con el filtro por defecto de cada formulario
            // Al usar CambiarFechaOculta, se actualiza el calendario, la UI y se filtran los datos automáticamente.
            CambiarFechaOculta(DateTime.Today, FiltroFechaPorDefecto);
        }

        private void ProcesarGuardado()
        {
            if (!ValidarCamposModal()) return;

            if (modoActual == ModoOperacion.Registrando)
                GuardarNueva();
            else
                GuardarEdicion();
        }

        protected void AplicarPermisoFiltros(bool tienePermisoFiltro)
        {
            if (pnlSidebarFiltros != null)
                pnlSidebarFiltros.Visible = tienePermisoFiltro && PuedeVer;

            ReordenarLayoutFiltros();
        }

        #region 📄 PAGINACIÓN AUTOMÁTICA DE GRILLA

        protected bool PaginacionActiva { get; set; } = true;

        private DataView _dvOriginalReferencia = null;
        private List<object> _listaOriginalReferencia = null;
        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        private int _filasPorPagina = 15;
        private int _totalRegistros = 0;
        private bool _aplicandoPagina = false;

        private int CalcularFilasPorPagina()
        {
            if (dgvGrilla == null) return 15;

            int altoHeader = dgvGrilla.ColumnHeadersVisible ? dgvGrilla.ColumnHeadersHeight : 0;
            int altoFila = dgvGrilla.RowTemplate != null && dgvGrilla.RowTemplate.Height > 0
                ? dgvGrilla.RowTemplate.Height
                : 32;

            int altoDisponible = dgvGrilla.ClientSize.Height - altoHeader - 4;
            int calculadas = altoDisponible / altoFila;

            return Math.Max(5, calculadas);
        }

        private void DesuscribirVistaAnterior()
        {
            if (_dvOriginalReferencia != null)
            {
                _dvOriginalReferencia.ListChanged -= VistaOriginal_ListChanged;
                _dvOriginalReferencia = null;
            }
            _listaOriginalReferencia = null;
        }

        private void VistaOriginal_ListChanged(object sender, ListChangedEventArgs e)
        {
            // Se dispara cuando cualquiera de los hijos modifica RowFilter o Sort en su DataView propio
            if (!_aplicandoPagina && _dvOriginalReferencia != null)
            {
                _paginaActual = 1;
                RenderizarPaginaActual();
            }
        }

        private void InterceptarFuenteDatosParaPaginar()
        {
            if (!PaginacionActiva || dgvGrilla == null) return;

            object fuente = dgvGrilla.DataSource;
            DesuscribirVistaAnterior();

            if (fuente == null)
            {
                _totalRegistros = 0;
                _paginaActual = 1;
                _totalPaginas = 1;
                if (pnlPaginacion != null) pnlPaginacion.Visible = false;
                return;
            }

            if (fuente is DataView dv && dv.Table != null)
            {
                // Guardamos la instancia exacta del DataView del formulario hijo (no DefaultView)
                _dvOriginalReferencia = dv;
                _dvOriginalReferencia.ListChanged += VistaOriginal_ListChanged;
            }
            else if (fuente is DataTable dt)
            {
                _dvOriginalReferencia = dt.DefaultView;
                _dvOriginalReferencia.ListChanged += VistaOriginal_ListChanged;
            }
            else if (fuente is IList lista)
            {
                _listaOriginalReferencia = new List<object>();
                foreach (var item in lista) _listaOriginalReferencia.Add(item);
            }
            else
            {
                return;
            }

            _paginaActual = 1;
            RenderizarPaginaActual();
        }

        private void RecalcularPaginacionPorCambioTamano()
        {
            int nuevasFilas = CalcularFilasPorPagina();
            if (nuevasFilas != _filasPorPagina)
            {
                RenderizarPaginaActual();
            }
        }

        private void CalcularRangoPagina(int totalItems, out int inicio, out int cantidad)
        {
            _totalRegistros = totalItems;

            // 2 pasadas por si mostrar/ocultar pnlPaginacion altera el alto disponible de dgvGrilla
            for (int paso = 0; paso < 2; paso++)
            {
                _filasPorPagina = CalcularFilasPorPagina();
                _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)_totalRegistros / _filasPorPagina));
                if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;
                if (_paginaActual < 1) _paginaActual = 1;
                ActualizarBarraPaginacion();
            }

            inicio = (_paginaActual - 1) * _filasPorPagina;
            cantidad = Math.Max(0, Math.Min(_filasPorPagina, _totalRegistros - inicio));
        }

        private void RenderizarPaginaActual()
        {
            if (dgvGrilla == null) return;
            object nuevaFuente = null;

            if (_dvOriginalReferencia != null && _dvOriginalReferencia.Table != null)
            {
                CalcularRangoPagina(_dvOriginalReferencia.Count, out int inicio, out int cantidad);
                DataTable dtPagina = _dvOriginalReferencia.Table.Clone();
                for (int i = inicio; i < inicio + cantidad; i++)
                    dtPagina.ImportRow(_dvOriginalReferencia[i].Row);

                nuevaFuente = dtPagina;
            }
            else if (_listaOriginalReferencia != null)
            {
                CalcularRangoPagina(_listaOriginalReferencia.Count, out int inicio, out int cantidad);
                nuevaFuente = cantidad > 0
                    ? _listaOriginalReferencia.GetRange(inicio, cantidad)
                    : new List<object>();
            }
            else return;

            _aplicandoPagina = true;
            try { dgvGrilla.DataSource = nuevaFuente; }
            finally { _aplicandoPagina = false; }
        }

        private void ActualizarBarraPaginacion()
        {
            if (pnlPaginacion == null) return;

            bool requierePaginar = _totalRegistros > _filasPorPagina && _totalPaginas > 1;
            pnlPaginacion.Visible = requierePaginar;

            if (!requierePaginar) return;

            lblInfoPaginacion.SetTextoSanitizado($"Página {_paginaActual} de {_totalPaginas}  •  ({_totalRegistros} {EntidadFiltro})");
            btnPaginaPrimera.Enabled = _paginaActual > 1;
            btnPaginaAnterior.Enabled = _paginaActual > 1;
            btnPaginaSiguiente.Enabled = _paginaActual < _totalPaginas;
            btnPaginaUltima.Enabled = _paginaActual < _totalPaginas;
        }

        private void btnPaginaPrimera_Click(object sender, EventArgs e)
        {
            if (_paginaActual > 1)
            {
                _paginaActual = 1;
                RenderizarPaginaActual();
            }
        }

        private void btnPaginaAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaActual > 1)
            {
                _paginaActual--;
                RenderizarPaginaActual();
            }
        }

        private void btnPaginaSiguiente_Click(object sender, EventArgs e)
        {
            if (_paginaActual < _totalPaginas)
            {
                _paginaActual++;
                RenderizarPaginaActual();
            }
        }

        private void btnPaginaUltima_Click(object sender, EventArgs e)
        {
            if (_paginaActual < _totalPaginas)
            {
                _paginaActual = _totalPaginas;
                RenderizarPaginaActual();
            }
        }

        #endregion

        protected virtual bool ValidarCamposModal() => true;
        protected virtual bool CargarDatosDeFilaSeleccionada() => true;

        private bool EsPantallaChica()
        {
            int anchoReferencia = this.ClientSize.Width > 0 ? this.ClientSize.Width : (this.Parent?.ClientSize.Width ?? 1366);
            int altoReferencia = this.ClientSize.Height > 0 ? this.ClientSize.Height : (this.Parent?.ClientSize.Height ?? 768);
            return anchoReferencia < 1180 || altoReferencia < 680;
        }

        internal void ConfigurarBotonVolver(bool visible, EventHandler onClick = null)
        {
            if (btnVolver == null) return;

            _mostrarBotonVolverPorDefecto = visible;

            if (onClick != null)
            {
                btnVolver.Click -= onClick;
                btnVolver.Click += onClick;
            }

            btnVolver.Visible = visible;
            ReordenarLayoutFiltros();
        }

        protected virtual void PrepararControlesModalAntesDeMedir()
        {
        }

        private Rectangle ObtenerAreaDisponibleModal()
        {
            Form formularioRaiz = this;

            // Subir hasta el formulario principal.
            while (formularioRaiz.ParentForm != null)
                formularioRaiz = formularioRaiz.ParentForm;

            while (formularioRaiz.Owner != null)
                formularioRaiz = formularioRaiz.Owner;

            Rectangle areaFormulario =
                formularioRaiz.RectangleToScreen(
                    formularioRaiz.ClientRectangle
                );

            Rectangle areaPantalla =
                Screen.FromControl(formularioRaiz).WorkingArea;

            Rectangle areaDisponible =
                Rectangle.Intersect(areaFormulario, areaPantalla);

            if (areaDisponible.Width <= 0 || areaDisponible.Height <= 0)
                return areaPantalla;

            return areaDisponible;
        }

        protected void RecalcularScrollModalConViewportReal()
        {
            if (pnlModalContenido == null)
                return;

            pnlModalContenido.AutoScroll = false;
            pnlModalContenido.AutoScrollMinSize = Size.Empty;
            pnlModalContenido.AutoScrollPosition = Point.Empty;

            pnlModalContenido.PerformLayout();

            int maxRight = 0;
            int maxBottom = 0;

            foreach (Control ctrl in pnlModalContenido.Controls)
            {
                if (!ctrl.Visible || ctrl.Dock == DockStyle.Fill)
                    continue;

                maxRight = Math.Max(
                    maxRight,
                    ctrl.Right + ctrl.Margin.Right
                );

                maxBottom = Math.Max(
                    maxBottom,
                    ctrl.Bottom + ctrl.Margin.Bottom
                );
            }

            int anchoDisponible =
                pnlModalContenido.ClientSize.Width -
                pnlModalContenido.Padding.Horizontal;

            int altoDisponible =
                pnlModalContenido.ClientSize.Height -
                pnlModalContenido.Padding.Vertical;

            pnlModalContenido.AutoScroll =
                maxRight > anchoDisponible ||
                maxBottom > altoDisponible;

            pnlModalContenido.PerformLayout();
        }
    }
}