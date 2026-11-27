using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Control_Gym.Capa_de_datos
{
    public class ExportarExcelRepositorio
    {
        public class TablaExportableInfo
        {
            public string Clave { get; set; }
            public string NombreMostrar { get; set; }
            public string NombreHojaExcel { get; set; }
            public string ConsultaBaseSQL { get; set; }
            public string ColumnaFecha { get; set; } // Null si es catálogo sin filtro de fecha
            public string ClausulaOrderBy { get; set; }

            public bool SoportaFiltroFecha => !string.IsNullOrWhiteSpace(ColumnaFecha);
            public override string ToString() => NombreMostrar;
        }

        public List<TablaExportableInfo> ObtenerTablasDisponibles()
        {
            return new List<TablaExportableInfo>
            {
                new TablaExportableInfo
                {
                    Clave = "socios",
                    NombreMostrar = "🏋️ Socios",
                    NombreHojaExcel = "Socios",
                    ColumnaFecha = "fecha_creacion",
                    ClausulaOrderBy = "ORDER BY apellido ASC, nombre ASC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            dni_socio AS [DNI],
                            nombre AS [Nombre],
                            apellido AS [Apellido],
                            ISNULL(telefono, '') AS [Teléfono],
                            ISNULL(email, '') AS [Email],
                            fecha_creacion AS [Fecha Alta],
                            CASE WHEN ISNULL(estado, 1) = 1 THEN 'Activo' ELSE 'Inactivo' END AS [Estado]
                        FROM socios"
                },
                new TablaExportableInfo
                {
                    Clave = "membresias",
                    NombreMostrar = "💳 Membresías",
                    NombreHojaExcel = "Membresías",
                    ColumnaFecha = "m.fecha_inicio",
                    ClausulaOrderBy = "ORDER BY m.fecha_inicio DESC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            ISNULL(s.dni_socio, '') AS [DNI Socio],
                            ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(s.nombre, ' ', s.apellido))), ''), 'Socio eliminado') AS [Socio],
                            ISNULL(tm.nombre, 'Sin plan') AS [Plan],
                            ISNULL(tm.precio, 0) AS [Valor],
                            m.fecha_inicio AS [Fecha Inicio],
                            m.fecha_fin AS [Fecha Vencimiento],
                            CASE WHEN ISNULL(m.estado, 1) = 1 THEN 'Activa' ELSE 'Inactiva' END AS [Estado]
                        FROM membresias m
                        LEFT JOIN socios s ON m.id_socio = s.id_socio
                        LEFT JOIN tipos_membresias tm ON m.cod_tipo_membresia = tm.cod_tipo_membresia"
                },
                new TablaExportableInfo
                {
                    Clave = "asistencias",
                    NombreMostrar = "📅 Asistencias",
                    NombreHojaExcel = "Asistencias",
                    ColumnaFecha = "a.fecha_asistencia",
                    ClausulaOrderBy = "ORDER BY a.fecha_asistencia DESC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            a.fecha_asistencia AS [Fecha y Hora Ingreso],
                            ISNULL(s.dni_socio, '') AS [DNI Socio],
                            ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(s.nombre, ' ', s.apellido))), ''), 'Socio eliminado') AS [Socio]
                        FROM asistencias a
                        LEFT JOIN socios s ON a.id_socio = s.id_socio"
                },
                new TablaExportableInfo
                {
                    Clave = "ventas",
                    NombreMostrar = "🛒 Ventas",
                    NombreHojaExcel = "Ventas",
                    ColumnaFecha = "v.fecha",
                    ClausulaOrderBy = "ORDER BY v.fecha DESC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            v.num_venta AS [N° Venta],
                            v.fecha AS [Fecha],
                            ISNULL(v.dni_cliente, '') AS [DNI Cliente],
                            ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(c.nombre, ' ', c.apellido))), ''), ISNULL(NULLIF(v.dni_cliente, ''), 'Consumidor Final')) AS [Cliente],
                            ISNULL(STUFF((
                                SELECT ', ' + ISNULL(p.nombre, 'Producto') + ' (x' + CAST(dv.cantidad AS VARCHAR(10)) + ')'
                                FROM detalles_ventas dv
                                LEFT JOIN productos p ON dv.cod_producto = p.cod_producto
                                WHERE dv.num_venta = v.num_venta
                                FOR XML PATH(''), TYPE
                            ).value('.', 'NVARCHAR(MAX)'), 1, 2, ''), '') AS [Detalle Productos],
                            ISNULL(v.total, 0) AS [Total],
                            ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(pf.nombre, ' ', pf.apellido))), ''), ISNULL(NULLIF(v.dni, ''), 'Sistema')) AS [Vendedor],
                            CASE WHEN ISNULL(v.estado, 1) = 1 THEN 'Válida' ELSE 'Anulada' END AS [Estado]
                        FROM ventas v
                        LEFT JOIN clientes c ON v.dni_cliente = c.dni_cliente
                        LEFT JOIN perfiles pf ON v.dni = pf.dni"
                },
                new TablaExportableInfo
                {
                    Clave = "productos",
                    NombreMostrar = "📦 Productos (Stock)",
                    NombreHojaExcel = "Productos",
                    ColumnaFecha = null,
                    ClausulaOrderBy = "ORDER BY p.nombre ASC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            p.nombre AS [Producto],
                            ISNULL(tp.nombre, 'Sin categoría') AS [Categoría],
                            ISNULL(p.precio_venta, 0) AS [Precio Venta],
                            ISNULL(p.stock, 0) AS [Stock Actual],
                            ISNULL(p.stock_minimo, 0) AS [Stock Mínimo],
                            p.fecha_venc AS [Vencimiento],
                            CASE WHEN ISNULL(p.estado, 1) = 1 THEN 'Activo' ELSE 'Inactivo' END AS [Estado]
                        FROM productos p
                        LEFT JOIN tipos_productos tp ON p.cod_tipo_producto = tp.cod_tipo_producto"
                },
                new TablaExportableInfo
                {
                    Clave = "movimientos_caja",
                    NombreMostrar = "💸 Movimientos de Caja",
                    NombreHojaExcel = "Movimientos Caja",
                    ColumnaFecha = "mc.fecha",
                    ClausulaOrderBy = "ORDER BY mc.fecha DESC",
                    ConsultaBaseSQL = @"
                        SELECT 
                            mc.fecha AS [Fecha],
                            ISNULL(mc.tipo, '') AS [Tipo],
                            ISNULL(mc.concepto, '') AS [Concepto],
                            ISNULL(NULLIF(LTRIM(RTRIM(mc.medio_pago)), ''), 'Efectivo') AS [Medio de Pago],
                            ISNULL(mc.monto, 0) AS [Monto],
                            ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(pf.nombre, ' ', pf.apellido))), ''), ISNULL(NULLIF(mc.dni, ''), 'Sistema')) AS [Responsable],
                            CASE WHEN ISNULL(mc.estado, 1) = 1 THEN 'Válido' ELSE 'Anulado' END AS [Estado]
                        FROM movimientos_caja mc
                        LEFT JOIN perfiles pf ON mc.dni = pf.dni"
                }
            };
        }

        public DataTable ObtenerDatosTabla(TablaExportableInfo tabla, bool filtrarPorFecha, DateTime fechaDesde, DateTime fechaHasta)
        {
            string sqlFinal = tabla.ConsultaBaseSQL;

            if (filtrarPorFecha && tabla.SoportaFiltroFecha)
            {
                string strDesde = fechaDesde.Date.ToString("yyyy-MM-dd'T'00:00:00", CultureInfo.InvariantCulture);
                string strHastaExclusivo = fechaHasta.Date.AddDays(1).ToString("yyyy-MM-dd'T'00:00:00", CultureInfo.InvariantCulture);

                sqlFinal += $"\nWHERE {tabla.ColumnaFecha} >= '{strDesde}' AND {tabla.ColumnaFecha} < '{strHastaExclusivo}'";
            }

            if (!string.IsNullOrWhiteSpace(tabla.ClausulaOrderBy))
            {
                sqlFinal += $"\n{tabla.ClausulaOrderBy}";
            }

            return HelperBD.EjecutarLectura(sqlFinal);
        }
    }
}