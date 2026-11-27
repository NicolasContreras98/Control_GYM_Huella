using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    public class FinanzasMensualesRepositorio
    {
        private string Escapar(string texto) =>
            (texto ?? string.Empty).Replace("'", "''");

        public DataTable ObtenerResumenInternoSistema(int mes, int anio)
        {
            string sql = $@"
                SELECT 
                    ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND (concepto LIKE '%Membresía%' OR concepto LIKE '%Renovación%') THEN monto ELSE 0 END), 0) AS IngresosCuotas,
                    ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND concepto NOT LIKE '%Membresía%' AND concepto NOT LIKE '%Renovación%' AND concepto LIKE 'Venta%' THEN monto ELSE 0 END), 0) AS IngresosVentas,
                    ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND concepto NOT LIKE '%Membresía%' AND concepto NOT LIKE '%Renovación%' AND concepto NOT LIKE 'Venta%' AND concepto NOT LIKE '%Apertura%' THEN monto ELSE 0 END), 0) AS IngresosExtras,
                    ISNULL(SUM(CASE WHEN tipo = 'Ingreso' AND concepto NOT LIKE '%Apertura%' THEN monto ELSE 0 END), 0) AS TotalIngresosInternos,
                    ISNULL(SUM(CASE WHEN tipo = 'Gasto' THEN monto ELSE 0 END), 0) AS TotalGastosInternos
                FROM movimientos_caja
                WHERE ISNULL(estado, 1) = 1
                  AND MONTH(fecha) = {mes}
                  AND YEAR(fecha) = {anio}";

            return HelperBD.EjecutarLectura(sql);
        }

        public DataTable ObtenerMovimientosExternos(int mes, int anio)
        {
            string sql = $@"
                SELECT 
                    f.id_movimiento_ext,
                    CONVERT(VARCHAR(10), f.fecha_registro, 103) AS fecha,
                    f.tipo,
                    f.categoria,
                    f.concepto,
                    f.monto,
                    ISNULL(NULLIF(LTRIM(RTRIM(CONCAT(p.nombre, ' ', p.apellido))), ''), ISNULL(NULLIF(f.dni_usuario, ''), 'Sistema')) AS usuario
                FROM finanzas_externas_mensuales f
                LEFT JOIN perfiles p ON f.dni_usuario = p.dni
                WHERE f.estado = 1
                  AND f.mes = {mes}
                  AND f.anio = {anio}
                ORDER BY f.tipo DESC, f.id_movimiento_ext DESC";

            return HelperBD.EjecutarLectura(sql);
        }

        public int ContarMovimientosExternos(int mes, int anio)
        {
            string sql = $@"
                SELECT COUNT(*)
                FROM finanzas_externas_mensuales
                WHERE estado = 1
                  AND mes = {mes}
                  AND anio = {anio}";

            DataTable dt = HelperBD.EjecutarLectura(sql);
            return (dt != null && dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }

        public bool RegistrarMovimientoExterno(string tipo, string categoria, string concepto, long monto, int mes, int anio, string dniUsuario)
        {
            string dniLimpio = Escapar((dniUsuario ?? string.Empty).Trim().ToUpperInvariant());
            string sql = $@"
                SET NOCOUNT ON;
                INSERT INTO finanzas_externas_mensuales (tipo, categoria, concepto, monto, mes, anio, fecha_registro, dni_usuario, estado)
                VALUES ('{Escapar(tipo)}', '{Escapar(categoria)}', '{Escapar(concepto)}', {monto}, {mes}, {anio}, GETDATE(), '{dniLimpio}', 1);
                SELECT 1 AS Resultado;";

            DataTable dt = HelperBD.EjecutarLectura(sql);
            return dt != null && dt.Rows.Count > 0;
        }

        public bool EditarMovimientoExterno(int idMovimiento, string tipo, string categoria, string concepto, long monto, int mes, int anio)
        {
            string sql = $@"
                SET NOCOUNT ON;
                UPDATE finanzas_externas_mensuales
                SET tipo = '{Escapar(tipo)}',
                    categoria = '{Escapar(categoria)}',
                    concepto = '{Escapar(concepto)}',
                    monto = {monto},
                    mes = {mes},
                    anio = {anio}
                WHERE id_movimiento_ext = {idMovimiento};
                SELECT @@ROWCOUNT AS Filas;";

            DataTable dt = HelperBD.EjecutarLectura(sql);
            return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public bool EliminarMovimientoExterno(int idMovimiento)
        {
            string sql = $@"
                SET NOCOUNT ON;
                UPDATE finanzas_externas_mensuales
                SET estado = 0
                WHERE id_movimiento_ext = {idMovimiento};
                SELECT @@ROWCOUNT AS Filas;";

            DataTable dt = HelperBD.EjecutarLectura(sql);
            return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public int CopiarDesdeMesAnterior(int mesDestino, int anioDestino, string dniUsuario)
        {
            int mesOrigen = mesDestino == 1 ? 12 : mesDestino - 1;
            int anioOrigen = mesDestino == 1 ? anioDestino - 1 : anioDestino;
            string dniLimpio = Escapar((dniUsuario ?? string.Empty).Trim().ToUpperInvariant());

            string sql = $@"
                SET NOCOUNT ON;
                INSERT INTO finanzas_externas_mensuales (tipo, categoria, concepto, monto, mes, anio, fecha_registro, dni_usuario, estado)
                SELECT tipo, categoria, concepto, monto, {mesDestino}, {anioDestino}, GETDATE(), '{dniLimpio}', 1
                FROM finanzas_externas_mensuales
                WHERE estado = 1
                  AND mes = {mesOrigen}
                  AND anio = {anioOrigen};
                SELECT @@ROWCOUNT AS Copiados;";

            DataTable dt = HelperBD.EjecutarLectura(sql);
            return (dt != null && dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }
    }
}