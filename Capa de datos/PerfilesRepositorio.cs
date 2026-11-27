using System;
using System.Data;
using System.Data.SqlClient;

namespace Control_Gym.Capa_de_datos
{
    internal class PerfilesRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        /* ===================================================== */
        /* CONSULTAS Y CARGA DE DATOS                            */
        /* ===================================================== */

        public DataTable ObtenerTodos() =>
            HelperBD.EjecutarLectura("SELECT p.dni, p.nombre, p.apellido, p.telefono, p.fecha_nac, p.domicilio, p.email, p.id_rol, r.nombre AS perfil, ISNULL(p.estado, 1) AS estado FROM perfiles p INNER JOIN roles r ON p.id_rol = r.id_rol");

        public byte[] ObtenerFotoPorDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            DataTable dt = HelperBD.EjecutarLectura(
                "SELECT foto FROM perfiles WHERE dni = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm)
            );

            if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["foto"] != DBNull.Value)
                return (byte[])dt.Rows[0]["foto"];

            return null;
        }

        public DataTable ObtenerRoles() =>
            HelperBD.EjecutarLectura("SELECT id_rol, nombre FROM roles WHERE estado = 1");

        // 🌟 Verificación de estado del DNI/Documento (1: Activo, 0: Inactivo, -1: No existe)
        public int VerificarEstadoDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            DataTable dt = HelperBD.EjecutarLectura("SELECT ISNULL(estado, 1) AS estado FROM perfiles WHERE dni = @dni", cmd => cmd.Parameters.AddWithValue("@dni", dniNorm));
            if (dt.Rows.Count > 0)
                return Convert.ToBoolean(dt.Rows[0]["estado"]) ? 1 : 0;
            return -1;
        }

        // 🌟 Validaciones de duplicados globales
        public bool DniExisteEnOtroPerfil(string dniNuevo, string dniActual) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM perfiles WHERE dni = @dni AND dni != @dniActual", cmd =>
            {
                cmd.Parameters.AddWithValue("@dni", NormalizarDni(dniNuevo));
                cmd.Parameters.AddWithValue("@dniActual", NormalizarDni(dniActual));
            }) > 0;

        public bool EmailExiste(string email) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM perfiles WHERE email = @email", cmd => cmd.Parameters.AddWithValue("@email", email)) > 0;

        public bool EmailExisteEnOtroPerfil(string email, string dniActual) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM perfiles WHERE email = @email AND dni != @dniActual", cmd =>
            {
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@dniActual", NormalizarDni(dniActual));
            }) > 0;

        public bool TelefonoExiste(string telefono) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM perfiles WHERE telefono = @telefono", cmd => cmd.Parameters.AddWithValue("@telefono", telefono)) > 0;

        public bool TelefonoExisteEnOtroPerfil(string telefono, string dniActual) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM perfiles WHERE telefono = @telefono AND dni != @dniActual", cmd =>
            {
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@dniActual", NormalizarDni(dniActual));
            }) > 0;

        /* ===================================================== */
        /* OPERACIONES DE ESCRITURA Y CRUD                       */
        /* ===================================================== */

        public bool GuardarPerfil(string dni, string nombre, string apellido, string telefono, DateTime fechaNac, string domicilio, string email, string contraseñaPlana, int id_rol, byte[] foto, bool esActualizacionDeInactivo = false)
        {
            string dniNorm = NormalizarDni(dni);

            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                string query = esActualizacionDeInactivo
                    ? "UPDATE perfiles SET nombre=@nombre, apellido=@apellido, telefono=@telefono, fecha_nac=@fecha_nac, domicilio=@domicilio, email=@email, id_rol=@id_rol, foto=@foto, estado=1 WHERE dni=@dni"
                    : "INSERT INTO perfiles(dni, nombre, apellido, telefono, fecha_nac, domicilio, email, contraseña, id_rol, foto, estado) VALUES (@dni, @nombre, @apellido, @telefono, @fecha_nac, @domicilio, @email, @contraseña, @id_rol, @foto, 1)";

                using (SqlCommand cmd = new SqlCommand(query, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@dni", dniNorm);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@apellido", apellido);
                    cmd.Parameters.AddWithValue("@telefono", telefono);
                    cmd.Parameters.AddWithValue("@fecha_nac", fechaNac.Date);
                    cmd.Parameters.AddWithValue("@domicilio", domicilio);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@id_rol", id_rol);
                    cmd.Parameters.Add("@foto", SqlDbType.VarBinary).Value = foto ?? (object)DBNull.Value;

                    if (!esActualizacionDeInactivo)
                    {
                        string contraseñaHash = BCrypt.Net.BCrypt.HashPassword(contraseñaPlana);
                        cmd.Parameters.AddWithValue("@contraseña", contraseñaHash);
                    }

                    cmd.ExecuteNonQuery();
                }
            });
        }

        public bool EditarPerfil(string dniViejo, string dniNuevo, string nombre, string apellido, string telefono, DateTime fechaNac, string domicilio, string email, string contraseñaPlana, int id_rol, byte[] foto, bool actualizaPassword)
        {
            string dniViejoNorm = NormalizarDni(dniViejo);
            string dniNuevoNorm = NormalizarDni(dniNuevo);

            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                int totalAdministradores = 0;
                using (SqlCommand cmdAdmin = new SqlCommand("SELECT COUNT(*) FROM perfiles p INNER JOIN roles r ON p.id_rol = r.id_rol WHERE r.nombre = 'Administrador' AND ISNULL(p.estado, 1) = 1", conn, tx))
                {
                    totalAdministradores = Convert.ToInt32(cmdAdmin.ExecuteScalar());
                }

                string rolAnterior = string.Empty;
                using (SqlCommand cmdRolAnt = new SqlCommand("SELECT r.nombre FROM perfiles p INNER JOIN roles r ON p.id_rol = r.id_rol WHERE p.dni = @dniViejo", conn, tx))
                {
                    cmdRolAnt.Parameters.AddWithValue("@dniViejo", dniViejoNorm);
                    object res = cmdRolAnt.ExecuteScalar();
                    if (res != null && res != DBNull.Value) rolAnterior = res.ToString();
                }

                string rolNuevo = string.Empty;
                using (SqlCommand cmdRolNuevo = new SqlCommand("SELECT nombre FROM roles WHERE id_rol = @idRolNuevo", conn, tx))
                {
                    cmdRolNuevo.Parameters.AddWithValue("@idRolNuevo", id_rol);
                    object res = cmdRolNuevo.ExecuteScalar();
                    if (res != null && res != DBNull.Value) rolNuevo = res.ToString();
                }

                if (rolAnterior.Equals("Administrador", StringComparison.OrdinalIgnoreCase) &&
                    !rolNuevo.Equals("Administrador", StringComparison.OrdinalIgnoreCase) &&
                    totalAdministradores <= 1)
                {
                    throw new Exception("Último administrador");
                }

                string queryBase = "UPDATE perfiles SET dni=@dniNuevo, nombre=@nombre, apellido=@apellido, telefono=@telefono, fecha_nac=@fecha_nac, domicilio=@domicilio, email=@email, id_rol=@id_rol, foto=@foto ";
                if (actualizaPassword) queryBase += ", contraseña=@contraseña ";
                queryBase += "WHERE dni=@dniViejo";

                using (SqlCommand cmd = new SqlCommand(queryBase, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@dniViejo", dniViejoNorm);
                    cmd.Parameters.AddWithValue("@dniNuevo", dniNuevoNorm);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@apellido", apellido);
                    cmd.Parameters.AddWithValue("@telefono", telefono);
                    cmd.Parameters.AddWithValue("@fecha_nac", fechaNac.Date);
                    cmd.Parameters.AddWithValue("@domicilio", domicilio);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@id_rol", id_rol);
                    cmd.Parameters.Add("@foto", SqlDbType.VarBinary).Value = foto ?? (object)DBNull.Value;

                    if (actualizaPassword)
                    {
                        string contraseñaHash = BCrypt.Net.BCrypt.HashPassword(contraseñaPlana);
                        cmd.Parameters.AddWithValue("@contraseña", contraseñaHash);
                    }
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public bool ActivarPerfil(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            return HelperBD.EjecutarAccion(
                "UPDATE perfiles SET estado = 1 WHERE dni = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm));
        }

        public bool DesactivarPerfil(string dni)
        {
            string dniNorm = NormalizarDni(dni);

            return HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                int totalAdministradores = 0;
                using (SqlCommand cmdAdmin = new SqlCommand("SELECT COUNT(*) FROM perfiles p INNER JOIN roles r ON p.id_rol = r.id_rol WHERE r.nombre = 'Administrador' AND ISNULL(p.estado, 1) = 1", conn, tx))
                {
                    totalAdministradores = Convert.ToInt32(cmdAdmin.ExecuteScalar());
                }

                string nombreRol = "";
                using (SqlCommand cmdRol = new SqlCommand("SELECT r.nombre FROM perfiles p INNER JOIN roles r ON p.id_rol = r.id_rol WHERE p.dni = @dni", conn, tx))
                {
                    cmdRol.Parameters.AddWithValue("@dni", dniNorm);
                    object resRol = cmdRol.ExecuteScalar();
                    if (resRol != null) nombreRol = resRol.ToString();
                }

                if (nombreRol.Equals("Administrador", StringComparison.OrdinalIgnoreCase) && totalAdministradores <= 1)
                {
                    throw new Exception("Último administrador");
                }

                using (SqlCommand cmdUpdate = new SqlCommand("UPDATE perfiles SET estado = 0 WHERE dni = @dni", conn, tx))
                {
                    cmdUpdate.Parameters.AddWithValue("@dni", dniNorm);
                    cmdUpdate.ExecuteNonQuery();
                }
            });
        }

        public bool VerificarPasswordActual(string dni, string passwordIngresada)
        {
            if (string.IsNullOrWhiteSpace(passwordIngresada)) return false;
            string dniNorm = NormalizarDni(dni);

            string passGuardada = HelperBD.EjecutarEscalar<string>(
                "SELECT contraseña FROM perfiles WHERE dni = @dni AND ISNULL(estado, 1) = 1",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm)
            );

            if (string.IsNullOrEmpty(passGuardada)) return false;

            if (passGuardada.StartsWith("$2a$") || passGuardada.StartsWith("$2b$") || passGuardada.StartsWith("$2y$"))
            {
                return BCrypt.Net.BCrypt.Verify(passwordIngresada, passGuardada);
            }

            if (passGuardada == passwordIngresada)
                return true;

            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(passwordIngresada));
                string hashHex = BitConverter.ToString(bytes).Replace("-", "");
                return passGuardada.Equals(hashHex, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}