using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    internal class AsistenciaRepositorio
    {
        /* ===================================================== */
        /* CONSULTAS Y FILTROS ESTANDARIZADOS                    */
        /* ===================================================== */

        public DataTable ObtenerAsistencias(DateTime fecha, string modoFiltro, string criterioBusqueda)
        {
            string query = @"
                SELECT 
                    a.id_asistencia,
                    CONVERT(DATE, a.fecha_asistencia) AS 'Fecha',
                    CONVERT(VARCHAR(5), a.fecha_asistencia, 108) AS 'Hora',
                    s.dni_socio AS 'DNI',
                    (s.nombre + ' ' + s.apellido) AS 'Socio',
                    ISNULL(mem.nombre_plan, 'Sin Membresía') AS 'Membresía',
                    CASE 
                        WHEN mem.fecha_fin IS NULL THEN '-'
                        WHEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(mem.fecha_fin AS DATE)) < 0 THEN '0 (Vencida)'
                        ELSE CONVERT(VARCHAR, DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(mem.fecha_fin AS DATE)))
                    END AS 'Días Restantes'
                FROM asistencias a
                INNER JOIN socios s ON a.id_socio = s.id_socio
                OUTER APPLY (
                    SELECT TOP 1 m.fecha_fin, tm.nombre AS nombre_plan
                    FROM membresias m
                    LEFT JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia
                    WHERE m.id_socio = s.id_socio
                      AND CONVERT(DATE, a.fecha_asistencia) BETWEEN CONVERT(DATE, m.fecha_inicio) AND CONVERT(DATE, m.fecha_fin)
                    ORDER BY m.estado DESC, m.fecha_fin DESC, m.cod_membresia DESC
                ) mem
                WHERE (
                    (@ModoFiltro = 'Dia' AND CONVERT(DATE, a.fecha_asistencia) = CONVERT(DATE, @Fecha))
                    OR (@ModoFiltro = 'Mes' AND MONTH(a.fecha_asistencia) = MONTH(@Fecha) AND YEAR(a.fecha_asistencia) = YEAR(@Fecha))
                    OR (@ModoFiltro = 'Anio' AND YEAR(a.fecha_asistencia) = YEAR(@Fecha))
                    OR (@ModoFiltro = 'Todos')
                )
                AND (s.dni_socio LIKE @Criterio OR (s.nombre + ' ' + s.apellido) LIKE @Criterio)
                ORDER BY a.fecha_asistencia DESC;";

            return HelperBD.EjecutarLectura(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                cmd.Parameters.AddWithValue("@ModoFiltro", modoFiltro ?? "Dia");
                cmd.Parameters.AddWithValue("@Criterio", "%" + (criterioBusqueda ?? string.Empty) + "%");
            });
        }
    }
}