using System;
using System.Data;
using System.Data.SqlClient;

namespace Control_Gym.Capa_de_datos
{
    public class RolesRepositorio
    {
        public DataTable ObtenerRoles() =>
            HelperBD.EjecutarLectura("SELECT id_rol, nombre, CASE WHEN estado = 1 THEN 'ACTIVO' ELSE 'INACTIVO' END AS estado FROM roles");

        // 🌟 CORRECCIÓN 1: Cambiado puede_eliminar por puede_desactivar
        public DataTable ObtenerPermisosPorRol(int idRol) =>
            HelperBD.EjecutarLectura("SELECT nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro FROM permisos_rol WHERE id_rol = @id_rol",
                cmd => cmd.Parameters.AddWithValue("@id_rol", idRol));

        public DataTable VerificarEstadoRol(string nombreRol) =>
            HelperBD.EjecutarLectura("SELECT id_rol, estado FROM roles WHERE nombre = @nombre",
                cmd => cmd.Parameters.AddWithValue("@nombre", nombreRol));

        public bool ExisteRol(string nombreRol, int idRolExcluido = 0)
        {
            DataTable dt = HelperBD.EjecutarLectura(
                "SELECT id_rol FROM roles WHERE nombre = @nombre AND id_rol != @id",
                cmd => {
                    cmd.Parameters.AddWithValue("@nombre", nombreRol);
                    cmd.Parameters.AddWithValue("@id", idRolExcluido);
                });
            return dt.Rows.Count > 0;
        }

        public bool DesactivarRol(int idRol)
        {
            int perfilesActivos = HelperBD.EjecutarEscalar<int>(
                "SELECT CAST(COUNT(*) AS INT) FROM perfiles WHERE id_rol = @id AND ISNULL(estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@id", idRol));

            if (perfilesActivos > 0)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"🚫 No se puede desactivar este rol porque tiene {perfilesActivos} {(perfilesActivos == 1 ? "perfil activo asignado" : "perfiles activos asignados")}.\n\nReasigne esos perfiles a otro rol primero.",
                    "Rol en Uso",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }

            return HelperBD.EjecutarAccion("UPDATE roles SET estado = 0 WHERE id_rol = @id",
                cmd => cmd.Parameters.AddWithValue("@id", idRol));
        }

        public bool ActivarRol(int idRol) =>
            HelperBD.EjecutarAccion("UPDATE roles SET estado = 1 WHERE id_rol = @id",
                cmd => cmd.Parameters.AddWithValue("@id", idRol));

        public bool GuardarRolYPermisos(string nombreRol, DataTable dtPermisos)
        {
            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                int idRol;
                using (SqlCommand cmd = new SqlCommand("INSERT INTO roles (nombre, estado) OUTPUT INSERTED.id_rol VALUES (@nombre, 1)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombreRol);
                    idRol = (int)cmd.ExecuteScalar();
                }
                InsertarPermisos(conn, tx, idRol, dtPermisos);
            });
        }

        public bool ReactivarRolYPermisos(int idRol, string nombreRol, DataTable dtPermisos)
        {
            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE roles SET nombre = @nombre, estado = 1 WHERE id_rol = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombreRol);
                    cmd.Parameters.AddWithValue("@id", idRol);
                    cmd.ExecuteNonQuery();
                }
                using (SqlCommand cmd = new SqlCommand("DELETE FROM permisos_rol WHERE id_rol = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idRol);
                    cmd.ExecuteNonQuery();
                }
                InsertarPermisos(conn, tx, idRol, dtPermisos);
            });
        }

        public bool EditarRolYPermisos(int idRol, string nombreRol, DataTable dtPermisos)
        {
            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE roles SET nombre = @nombre WHERE id_rol = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombreRol);
                    cmd.Parameters.AddWithValue("@id", idRol);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM permisos_rol WHERE id_rol = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idRol);
                    cmd.ExecuteNonQuery();
                }

                InsertarPermisos(conn, tx, idRol, dtPermisos);
            });
        }

        private void InsertarPermisos(SqlConnection conn, SqlTransaction tx, int idRol, DataTable dtPermisos)
        {
            foreach (DataRow row in dtPermisos.Rows)
            {
                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO permisos_rol (id_rol, nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro) 
                                                         VALUES (@id_rol, @modulo, @ver, @crear, @editar, @desactivar, @especial, @filtro)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_rol", idRol);
                    cmd.Parameters.AddWithValue("@modulo", row["Nombre Módulo"]);

                    // 🌟 PROTECCIÓN ANTI-NULL: Si por algún motivo la celda está vacía, manda 'false' por defecto.
                    cmd.Parameters.AddWithValue("@ver", row["Ver / Acceso"] != DBNull.Value ? Convert.ToBoolean(row["Ver / Acceso"]) : false);
                    cmd.Parameters.AddWithValue("@crear", row["Crear"] != DBNull.Value ? Convert.ToBoolean(row["Crear"]) : false);
                    cmd.Parameters.AddWithValue("@editar", row["Editar"] != DBNull.Value ? Convert.ToBoolean(row["Editar"]) : false);
                    cmd.Parameters.AddWithValue("@desactivar", row["Eliminar"] != DBNull.Value ? Convert.ToBoolean(row["Eliminar"]) : false);

                    bool tieneEspecial = row.Table.Columns.Contains("Especial") && row["Especial"] != DBNull.Value ? Convert.ToBoolean(row["Especial"]) : false;
                    cmd.Parameters.AddWithValue("@especial", tieneEspecial);

                    bool tieneFiltro = row.Table.Columns.Contains("Filtros") && row["Filtros"] != DBNull.Value ? Convert.ToBoolean(row["Filtros"]) : false;
                    cmd.Parameters.AddWithValue("@filtro", tieneFiltro);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}