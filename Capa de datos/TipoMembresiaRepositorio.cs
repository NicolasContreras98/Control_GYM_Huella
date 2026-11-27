using System;
using System.Data;
using System.Data.SqlClient;

namespace Control_Gym.Capa_de_datos
{
    public class TipoMembresiaRepositorio
    {
        public DataTable ObtenerTodos() =>
            HelperBD.EjecutarLectura(@"
                SELECT 
                    cod_tipo_membresia, 
                    nombre, 
                    CAST(ISNULL(precio, 0) AS INT) AS precio, 
                    ISNULL(cantidad_dias, 1) AS cantidad_dias, 
                    CAST(ISNULL(estado, 1) AS BIT) AS estado 
                FROM tipos_membresias
                ORDER BY nombre ASC");

        public DataTable ObtenerActivos() =>
            HelperBD.EjecutarLectura(@"
                SELECT 
                    cod_tipo_membresia, 
                    nombre, 
                    CAST(ISNULL(precio, 0) AS INT) AS precio, 
                    ISNULL(cantidad_dias, 1) AS cantidad_dias, 
                    CAST(ISNULL(estado, 1) AS BIT) AS estado 
                FROM tipos_membresias
                WHERE ISNULL(estado, 1) = 1
                ORDER BY nombre ASC");

        public bool EstaActivo(int codTipoMembresia)
        {
            int count = HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(*) FROM tipos_membresias WHERE cod_tipo_membresia = @cod AND ISNULL(estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@cod", codTipoMembresia));
            return count > 0;
        }

        public DataTable TraerTiposDelSocio(int idSocio) =>
            HelperBD.EjecutarLectura(@"SELECT t.cod_tipo_membresia, t.nombre, CAST(t.precio AS INT) AS precio, t.cantidad_dias 
                              FROM membresias m 
                              INNER JOIN tipos_membresias t ON m.cod_tipo_membresia = t.cod_tipo_membresia 
                              WHERE m.id_socio = @id_socio",
                              cmd => cmd.Parameters.AddWithValue("@id_socio", idSocio));

        public DataTable Filtrar(string criterio) =>
            HelperBD.EjecutarLectura(@"SELECT cod_tipo_membresia, nombre, CAST(precio AS INT) AS precio, cantidad_dias 
                              FROM tipos_membresias 
                              WHERE nombre LIKE @criterio OR CAST(cod_tipo_membresia AS VARCHAR) LIKE @criterio",
                              cmd => cmd.Parameters.AddWithValue("@criterio", "%" + (criterio ?? string.Empty).Trim() + "%"));

        public void Guardar(string nombre, int precio, int cantidadDias)
        {
            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO tipos_membresias (nombre, precio, cantidad_dias) VALUES (@nombre, @precio, @cantidadDias)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nombre", (nombre ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@cantidadDias", cantidadDias);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public void Modificar(int codTipoMembresia, string nombre, int precio, int cantidadDias)
        {
            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE tipos_membresias SET nombre = @nombre, precio = @precio, cantidad_dias = @cantidadDias WHERE cod_tipo_membresia = @codTipoMembresia", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@codTipoMembresia", codTipoMembresia);
                    cmd.Parameters.AddWithValue("@nombre", (nombre ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@cantidadDias", cantidadDias);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        /* ===================================================== */
        /* CAMBIOS DE ESTADO (SOFT-DELETE)                       */
        /* ===================================================== */
        public bool Desactivar(int codTipoMembresia)
        {
            string query = "UPDATE tipos_membresias SET estado = 0 WHERE cod_tipo_membresia = @cod";
            return HelperBD.EjecutarAccion(query, cmd => cmd.Parameters.AddWithValue("@cod", codTipoMembresia));
        }

        public bool Activar(int codTipoMembresia)
        {
            string query = "UPDATE tipos_membresias SET estado = 1 WHERE cod_tipo_membresia = @cod";
            return HelperBD.EjecutarAccion(query, cmd => cmd.Parameters.AddWithValue("@cod", codTipoMembresia));
        }

        /* ===================================================== */
        /* VALIDACIONES Y REACTIVACIÓN INTELIGENTE               */
        /* ===================================================== */
        // Retorna: 1 (Activo), 0 (Inactivo), -1 (No existe)
        public int VerificarEstadoNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return -1;
            DataTable dt = HelperBD.EjecutarLectura("SELECT ISNULL(estado, 1) AS estado FROM tipos_membresias WHERE LOWER(nombre) = LOWER(@nombre)",
                cmd => cmd.Parameters.AddWithValue("@nombre", nombre.Trim()));

            if (dt != null && dt.Rows.Count > 0) return Convert.ToBoolean(dt.Rows[0]["estado"]) ? 1 : 0;
            return -1;
        }

        public int ObtenerIdPorNombre(string nombre)
        {
            return HelperBD.EjecutarEscalar<int>("SELECT cod_tipo_membresia FROM tipos_membresias WHERE LOWER(nombre) = LOWER(@nombre)",
                cmd => cmd.Parameters.AddWithValue("@nombre", (nombre ?? string.Empty).Trim()));
        }

        public bool ExisteNombreEnOtro(string nombre, int codExcluir)
        {
            return HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(*) FROM tipos_membresias WHERE LOWER(nombre) = LOWER(@nombre) AND cod_tipo_membresia <> @cod",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@nombre", (nombre ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@cod", codExcluir);
                }) > 0;
        }
    }
}