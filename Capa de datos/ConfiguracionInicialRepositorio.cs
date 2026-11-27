using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Control_Gym.Capa_de_datos
{
    public class ConfiguracionInicialRepositorio
    {
        private static string NormalizarDni(string dni) =>
            (dni ?? string.Empty).Trim().ToUpperInvariant();

        private string Escapar(string texto) =>
            (texto ?? string.Empty).Replace("'", "''");

        public bool RequiereConfiguracionInicial()
        {
            try
            {
                string sql = @"
                    SELECT COUNT(*) 
                    FROM perfiles p
                    INNER JOIN roles r ON p.id_rol = r.id_rol
                    WHERE p.estado = 1 AND r.nombre = 'Administrador';";

                DataTable dt = HelperBD.EjecutarLectura(sql);
                return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) == 0;
            }
            catch
            {
                return false;
            }
        }

        public bool ExisteDniPerfil(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            if (string.IsNullOrWhiteSpace(dniNorm)) return false;

            string sql = "SELECT COUNT(*) FROM perfiles WHERE dni = @dni;";
            DataTable dt = HelperBD.EjecutarLectura(sql, cmd => cmd.Parameters.AddWithValue("@dni", dniNorm));
            return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public bool ExisteEmailPerfil(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string sql = "SELECT COUNT(*) FROM perfiles WHERE LOWER(LTRIM(RTRIM(email))) = LOWER(LTRIM(RTRIM(@email)));";
            DataTable dt = HelperBD.EjecutarLectura(sql, cmd => cmd.Parameters.AddWithValue("@email", email.Trim()));
            return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public bool GuardarConfiguracionInicial(
            string dniAdmin,
            string nombre,
            string apellido,
            string telefono,
            DateTime fechaNac,
            string domicilio,
            string email,
            string passwordHash,
            byte[] fotoBytes,
            List<(string Nombre, long Precio, int Dias)> membresias,
            List<string> rubrosProductos)
        {
            var licenciaInicial = new DatosLicencia
            {
                EsValida = true,
                Plan = "Inicial (Pendiente de Activación)",
                FechaEmision = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddDays(30)
            };

            return GuardarConfiguracionInicial(
                dniAdmin,
                nombre,
                apellido,
                telefono,
                fechaNac,
                domicilio,
                email,
                passwordHash,
                fotoBytes,
                "PENDIENTE-ACTIVACION",
                licenciaInicial,
                membresias,
                rubrosProductos);
        }

        public bool GuardarConfiguracionInicial(
            string dniAdmin,
            string nombre,
            string apellido,
            string telefono,
            DateTime fechaNac,
            string domicilio,
            string email,
            string passwordHash,
            byte[] fotoBytes,
            string claveLicencia,
            DatosLicencia licenciaValidada,
            List<(string Nombre, long Precio, int Dias)> membresias,
            List<string> rubrosProductos)
        {
            string dniNorm = NormalizarDni(dniAdmin);

            string sql = @"
                SET NOCOUNT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;

                    IF EXISTS (SELECT 1 FROM perfiles WHERE dni = @dni)
                        RAISERROR('Ya existe un perfil registrado con ese documento.', 16, 1);

                    IF EXISTS (SELECT 1 FROM perfiles WHERE LOWER(LTRIM(RTRIM(email))) = LOWER(LTRIM(RTRIM(@email))))
                        RAISERROR('Ya existe un perfil registrado con ese correo electrónico.', 16, 1);

                    IF NOT EXISTS (SELECT 1 FROM roles WHERE nombre = 'Administrador')
                        INSERT INTO roles (nombre, estado) VALUES ('Administrador', 1);

                    IF NOT EXISTS (SELECT 1 FROM roles WHERE nombre = 'Empleado')
                        INSERT INTO roles (nombre, estado) VALUES ('Empleado', 1);

                    DECLARE @idRolAdmin INT = (SELECT TOP 1 id_rol FROM roles WHERE nombre = 'Administrador');

                    DECLARE @modulos TABLE (nombre VARCHAR(50));
                    INSERT INTO @modulos (nombre) VALUES
                        ('Socios'), ('Membresías'), ('Asistencia'), ('Ventas'), ('Caja'), ('Administración'), ('Configuración');

                    INSERT INTO permisos_rol (id_rol, nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro)
                    SELECT @idRolAdmin, m.nombre, 1, 1, 1, 1, 1, 1
                    FROM @modulos m
                    WHERE NOT EXISTS (
                        SELECT 1 FROM permisos_rol pr WHERE pr.id_rol = @idRolAdmin AND pr.nombre_modulo = m.nombre
                    );

                    INSERT INTO perfiles (dni, nombre, apellido, telefono, fecha_nac, domicilio, email, contraseña, id_rol, estado, foto)
                    VALUES (@dni, @nombre, @apellido, @telefono, @fechaNac, @domicilio, @email, @password, @idRolAdmin, 1, @foto);

                    INSERT INTO Licencias (dni, PlanNombre, ClaveLicencia, FechaInicio, FechaExpiracion, Estado)
                    VALUES (@dni, @planNombre, @claveLicencia, @fechaInicio, @fechaExpiracion, 'Activa');

                    DECLARE @idRolEmpleado INT = (SELECT TOP 1 id_rol FROM roles WHERE nombre = 'Empleado');

                    INSERT INTO permisos_rol (id_rol, nombre_modulo, puede_ver, puede_crear, puede_editar, puede_desactivar, puede_especial, puede_filtro)
                    SELECT 
                        @idRolEmpleado, 
                        m.nombre, 
                        0,
                        CASE WHEN m.nombre IN ('Socios', 'Membresías') THEN 1 ELSE 0 END,
                        0, 0, 0, 0
                    FROM @modulos m
                    WHERE NOT EXISTS (
                        SELECT 1 FROM permisos_rol pr WHERE pr.id_rol = @idRolEmpleado AND pr.nombre_modulo = m.nombre
                    );
            ";

            foreach (var m in membresias)
            {
                sql += $@"
                    IF NOT EXISTS (SELECT 1 FROM tipos_membresias WHERE nombre = '{Escapar(m.Nombre)}' AND estado = 1)
                    BEGIN
                        INSERT INTO tipos_membresias (nombre, precio, cantidad_dias, estado)
                        VALUES ('{Escapar(m.Nombre)}', {m.Precio}, {m.Dias}, 1);
                    END
                ";
            }

            foreach (string rubro in rubrosProductos)
            {
                sql += $@"
                    IF NOT EXISTS (SELECT 1 FROM tipos_productos WHERE nombre = '{Escapar(rubro)}' AND estado = 1)
                    BEGIN
                        INSERT INTO tipos_productos (nombre, estado)
                        VALUES ('{Escapar(rubro)}', 1);
                    END
                ";
            }

            sql += @"
                    COMMIT TRANSACTION;
                    SELECT 1 AS Exito;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH";

            DataTable dt = HelperBD.EjecutarLectura(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@dni", dniNorm);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(telefono) ? (object)DBNull.Value : telefono);
                cmd.Parameters.AddWithValue("@fechaNac", fechaNac);
                cmd.Parameters.AddWithValue("@domicilio", domicilio);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@planNombre", licenciaValidada.Plan);
                cmd.Parameters.AddWithValue("@claveLicencia", claveLicencia.Trim());
                cmd.Parameters.AddWithValue("@fechaInicio", licenciaValidada.FechaEmision);
                cmd.Parameters.AddWithValue("@fechaExpiracion", licenciaValidada.FechaExpiracion);

                var paramFoto = new SqlParameter("@foto", SqlDbType.VarBinary, -1)
                {
                    Value = (fotoBytes != null && fotoBytes.Length > 0) ? (object)fotoBytes : DBNull.Value
                };
                cmd.Parameters.Add(paramFoto);
            });

            return dt != null && dt.Rows.Count > 0;
        }
    }
}