using System;
using System.Data;

namespace Control_Gym.Capa_de_presentacion
{
    public static class SesionUsuario
    {
        public static string Dni { get; set; }
        public static string Nombre { get; set; }
        public static string Rol { get; set; }
        public static int IdRol { get; set; }
        public static int IdSesionCaja { get; set; }

        private static DataTable PermisosTabla { get; set; }

        public static void CargarPermisos(DataTable dtPermisos)
        {
            PermisosTabla = dtPermisos;
        }

        public static bool TienePermiso(string modulo, string accion)
        {
            if (PermisosTabla == null) return false;

            string moduloSeguro = (modulo ?? string.Empty).Replace("'", "''");
            DataRow[] filas = PermisosTabla.Select($"nombre_modulo = '{moduloSeguro}'");

            if (filas.Length == 0) return false;

            DataRow fila = filas[0];

            switch (accion.ToLower())
            {
                case "ver": return Convert.ToBoolean(fila["puede_ver"]);
                case "crear": return Convert.ToBoolean(fila["puede_crear"]);
                case "editar": return Convert.ToBoolean(fila["puede_editar"]);
                case "desactivar": return Convert.ToBoolean(fila["puede_desactivar"]);
                case "especial": return Convert.ToBoolean(fila["puede_especial"]);
                case "filtro": return Convert.ToBoolean(fila["puede_filtro"]);
                default: return false;
            }
        }

        public static bool EsAdministrador => IdRol == 1 || (!string.IsNullOrWhiteSpace(Rol) && Rol.Trim().Equals("Administrador", StringComparison.OrdinalIgnoreCase));
    }
}