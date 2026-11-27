using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    internal class SesionesCajaRepositorio
    {
        public DataTable ObtenerTodos()
        {
            string query = @"
            SELECT 
                s.id_sesion AS [id_sesion],
                s.dni AS [dni],
                ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(p.nombre, ' ', p.apellido))), ''), ISNULL(NULLIF(s.dni, ''), 'Sistema')) AS [Perfil],
                s.fecha_apertura AS [Apertura],
                s.fecha_cierre AS [Cierre],
                CAST(ISNULL(s.monto_inicial, 0) AS BIGINT) AS [monto_inicial],
                CAST(s.monto_final_teorico AS BIGINT) AS [Teórico],
                CAST(s.monto_final_real AS BIGINT) AS [monto_final_real],
                CASE 
                    WHEN s.estado = 'CERRADA' 
                        THEN CAST((ISNULL(s.monto_final_real, 0) - ISNULL(s.monto_final_teorico, 0)) AS BIGINT)
                    ELSE NULL
                END AS [Diferencia],
                s.estado AS [Estado],
                ISNULL(s.observaciones, '') AS [Observaciones]
            FROM sesiones_caja s
            LEFT JOIN perfiles p ON s.dni = p.dni
            ORDER BY s.id_sesion DESC;";

            return HelperBD.EjecutarLectura(query);
        }
    }
}