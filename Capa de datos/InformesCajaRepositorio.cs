using System;
using System.Data;
using System.Globalization;

namespace Control_Gym.Capa_de_datos
{
    public class InformesCajaRepositorio
    {
        private string FormatearDesde(DateTime fecha) =>
            fecha.Date.ToString("yyyy-MM-dd'T'00:00:00", CultureInfo.InvariantCulture);

        // Día siguiente a las 00:00:00 para usar "<" y no perder registros del último segundo con milisegundos
        private string FormatearHastaExclusivo(DateTime fecha) =>
            fecha.Date.AddDays(1).ToString("yyyy-MM-dd'T'00:00:00", CultureInfo.InvariantCulture);

        /// <summary>
        /// Determina si conviene agrupar por día (<= 45 días) o por mes (> 45 días)
        /// para mantener la legibilidad estadística de las series temporales.
        /// </summary>
        public bool AgruparPorMes(DateTime desde, DateTime hasta)
        {
            return (hasta.Date - desde.Date).TotalDays > 45;
        }

        // =====================================================================
        // 1. FLUJO DE CAJA Y MEDIOS DE PAGO (movimientos_caja)
        // =====================================================================
        public DataTable ObtenerSerieFlujoCaja(DateTime desde, DateTime hasta)
        {
            int largoFecha = AgruparPorMes(desde, hasta) ? 7 : 10; // yyyy-MM o yyyy-MM-dd
            string sql = $@"
                SELECT 
                    CONVERT(VARCHAR({largoFecha}), fecha, 120) AS Periodo,
                    ISNULL(SUM(CASE WHEN tipo = 'Ingreso' THEN monto ELSE 0 END), 0) AS Ingresos,
                    ISNULL(SUM(CASE WHEN tipo = 'Gasto' THEN monto ELSE 0 END), 0) AS Gastos
                FROM movimientos_caja
                WHERE ISNULL(estado, 1) = 1
                  AND fecha >= '{FormatearDesde(desde)}'
                  AND fecha < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY CONVERT(VARCHAR({largoFecha}), fecha, 120)
                ORDER BY Periodo ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerDistribucionMediosPago(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    ISNULL(NULLIF(LTRIM(RTRIM(medio_pago)), ''), 'Sin especificar') AS MedioPago,
                    ISNULL(SUM(monto), 0) AS Total,
                    COUNT(*) AS Cantidad
                FROM movimientos_caja
                WHERE ISNULL(estado, 1) = 1
                  AND tipo = 'Ingreso'
                  AND fecha >= '{FormatearDesde(desde)}'
                  AND fecha < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(medio_pago)), ''), 'Sin especificar')
                ORDER BY Total DESC";

