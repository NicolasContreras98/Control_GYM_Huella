using System.Drawing;

namespace Control_Gym.Capa_de_presentacion
{
    public class ColorItem
    {
        public string Nombre { get; set; }
        public Color Color { get; set; }

        public ColorItem(string nombre, Color color)
        {
            Nombre = nombre;
            Color = color;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}