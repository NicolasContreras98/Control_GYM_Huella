using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    internal class TipoProductoRepositorio
    {
        // 🌟 Obtiene todos los registros para filtrarlos en memoria (DataView)
        public DataTable ObtenerTodos() =>
            HelperBD.EjecutarLectura("SELECT cod_tipo_producto, nombre, ISNULL(estado, 1) AS estado FROM tipos_productos ORDER BY nombre ASC");

        public bool Guardar(string nombre) =>
            HelperBD.EjecutarAccion("INSERT INTO tipos_productos(nombre, estado) VALUES (@nombre, 1)",
                cmd => cmd.Parameters.AddWithValue("@nombre", nombre));

        public bool Modificar(int cod, string nombre) =>
            HelperBD.EjecutarAccion("UPDATE tipos_productos SET nombre = @nombre WHERE cod_tipo_producto = @cod",
                cmd => {
                    cmd.Parameters.AddWithValue("@cod", cod);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                });

        // 🚫 Borrado lógico (Soft-Delete) con protección de productos activos
        public bool Desactivar(int cod)
        {
            int productosActivos = HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM productos WHERE cod_tipo_producto = @cod AND ISNULL(estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));

            if (productosActivos > 0)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"🚫 No se puede desactivar este tipo de producto porque tiene {productosActivos} {(productosActivos == 1 ? "producto activo asociado" : "productos activos asociados")}.\n\nReasigne o desactive esos productos primero.",
                    "Tipo de Producto en Uso",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }

            return HelperBD.EjecutarAccion("UPDATE tipos_productos SET estado = 0 WHERE cod_tipo_producto = @cod",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));
        }

        // 🔄 Reactivación lógica
        public bool Activar(int cod) =>
            HelperBD.EjecutarAccion("UPDATE tipos_productos SET estado = 1 WHERE cod_tipo_producto = @cod",
                cmd => cmd.Parameters.AddWithValue("@cod", cod));
    }
}