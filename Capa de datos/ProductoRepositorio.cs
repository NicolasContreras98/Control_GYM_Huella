using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    internal class ProductoRepositorio
    {
        public DataTable ObtenerTodos() =>
            HelperBD.EjecutarLectura(@"SELECT tp.nombre AS nombre_tipo_producto, 
                                     p.nombre, p.fecha_venc, 
                                     CAST(p.precio_costo AS INT) AS precio_costo, 
                                     CAST(p.precio_venta AS INT) AS precio_venta, 
                                     CAST(p.ganancia AS INT) AS ganancia, 
                                     p.stock, p.stock_minimo, 
                                     p.cod_producto, p.cod_tipo_producto,
                                     ISNULL(p.estado, 1) AS estado
                              FROM productos p 
                              JOIN tipos_productos tp ON p.cod_tipo_producto = tp.cod_tipo_producto
                              ORDER BY p.nombre ASC");

        public DataTable ObtenerTiposProductoComboBox() =>
            HelperBD.EjecutarLectura("SELECT cod_tipo_producto, nombre FROM tipos_productos WHERE ISNULL(estado, 1) = 1 ORDER BY nombre ASC");

        public bool TipoProductoEstaActivo(int codTipoProducto) =>
            HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM tipos_productos WHERE cod_tipo_producto = @cod AND ISNULL(estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@cod", codTipoProducto)) > 0;

        public bool Guardar(int codTipo, string nombre, DateTime fechaVenc, int costo, int venta, int ganancia, int stock, int stockMinimo) =>
            HelperBD.EjecutarAccion(@"INSERT INTO productos(cod_tipo_producto, nombre, fecha_venc, precio_costo, precio_venta, ganancia, stock, stock_minimo, estado)
                                     VALUES(@cod_tipo_producto, @nombre, @fecha_venc, @costo, @venta, @ganancia, @stock, @stock_minimo, 1)",
                cmd => {
                    cmd.Parameters.AddWithValue("@cod_tipo_producto", codTipo);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha_venc", fechaVenc);
                    cmd.Parameters.AddWithValue("@costo", costo);
                    cmd.Parameters.AddWithValue("@venta", venta);
                    cmd.Parameters.AddWithValue("@ganancia", ganancia);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@stock_minimo", stockMinimo);
                });

        public bool Modificar(int cod, int codTipo, string nombre, DateTime fechaVenc, int costo, int venta, int ganancia, int stock, int stockMinimo) =>
            HelperBD.EjecutarAccion(@"UPDATE productos SET cod_tipo_producto = @cod_tipo_producto, 
                                     nombre = @nombre, fecha_venc = @fecha_venc, precio_costo = @costo, 
                                     precio_venta = @venta, ganancia = @ganancia, stock = @stock, stock_minimo = @stock_minimo 
                                     WHERE cod_producto = @cod",
                cmd => {
                    cmd.Parameters.AddWithValue("@cod", cod);
                    cmd.Parameters.AddWithValue("@cod_tipo_producto", codTipo);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha_venc", fechaVenc);
                    cmd.Parameters.AddWithValue("@costo", costo);
                    cmd.Parameters.AddWithValue("@venta", venta);
                    cmd.Parameters.AddWithValue("@ganancia", ganancia);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@stock_minimo", stockMinimo);
                });

        public bool Desactivar(int cod) =>
            HelperBD.EjecutarAccion("UPDATE productos SET estado = 0 WHERE cod_producto = @cod",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));

        public bool Activar(int cod) =>
            HelperBD.EjecutarAccion(@"
                UPDATE p
                SET p.estado = 1
                FROM productos p
                INNER JOIN tipos_productos tp ON p.cod_tipo_producto = tp.cod_tipo_producto
                WHERE p.cod_producto = @cod AND ISNULL(tp.estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));
    }
}