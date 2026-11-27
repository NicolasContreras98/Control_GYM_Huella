using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Control_Gym.Capa_de_datos
{
    internal class HuellaRepositorio
    {
        public bool ResetearHuella(int id_socio)
        {
            return HelperBD.EjecutarAccion("DELETE FROM huellas_digitales WHERE id_socio = @id_socio",
                                  cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio));
        }

        public bool GuardarHuella(int id_socio, byte[] huella)
        {
            int numeroHuellas = HelperBD.EjecutarEscalar<int>(
                "SELECT COUNT(*) FROM huellas_digitales WHERE id_socio = @id_socio",
                cmd => cmd.Parameters.AddWithValue("@id_socio", id_socio));

            if (numeroHuellas >= 3)
            {
                MessageBox.Show("El socio ya tiene el máximo permitido de 3 huellas registradas.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            return HelperBD.EjecutarAccion(
                "INSERT INTO huellas_digitales (id_socio, huella, fecha_registro) VALUES (@id_socio, @huella, GETDATE())",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@id_socio", id_socio);
                    cmd.Parameters.AddWithValue("@huella", huella);
                });
        }

        public List<(int id_socio, byte[] huella)> ObtenerHuellasDesdeDB()
        {
            List<(int, byte[])> huellas = new List<(int, byte[])>();
            DataTable dt = HelperBD.EjecutarLectura("SELECT id_socio, huella FROM huellas_digitales");

            foreach (DataRow row in dt.Rows)
            {
                huellas.Add((Convert.ToInt32(row["id_socio"]), row["huella"] as byte[]));
            }
            return huellas;
        }
    }
}