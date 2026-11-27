using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    public class LoginRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public bool PerfilExiste(string dni)
        {
            int resultado = HelperBD.EjecutarEscalar<int>("SELECT CAST(COUNT(*) AS INT) FROM perfiles WHERE dni = @dni AND estado = 1",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));
            return resultado > 0;
        }

        public DataTable Login(string email, string passwordPlano)
        {
            string query = @"
                SELECT p.*, r.nombre AS perfil 
                FROM perfiles p 
                INNER JOIN roles r ON p.id_rol = r.id_rol 
                WHERE LOWER(LTRIM(RTRIM(p.email))) = LOWER(@email) AND p.estado = 1";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@email", email.Trim());
            });

            if (dt == null || dt.Rows.Count == 0)
                return null;

            string hashBD = dt.Rows[0]["contraseña"].ToString();
            bool passwordCorrecto = false;

            try
            {
                passwordCorrecto = BCrypt.Net.BCrypt.Verify(passwordPlano, hashBD);
            }
            catch
            {
                passwordCorrecto = (hashBD == passwordPlano);
            }

            if (!passwordCorrecto)
                return null;

            return dt;
        }

        public DataRow ObtenerLicencia(string dni)
        {
            string query = @"
        SELECT TOP 1 
            l.Estado, 
            l.PlanNombre,
            l.ClaveLicencia,
            l.FechaExpiracion,
            (SELECT MAX(fecha_apertura) FROM sesiones_caja) AS UltimaCaja
        FROM Licencias l 
        WHERE l.dni = @dni 
        ORDER BY l.FechaExpiracion DESC";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }

        public bool RenovarClaveLicencia(string dni, string nuevaClave, DatosLicencia datos)
        {
            string dniNorm = NormalizarDni(dni);
            string query = @"
        IF EXISTS (SELECT 1 FROM Licencias WHERE dni = @dni)
        BEGIN
            UPDATE Licencias 
            SET PlanNombre = @plan, 
                ClaveLicencia = @clave, 
                FechaInicio = @inicio, 
                FechaExpiracion = @exp, 
                Estado = 'Activa'
            WHERE dni = @dni
        END
        ELSE
        BEGIN
            INSERT INTO Licencias (dni, PlanNombre, ClaveLicencia, FechaInicio, FechaExpiracion, Estado)
            VALUES (@dni, @plan, @clave, @inicio, @exp, 'Activa')
        END";

            return HelperBD.EjecutarAccion(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@plan", datos.Plan);
                cmd.Parameters.AddWithValue("@clave", nuevaClave.Trim());
                cmd.Parameters.AddWithValue("@inicio", datos.FechaEmision);
                cmd.Parameters.AddWithValue("@exp", datos.FechaExpiracion);
                cmd.Parameters.AddWithValue("@dni", dniNorm);
            });
        }

        public DataTable ObtenerPermisosDeRol(int idRol)
        {
            string query = "SELECT nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro FROM permisos_rol WHERE id_rol = @idRol";
            return HelperBD.EjecutarLectura(query, cmd => cmd.Parameters.AddWithValue("@idRol", idRol));
        }

        // 🌟 1. Trae los perfiles activos para armar las Cards del carrusel
        public DataTable ObtenerPerfilesActivosCarrusel()
        {
            string query = @"
                SELECT p.dni, p.nombre, p.apellido, p.email, p.foto, r.nombre AS perfil
                FROM perfiles p
                INNER JOIN roles r ON p.id_rol = r.id_rol
                WHERE p.estado = 1
                ORDER BY p.nombre ASC, p.apellido ASC";

            return HelperBD.EjecutarLectura(query);
        }

        // 🌟 2. Busca un perfil activo exclusivamente por Correo Electrónico para recuperación
        public DataRow BuscarPerfilParaRecuperacion(string email)
        {
            string query = @"
        SELECT TOP 1 dni, nombre, apellido, email
        FROM perfiles
        WHERE estado = 1 AND LOWER(LTRIM(RTRIM(email))) = LOWER(@email)";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@email", email.Trim());
            });

            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }

        // 🌟 3. Guarda la nueva contraseña encriptada con BCrypt
        public bool ActualizarContrasena(string dni, string nuevaContrasenaPlana)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(nuevaContrasenaPlana);
            string query = "UPDATE perfiles SET contraseña = @pass WHERE dni = @dni AND estado = 1";

            return HelperBD.EjecutarAccion(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@pass", hash);
                cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni));
            });
        }

        public DataRow ObtenerAdministradorInicial()
        {
            string query = @"
                SELECT TOP 1 p.*, r.nombre AS perfil
                FROM perfiles p
                INNER JOIN roles r ON p.id_rol = r.id_rol
                WHERE p.estado = 1
                ORDER BY p.id_rol ASC";

            DataTable dt = HelperBD.EjecutarLectura(query);
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }
    }
}