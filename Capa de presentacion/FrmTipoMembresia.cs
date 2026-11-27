using Control_Gym.Capa_de_datos;
using System;
using System.Data;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_presentacion
{
    public partial class FrmTipoMembresia : FrmBaseCRUD
    {
        private readonly TipoMembresiaRepositorio tipoMembresiaRepo = new TipoMembresiaRepositorio();
        private readonly ValidadorCamposModal _validador = new ValidadorCamposModal();
        private DataView _dvTiposMembresia;

        private int _idViejoEdicion = 0;
        private bool _preguntandoReactivacion = false;
        private string _ultimoNombreConsultado = string.Empty;

        public FrmTipoMembresia()
        {
            InitializeComponent();

            PuedeEspecial = false;
            txtPrecio.MaxLength = 12;
            txtCantidadDias.MaxLength = 5;

            ConfigurarValidacionModal();
            this.BackColorChanged += (s, e) =>
            {
                _validador.ReaplicarColoresTema();
                ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
            };
        }

        private void ConfigurarValidacionModal()
        {
            // Nombre: obligatorio, mínimo 2 caracteres, único en el sistema
            _validador.RegistrarTexto(
                txtNombre,
                "El nombre del tipo de membresía",
                minLength: 2,
                obligatorio: true,
                esDuplicado: nombre =>
                {
                    if (modoActual == ModoOperacion.Registrando)
                        return tipoMembresiaRepo.VerificarEstadoNombre(nombre) != -1;

                    return tipoMembresiaRepo.ExisteNombreEnOtro(nombre, _idViejoEdicion);
                },
                mensajeDuplicado: "⚠️ Ya existe un tipo de membresía con ese nombre."
            );

            txtNombre.TextChanged += (s, e) => _ultimoNombreConsultado = string.Empty;

            // Al salir de Nombre en alta, detecta si pertenece a un plan INACTIVO para ofrecer reactivación directa
            txtNombre.Leave += (s, e) =>
            {
                if (modoActual == ModoOperacion.Registrando &&
                    !btnGuardarModal.Focused && !string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    VerificarYOfrecerReactivacion(txtNombre.Text.Trim());
                }
            };

            // Precio y Cantidad de días: obligatorios y mayores a 0
            _validador.RegistrarMontoONumero(txtPrecio, "El precio", minimo: 1, obligatorio: true);
            _validador.RegistrarMontoONumero(txtCantidadDias, "La cantidad de días", minimo: 1, obligatorio: true);

            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        private bool EsRegistroActivo(DataRow row)
        {
            if (row == null || !row.Table.Columns.Contains("estado") || row["estado"] == DBNull.Value)
                return true;

            return Convert.ToBoolean(row["estado"]);
        }

        /* ===================================================== */
        /* 1) INICIALIZACIÓN (Aprovechamiento FrmBaseCRUD)       */
        /* ===================================================== */
        public override void InicializarFormulario()
        {
            ConfigurarFiltros(mostrarEstado: true, mostrarFechas: false, nombreEntidadPlural: "tipos de membresía");
            EstadoActivoSeleccionado = true;

            base.InicializarFormulario();
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        protected override void LimpiarFiltros()
        {
            txtBuscar.Clear();
            EstadoActivoSeleccionado = true;
            CambiarFechaOculta(DateTime.Today, TipoFiltroFecha.Todos);
        }

        /* ===================================================== */
        /* 2) OBTENCIÓN Y FILTRADO EN MEMORIA (DataView)         */
        /* ===================================================== */
        protected override void CargarGrilla()
        {
            try
            {
                DataTable tablaTipos = tipoMembresiaRepo.ObtenerTodos();
                if (tablaTipos != null)
                {
                    _dvTiposMembresia = new DataView(tablaTipos);
                    dgvGrilla.DataSource = _dvTiposMembresia;
                    FiltrarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error al cargar la grilla:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscaparLikeRowFilter(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;

            return texto
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        protected override void FiltrarDatos()
        {
            if (_dvTiposMembresia == null) return;

            string filtroNombre = EscaparLikeRowFilter(txtBuscar.Text.Trim());
            string estadoSel = ObtenerEstadoFiltroActual();

            string filtroEstado = estadoSel == "Inactivos" ? "estado = False" : "estado = True";
            string filtroTexto = !string.IsNullOrEmpty(filtroNombre) ? $"nombre LIKE '%{filtroNombre}%'" : "";

            _dvTiposMembresia.RowFilter = string.IsNullOrEmpty(filtroTexto) ? filtroEstado : $"{filtroEstado} AND ({filtroTexto})";
        }

        /* ===================================================== */
        /* 3) GESTIÓN MODAL                                      */
        /* ===================================================== */
        protected override void AbrirModal(ModoOperacion modo, string titulo)
        {
            base.AbrirModal(modo, titulo);

            if (modo == ModoOperacion.Modificando)
                _validador.ConfigurarModo(ModoValidacionModal.Edicion);
            else
                _validador.ConfigurarModo(ModoValidacionModal.Creacion);

            btnGuardarModal.Text = "💾 Guardar";
            ValidadorCamposModal.CrearLeyendaEnPanel(pnlModalFooter);
        }

        protected override bool CargarDatosDeFilaSeleccionada()
        {
            if (dgvGrilla.SelectedRows.Count > 0 && dgvGrilla.SelectedRows[0].DataBoundItem is DataRowView drv)
            {
                if (!EsRegistroActivo(drv.Row))
                {
                    MessageBox.Show(
                        "⚠️ No se puede editar un tipo de membresía desactivado.\n\nPara modificarlo, primero debe activarlo.",
                        "Tipo de Membresía Desactivado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                txtCodTipoMembresia.Text = drv["cod_tipo_membresia"].ToString();
                txtNombre.Text = drv["nombre"].ToString();
                txtPrecio.Text = Convert.ToInt32(drv["precio"]).ToString();
                txtCantidadDias.Text = drv["cantidad_dias"].ToString();

                _idViejoEdicion = Convert.ToInt32(txtCodTipoMembresia.Text);
                return true;
            }
            MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool VerificarYOfrecerReactivacion(string nombre)
        {
            if (_preguntandoReactivacion) return false;
            if (string.Equals(_ultimoNombreConsultado, nombre, StringComparison.OrdinalIgnoreCase)) return false;

            if (tipoMembresiaRepo.VerificarEstadoNombre(nombre) == 0)
            {
                _preguntandoReactivacion = true;
                _ultimoNombreConsultado = nombre;
                try
                {
                    if (MessageBox.Show(
                        $"ℹ️ El tipo de membresía '{nombre}' se encuentra desactivado.\n\n¿Desea reactivarlo?",
                        "Tipo de Membresía Inactivo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        int idInactivo = tipoMembresiaRepo.ObtenerIdPorNombre(nombre);
                        if (idInactivo > 0 && tipoMembresiaRepo.Activar(idInactivo))
                        {
                            FinalizarAccionModal("✨ Tipo de membresía activado correctamente.");
                            return true;
                        }
                    }
                }
                finally
                {
                    _preguntandoReactivacion = false;
                }
            }

            return false;
        }

        protected override void LimpiarFormularioModal()
        {
            txtCodTipoMembresia.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidadDias.Clear();
            _idViejoEdicion = 0;
            _ultimoNombreConsultado = string.Empty;
        }

        /* ===================================================== */
        /* 4) VALIDACIONES Y OPERACIONES CRUD                    */
        /* ===================================================== */
        protected override bool ValidarCamposModal()
        {
            if (modoActual == ModoOperacion.Registrando && !string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                if (VerificarYOfrecerReactivacion(txtNombre.Text.Trim()))
                    return false;
            }

            if (!_validador.ValidarTodo(out string primerMensajeError))
            {
                MessageBox.Show($"⚠️ {primerMensajeError}", "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool TryObtenerPrecioYDias(out int precio, out int dias)
        {
            precio = 0;
            dias = 0;

            long precioLong = txtPrecio.ObtenerMontoEntero();
            if (precioLong <= 0 || precioLong > int.MaxValue)
            {
                MessageBox.Show("⚠️ Ingrese un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return false;
            }

            if (!int.TryParse(txtCantidadDias.Text.Trim(), out dias) || dias <= 0 || dias > 36500)
            {
                MessageBox.Show("⚠️ Ingrese una cantidad de días válida (entre 1 y 36.500).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidadDias.Focus();
                return false;
            }

            precio = (int)precioLong;
            return true;
        }

        protected override void GuardarNueva()
        {
            if (!TryObtenerPrecioYDias(out int precio, out int dias)) return;

            tipoMembresiaRepo.Guardar(txtNombre.Text.Trim(), precio, dias);
            FinalizarAccionModal("✨ Tipo de membresía registrado con éxito.");
        }

        protected override void GuardarEdicion()
        {
            if (!TryObtenerPrecioYDias(out int precio, out int dias)) return;

            int id = int.Parse(txtCodTipoMembresia.Text);
            if (!tipoMembresiaRepo.EstaActivo(id))
            {
                MessageBox.Show(
                    "⚠️ No se puede editar un tipo de membresía desactivado.\n\nPara modificarlo, primero debe activarlo.",
                    "Tipo de Membresía Desactivado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            tipoMembresiaRepo.Modificar(id, txtNombre.Text.Trim(), precio, dias);
            FinalizarAccionModal("✨ Tipo de membresía actualizado con éxito.");
        }

        /* ===================================================== */
        /* 5) CAMBIOS DE ESTADO (MORPHING HEREDADO)              */
        /* ===================================================== */
        protected override void DesactivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["cod_tipo_membresia"].Value);
                string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value.ToString();

                if (MessageBox.Show($"❓ ¿Desea desactivar el tipo de membresía '{nombre}'?", "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (tipoMembresiaRepo.Desactivar(id))
                        {
                            MessageBox.Show("✨ Tipo de membresía desactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarGrilla();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"🚨 Error al desactivar el tipo de membresía:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void ActivarSeleccionado()
        {
            if (dgvGrilla.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvGrilla.SelectedRows[0].Cells["cod_tipo_membresia"].Value);
                string nombre = dgvGrilla.SelectedRows[0].Cells["nombre"].Value?.ToString() ?? string.Empty;

                if (MessageBox.Show($"❓ ¿Desea activar el tipo de membresía '{nombre}'?", "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (tipoMembresiaRepo.Activar(id))
                        {
                            MessageBox.Show("✨ Tipo de membresía activado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarGrilla();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"🚨 Error al activar el tipo de membresía:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("⚠️ Seleccione un registro en la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /* ===================================================== */
        /* 6) EVENTOS DE INTERFAZ (UI Helpers)                   */
        /* ===================================================== */
        private void TxtPrecio_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtCantidadDias_KeyPress(object sender, KeyPressEventArgs e) => MetodosReutilizables.SoloNumeros_KeyPress(sender, e);
        private void TxtPrecio_TextChanged(object sender, EventArgs e) => txtPrecio.FormatearTextoAMiles("$");
    }
}