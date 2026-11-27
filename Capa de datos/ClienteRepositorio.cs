using System;

namespace Control_Gym.Capa_de_datos
{
    internal class ClienteRepositorio
    {
        private static string NormalizarDni(string dni) => (dni ?? string.Empty).Trim().ToUpperInvariant();

        public bool ExisteDni(string dni)
        {
            string dniNorm = NormalizarDni(dni);
            if (string.IsNullOrWhiteSpace(dniNorm)) return false;

            return HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(1) FROM clientes WHERE dni_cliente = @dni",
                cmd => cmd.Parameters.AddWithValue("@dni", dniNorm)) > 0;
        }

        public bool ExisteEmail(string email)
        {
            string emailNorm = (email ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(emailNorm)) return false;

            return HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(1) FROM clientes WHERE LOWER(LTRIM(RTRIM(email))) = LOWER(@email)",
                cmd => cmd.Parameters.AddWithValue("@email", emailNorm)) > 0;
        }

        public bool Guardar(string dniCliente, string nombre, string apellido, string telefono, string domicilio, string email)
        {
            const string query = @"
                INSERT INTO clientes (dni_cliente, nombre, apellido, telefono, domicilio, email)
                VALUES (@dni_cliente, @nombre, @apellido, @telefono, @domicilio, @email)";

            return HelperBD.EjecutarAccion(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@dni_cliente", NormalizarDni(dniCliente));
                cmd.Parameters.AddWithValue("@nombre", (nombre ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@apellido", (apellido ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@telefono", (telefono ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@domicilio", (domicilio ?? string.Empty).Trim());
                cmd.Parameters.AddWithValue("@email", (email ?? string.Empty).Trim());
            });
        }
    }
}