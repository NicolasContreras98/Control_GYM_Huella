using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Control_Gym.Capa_de_datos
{
    public class InfoAccesoSocio
    {
        public int IdSocio { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public byte[] Foto { get; set; }
        public string NombreMembresia { get; set; }
        public string FechaInicioTexto { get; set; }
        public string FechaFinTexto { get; set; }
        public int DiasRestantes { get; set; }
        public bool TieneMembresiaActiva { get; set; }
        public bool AunNoInicia { get; set; }
    }

    internal class AccesoRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public InfoAccesoSocio ObtenerEstadoAccesoPorDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            DataTable dt = HelperBD.EjecutarLectura(@"
                SELECT TOP 1
                    s.id_socio,
                    s.nombre,
                    s.apellido,
                    s.foto,
                    m.cod_membresia,
                    m.fecha_inicio,
                    m.fecha_fin,
                    tm.nombre AS nombre_membresia,
                    CAST(DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(m.fecha_fin AS DATE)) AS INT) + 1 AS dias_restantes,
                    CASE WHEN m.cod_membresia IS NOT NULL AND CAST(m.fecha_inicio AS DATE) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS aun_no_inicia
                FROM socios s
                OUTER APPLY (
                    SELECT TOP 1 mem.cod_membresia, mem.cod_tipo_membresia, mem.fecha_inicio, mem.fecha_fin
                    FROM membresias mem
                    WHERE mem.id_socio = s.id_socio
                      AND mem.estado = 1
                    ORDER BY mem.fecha_fin DESC, mem.cod_membresia DESC
                ) m
                LEFT JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia
                WHERE s.dni_socio = @dni
                  AND s.estado = 1;",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm));

            return MapearInfoAcceso(dt);
        }

        public InfoAccesoSocio ObtenerEstadoAccesoPorId(int idSocio)
        {
            DataTable dt = HelperBD.EjecutarLectura(@"
                SELECT TOP 1
                    s.id_socio,
                    s.nombre,
                    s.apellido,
                    s.foto,
                    m.cod_membresia,
                    m.fecha_inicio,
                    m.fecha_fin,
                    tm.nombre AS nombre_membresia,
                    CAST(DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(m.fecha_fin AS DATE)) AS INT) + 1 AS dias_restantes,
                    CASE WHEN m.cod_membresia IS NOT NULL AND CAST(m.fecha_inicio AS DATE) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS aun_no_inicia
                FROM socios s
                OUTER APPLY (
                    SELECT TOP 1 mem.cod_membresia, mem.cod_tipo_membresia, mem.fecha_inicio, mem.fecha_fin
                    FROM membresias mem
                    WHERE mem.id_socio = s.id_socio
                      AND mem.estado = 1
                    ORDER BY mem.fecha_fin DESC, mem.cod_membresia DESC
                ) m
                LEFT JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia
                WHERE s.id_socio = @id_socio
                  AND s.estado = 1;",
                cmd => cmd.Parameters.AddWithValue("@id_socio", idSocio));

            return MapearInfoAcceso(dt);
        }

        private static InfoAccesoSocio MapearInfoAcceso(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            CultureInfo cultura = new CultureInfo("es-ES");
            bool tieneMembresia = row["cod_membresia"] != DBNull.Value;

            return new InfoAccesoSocio
            {
                IdSocio = Convert.ToInt32(row["id_socio"]),
                Nombre = row["nombre"]?.ToString() ?? string.Empty,
                Apellido = row["apellido"]?.ToString() ?? string.Empty,
                Foto = row["foto"] != DBNull.Value ? (byte[])row["foto"] : null,
                TieneMembresiaActiva = tieneMembresia,
                NombreMembresia = tieneMembresia && row["nombre_membresia"] != DBNull.Value
                    ? row["nombre_membresia"].ToString()
                    : "Sin Membresía",
                FechaInicioTexto = tieneMembresia && row["fecha_inicio"] != DBNull.Value
                    ? Convert.ToDateTime(row["fecha_inicio"]).ToString("d 'de' MMMM", cultura)
                    : "--/--",
                FechaFinTexto = tieneMembresia && row["fecha_fin"] != DBNull.Value
                    ? Convert.ToDateTime(row["fecha_fin"]).ToString("d 'de' MMMM", cultura)
                    : "--/--",
                DiasRestantes = tieneMembresia && row["dias_restantes"] != DBNull.Value
                    ? Convert.ToInt32(row["dias_restantes"])
                    : 0,
                AunNoInicia = tieneMembresia && row["aun_no_inicia"] != DBNull.Value && Convert.ToInt32(row["aun_no_inicia"]) == 1
            };
        }

        public int ContarTiposMembresia(string dni) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(*) FROM membresias m INNER JOIN socios s ON m.id_socio = s.id_socio WHERE s.dni_socio = @dni AND s.estado = 1 AND m.estado = 1",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));

        public int ContarTiposMembresia(byte[] huella) =>
            HelperBD.EjecutarEscalar<int>("SELECT COUNT(m.huella) FROM membresias m INNER JOIN socios s ON m.id_socio = s.id_socio WHERE m.huella = @huella AND s.estado = 1 AND m.estado = 1",
                cmd => cmd.Parameters.AddWithValue("@huella", huella));

        public DataTable TraerDatosDeSocioPorDni(string dni) =>
            HelperBD.EjecutarLectura("SELECT id_socio, nombre, apellido, foto FROM socios WHERE dni_socio = @dni AND estado = 1",
                cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));

        public DataTable traerDatosDeSocioPorHuella(byte[] huella) =>
            HelperBD.EjecutarLectura("SELECT s.id_socio, s.nombre, s.apellido, s.foto FROM socios s INNER JOIN huellas_digitales h ON s.id_socio = h.id_socio WHERE h.huella = @huella AND s.estado = 1",
                cmd => cmd.Parameters.AddWithValue("@huella", huella));

        public string[] BuscarPorDni(string dni)
        {
            List<string> result = new List<string>();
            string query = @"SELECT TOP 1 m.fecha_inicio, m.fecha_fin 
                             FROM socios s INNER JOIN membresias m ON s.id_socio = m.id_socio 
                             WHERE s.dni_socio = @dni AND s.estado = 1 AND m.estado = 1 ORDER BY m.fecha_fin DESC";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd => cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni)));
            if (dt.Rows.Count > 0)
            {
                DateTime fechaInicio = Convert.ToDateTime(dt.Rows[0]["fecha_inicio"]);
                DateTime fechaFin = Convert.ToDateTime(dt.Rows[0]["fecha_fin"]);
                int diasRestantes = (fechaFin.Date - DateTime.Today).Days + 1;

                CultureInfo cultura = new CultureInfo("es-ES");
                result.Add(fechaInicio.ToString("d 'de' MMMM", cultura));
                result.Add(fechaFin.ToString("d 'de' MMMM", cultura));
                result.Add(diasRestantes.ToString());
            }
            return result.ToArray();
        }

        public string[] buscarPorHuella(byte[] huella, int cod_tipo_membresia)
        {
            List<string> result = new List<string>();
            string query = "SELECT m.fecha_inicio, m.fecha_fin FROM Membresias m INNER JOIN socios s ON m.id_socio = s.id_socio WHERE m.huella = @huella AND m.cod_tipo_membresia = @cod_tipo_membresia AND s.estado = 1 AND m.estado = 1";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@huella", huella);
                cmd.Parameters.AddWithValue("@cod_tipo_membresia", cod_tipo_membresia);
            });

            CultureInfo cultura = new CultureInfo("es-ES");
            foreach (DataRow row in dt.Rows)
            {
                DateTime fecha_inicio = Convert.ToDateTime(row["fecha_inicio"]);
                DateTime fecha_fin = Convert.ToDateTime(row["fecha_fin"]);
                int dias_restantes = (fecha_fin.Date - DateTime.Today).Days + 1;

                result.Add(fecha_inicio.ToString("d 'de' MMMM", cultura));
                result.Add(fecha_fin.ToString("d 'de' MMMM", cultura));
                result.Add(dias_restantes.ToString());
            }
            return result.ToArray();
        }

        public string[] buscarPorDni(string dni, int cod_tipo_membresia)
        {
            List<string> result = new List<string>();
            string query = "SELECT m.fecha_inicio, m.fecha_fin FROM Membresias m INNER JOIN socios s ON m.id_socio = s.id_socio WHERE s.dni_socio = @dni AND m.cod_tipo_membresia = @cod_tipo_membresia AND s.estado = 1 AND m.estado = 1";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@dni", NormalizarDni(dni));
                cmd.Parameters.AddWithValue("@cod_tipo_membresia", cod_tipo_membresia);
            });

            CultureInfo cultura = new CultureInfo("es-ES");
            foreach (DataRow row in dt.Rows)
            {
                DateTime fecha_inicio = Convert.ToDateTime(row["fecha_inicio"]);
                DateTime fecha_fin = Convert.ToDateTime(row["fecha_fin"]);
                int dias_restantes = (fecha_fin.Date - DateTime.Today).Days + 1;

                result.Add(fecha_inicio.ToString("d 'de' MMMM", cultura));
                result.Add(fecha_fin.ToString("d 'de' MMMM", cultura));
                result.Add(dias_restantes.ToString());
            }
            return result.ToArray();
        }

        public string[] buscarPorHuella(byte[] huella)
        {
            List<string> result = new List<string>();
            string query = @"SELECT m.fecha_inicio, m.fecha_fin FROM socios s 
                             INNER JOIN membresias m ON s.id_socio = m.id_socio 
                             INNER JOIN huellas_digitales h ON s.id_socio = h.id_socio 
                             WHERE CONVERT(VARCHAR(MAX), h.huella, 1) = @huellaBase64 AND s.estado = 1 AND m.estado = 1";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd => cmd.Parameters.AddWithValue("@huellaBase64", huella));

            CultureInfo cultura = new CultureInfo("es-ES");
            foreach (DataRow row in dt.Rows)
            {
                DateTime fecha_inicio = Convert.ToDateTime(row["fecha_inicio"]);
                DateTime fecha_fin = Convert.ToDateTime(row["fecha_fin"]);
                int dias_restantes = (fecha_fin.Date - DateTime.Today).Days + 1;

                result.Add(fecha_inicio.ToString("d 'de' MMMM", cultura));
                result.Add(fecha_fin.ToString("d 'de' MMMM", cultura));
                result.Add(dias_restantes.ToString());
            }
            return result.ToArray();
        }

        public string[] BuscarPorIdSocio(int id_socio)
        {
            List<string> result = new List<string>();
            string query = "SELECT m.fecha_inicio, m.fecha_fin FROM Membresias m INNER JOIN socios s ON m.id_socio = s.id_socio WHERE m.id_socio = @id_socio AND s.estado = 1 AND m.estado = 1";

            DataTable dt = HelperBD.EjecutarLectura(query, cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio));

            CultureInfo cultura = new CultureInfo("es-ES");
            foreach (DataRow row in dt.Rows)
            {
                DateTime fecha_inicio = Convert.ToDateTime(row["fecha_inicio"]);
                DateTime fecha_fin = Convert.ToDateTime(row["fecha_fin"]);
                int dias_restantes = (fecha_fin.Date - DateTime.Today).Days + 1;

                result.Add(fecha_inicio.ToString("d 'de' MMMM", cultura));
                result.Add(fecha_fin.ToString("d 'de' MMMM", cultura));
                result.Add(dias_restantes.ToString());
            }
            return result.ToArray();
        }

        public void RegistrarAsistencia(int idSocio)
        {
            HelperBD.EjecutarAccionTransaccional((conn, tx) =>
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO asistencias (id_socio) VALUES (@id_socio)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id_socio", idSocio);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public bool SocioYaIngresoHoy(int idSocio)
        {
            int count = HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(*) FROM asistencias WHERE id_socio = @idSocio AND CAST(fecha_asistencia AS DATE) = CAST(GETDATE() AS DATE);",
                cmd => cmd.Parameters.AddWithValue("@idSocio", idSocio));
            return count > 0;
        }
    }
}