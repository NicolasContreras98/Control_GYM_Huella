using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_datos
{
    public class DetalleVentaDTO
    {
        public long CodProducto { get; set; }
        public int Cantidad { get; set; }
        public int Descuento { get; set; }
        public long Subtotal { get; set; }
    }

    internal class VentaRepositorio
    {
        private readonly ConexionBD conexionBD = ConexionBD.Instancia;

        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public bool ClienteExiste(string dni) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM clientes WHERE dni_cliente = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni))) > 0;

        public DataTable ObtenerProductoParaVenta(long cod) =>
            HelperBD.EjecutarLectura("SELECT cod_producto, nombre, precio_venta, stock FROM productos WHERE cod_producto = @cod AND estado = 1",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));

        public DataTable ObtenerProductosPorCategoria(int codCategoria) =>
            HelperBD.EjecutarLectura(
                "SELECT cod_producto, nombre, precio_venta, stock FROM productos WHERE cod_tipo_producto = @cod AND estado = 1 AND stock > 0 ORDER BY nombre ASC",
                cmd => cmd.Parameters.AddWithValue("@cod", codCategoria));

        public long ObtenerTotalVentasHoy() =>
            HelperBD.EjecutarEscalar<long>("SELECT ISNULL(SUM(total), 0) FROM ventas WHERE CONVERT(DATE, fecha) = CONVERT(DATE, GETDATE())");

        public DataTable ObtenerCategorias() =>
            HelperBD.EjecutarLectura("SELECT cod_tipo_producto, nombre FROM tipos_productos WHERE estado = 1 ORDER BY nombre ASC");

        public bool AsegurarConsumidorFinal()
        {
            if (ClienteExiste("0")) return true;

            try
            {
                return HelperBD.EjecutarAccion(
                    "INSERT INTO clientes (dni_cliente, nombre, apellido) VALUES ('0', 'Consumidor', 'Final')");
            }
            catch
            {
                return ClienteExiste("0");
            }
        }

        public string ObtenerNombreCliente(string dni) =>
            HelperBD.EjecutarEscalar<string>("SELECT ISNULL(nombre + ' ' + apellido, '') FROM clientes WHERE dni_cliente = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));

        public bool RealizarVenta(string dniCliente, string dniEmpleado, int idSesionCaja, string medioPago, int descuentoGlobal, long total, List<DetalleVentaDTO> detalles, string conceptoPersonalizado)
        {
            if (detalles == null || detalles.Count == 0) return false;

            try
            {
                using (DataTable dtDetalles = new DataTable())
                {
                    dtDetalles.Columns.Add("cod_producto", typeof(long));
                    dtDetalles.Columns.Add("subtotal", typeof(long));
                    dtDetalles.Columns.Add("cantidad", typeof(int));
                    dtDetalles.Columns.Add("descuento", typeof(int));

                    foreach (var d in detalles)
                    {
                        dtDetalles.Rows.Add(d.CodProducto, d.Subtotal, d.Cantidad, d.Descuento);
                    }

                    using (SqlCommand cmd = new SqlCommand("sp_RealizarVenta", conexionBD.AbrirConexion()))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@dni_cliente", NormalizarDni(dniCliente));
                        cmd.Parameters.AddWithValue("@dni", NormalizarDni(dniEmpleado));
                        cmd.Parameters.AddWithValue("@id_sesion", idSesionCaja);
                        cmd.Parameters.AddWithValue("@medio_pago", medioPago);
                        cmd.Parameters.AddWithValue("@descuento", descuentoGlobal);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@concepto", conceptoPersonalizado ?? string.Empty);

                        SqlParameter tvpParam = cmd.Parameters.AddWithValue("@detallesVenta", dtDetalles);
                        tvpParam.SqlDbType = SqlDbType.Structured;
                        tvpParam.TypeName = "dbo.DETALLES_VENTAS_TYPE";

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 51000) MessageBox.Show("⚠️ No hay suficiente stock (Validado por Base de Datos).", "Stock Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else MessageBox.Show($"🚨 Error de Integridad o Transacción:\n{ex.Message}", "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"🚨 Error inesperado al procesar la venta:\n{ex.Message}", "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                conexionBD.CerrarConexion();
            }
        }
    }
}