            return HelperBD.EjecutarLectura(sql);
        }

        // =====================================================================
        // 2. MEMBRESÍAS Y CUOTAS (cuotas + membresias + tipos_membresias)
        // =====================================================================
        public DataTable ObtenerRecaudacionPorPlan(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    tm.nombre AS PlanMembresia,
                    ISNULL(SUM(c.monto), 0) AS TotalRecaudado,
                    COUNT(c.cod_cuota) AS CantidadCuotas
                FROM cuotas c
                INNER JOIN membresias m ON c.cod_membresia = m.cod_membresia
                INNER JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia
                WHERE c.estado = 1
                  AND c.fecha_pago >= '{FormatearDesde(desde)}'
                  AND c.fecha_pago < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY tm.nombre
                ORDER BY TotalRecaudado ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerSerieCobroCuotas(DateTime desde, DateTime hasta)
        {
            int largoFecha = AgruparPorMes(desde, hasta) ? 7 : 10;
            string sql = $@"
                SELECT 
                    CONVERT(VARCHAR({largoFecha}), fecha_pago, 120) AS Periodo,
                    ISNULL(SUM(monto), 0) AS Total,
                    COUNT(*) AS Cantidad
                FROM cuotas
                WHERE estado = 1
                  AND fecha_pago >= '{FormatearDesde(desde)}'
                  AND fecha_pago < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY CONVERT(VARCHAR({largoFecha}), fecha_pago, 120)
                ORDER BY Periodo ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        // =====================================================================
        // 3. VENTAS Y PRODUCTOS (ventas + detalles_ventas + productos)
        // =====================================================================
        public DataTable ObtenerTopProductosVendidos(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT TOP 10
                    p.nombre AS Producto,
                    ISNULL(SUM(dv.subtotal), 0) AS Facturacion,
                    ISNULL(SUM(dv.subtotal - (ISNULL(p.precio_costo, 0) * dv.cantidad)), 0) AS GananciaEstimada,
                    ISNULL(SUM(dv.cantidad), 0) AS Unidades
                FROM detalles_ventas dv
                INNER JOIN ventas v ON dv.num_venta = v.num_venta
                INNER JOIN productos p ON dv.cod_producto = p.cod_producto
                WHERE v.estado = 1
                  AND v.fecha >= '{FormatearDesde(desde)}'
                  AND v.fecha < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY p.nombre
                ORDER BY Facturacion DESC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerVentasPorCategoria(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    tp.nombre AS Categoria,
                    ISNULL(SUM(dv.subtotal), 0) AS Total,
                    ISNULL(SUM(dv.cantidad), 0) AS Unidades
                FROM detalles_ventas dv
                INNER JOIN ventas v ON dv.num_venta = v.num_venta
                INNER JOIN productos p ON dv.cod_producto = p.cod_producto
                INNER JOIN tipos_productos tp ON p.cod_tipo_producto = tp.cod_tipo_producto
                WHERE v.estado = 1
                  AND v.fecha >= '{FormatearDesde(desde)}'
                  AND v.fecha < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY tp.nombre
                ORDER BY Total DESC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerResumenTicketsVenta(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    COUNT(*) AS CantidadVentas,
                    ISNULL(SUM(total), 0) AS TotalVendido,
                    ISNULL(AVG(CAST(total AS FLOAT)), 0) AS TicketPromedio,
                    ISNULL(MAX(total), 0) AS VentaMaxima
                FROM ventas
                WHERE estado = 1
                  AND fecha >= '{FormatearDesde(desde)}'
                  AND fecha < '{FormatearHastaExclusivo(hasta)}'";

            return HelperBD.EjecutarLectura(sql);
        }

        // =====================================================================
        // 4. AUDITORÍA DE ARQUEOS DE CAJA (sesiones_caja + perfiles)
        // =====================================================================
        public DataTable ObtenerArqueosSesiones(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    CONCAT('#', sc.id_sesion, ' (', CONVERT(VARCHAR(5), sc.fecha_cierre, 103), ')') AS SesionLabel,
                    ISNULL(sc.monto_final_teorico, 0) AS Teorico,
                    ISNULL(sc.monto_final_real, 0) AS Real,
                    (ISNULL(sc.monto_final_real, 0) - ISNULL(sc.monto_final_teorico, 0)) AS Diferencia
                FROM sesiones_caja sc
                WHERE sc.estado = 'CERRADA'
                  AND sc.fecha_cierre >= '{FormatearDesde(desde)}'
                  AND sc.fecha_cierre < '{FormatearHastaExclusivo(hasta)}'
                ORDER BY sc.id_sesion ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerDesviosPorCajero(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(pf.nombre, ' ', pf.apellido))), ''), ISNULL(NULLIF(sc.dni, ''), 'Sin asignar')) AS Cajero,
                    COUNT(sc.id_sesion) AS SesionesCerradas,
                    ISNULL(SUM(ISNULL(sc.monto_final_real, 0) - ISNULL(sc.monto_final_teorico, 0)), 0) AS DiferenciaAcumulada
                FROM sesiones_caja sc
                LEFT JOIN perfiles pf ON sc.dni = pf.dni
                WHERE sc.estado = 'CERRADA'
                  AND sc.fecha_cierre >= '{FormatearDesde(desde)}'
                  AND sc.fecha_cierre < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY pf.nombre, pf.apellido, sc.dni
                ORDER BY DiferenciaAcumulada ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        // =====================================================================
        // 5. CRECIMIENTO DE SOCIOS Y ASISTENCIAS (socios + asistencias)
        // =====================================================================
        public DataTable ObtenerAltasSocios(DateTime desde, DateTime hasta)
        {
            int largoFecha = AgruparPorMes(desde, hasta) ? 7 : 10;
            string sql = $@"
                SELECT 
                    CONVERT(VARCHAR({largoFecha}), fecha_creacion, 120) AS Periodo,
                    COUNT(*) AS NuevosSocios
                FROM socios
                WHERE fecha_creacion >= '{FormatearDesde(desde)}'
                  AND fecha_creacion < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY CONVERT(VARCHAR({largoFecha}), fecha_creacion, 120)
                ORDER BY Periodo ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerAsistenciasPorDiaSemana(DateTime desde, DateTime hasta)
        {
            string sql = $@"
                SELECT 
                    ((DATEPART(WEEKDAY, fecha_asistencia) + @@DATEFIRST - 2) % 7) + 1 AS NumDia,
                    CASE ((DATEPART(WEEKDAY, fecha_asistencia) + @@DATEFIRST - 2) % 7) + 1
                        WHEN 1 THEN 'Lunes'
                        WHEN 2 THEN 'Martes'
                        WHEN 3 THEN 'Miércoles'
                        WHEN 4 THEN 'Jueves'
                        WHEN 5 THEN 'Viernes'
                        WHEN 6 THEN 'Sábado'
                        WHEN 7 THEN 'Domingo'
                    END AS DiaSemana,
                    COUNT(*) AS Cantidad
                FROM asistencias
                WHERE fecha_asistencia >= '{FormatearDesde(desde)}'
                  AND fecha_asistencia < '{FormatearHastaExclusivo(hasta)}'
                GROUP BY ((DATEPART(WEEKDAY, fecha_asistencia) + @@DATEFIRST - 2) % 7) + 1
                ORDER BY NumDia ASC";

            return HelperBD.EjecutarLectura(sql);
        }

        public int ObtenerTotalSociosActivos()
        {
            DataTable dt = HelperBD.EjecutarLectura("SELECT COUNT(*) FROM socios WHERE estado = 1");
            return (dt != null && dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }
    }
}