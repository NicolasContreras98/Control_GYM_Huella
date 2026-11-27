using System;
using System.Data;

namespace Control_Gym.Capa_de_datos
{
    public class MovimientoCajaRepositorio
    {
        public DataTable ObtenerTodos()
        {
            string query = @"
                SELECT 
                    id_movimiento, 
                    id_sesion, 
                    fecha, 
                    ISNULL(concepto, '') AS concepto, 
                    ISNULL(tipo, 'Ingreso') AS tipo, 
                    ISNULL(monto, 0) AS monto, 
                    ISNULL(NULLIF(LTRIM(RTRIM(medio_pago)), ''), 'Efectivo') AS medio_pago,
                    ISNULL(estado, 1) AS estado
                FROM movimientos_caja 
                ORDER BY id_sesion DESC, fecha DESC";

            return HelperBD.EjecutarLectura(query);
        }
    }
}