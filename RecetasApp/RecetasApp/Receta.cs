using System.Drawing;

namespace RecetasApp
{
    public class Receta
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Tiempo { get; set; }
        public int Porciones { get; set; }
        public Color Color { get; set; }
        public string[] Ingredientes { get; set; }
        public string[] Pasos { get; set; }

        public Receta(string nombre, string categoria, string tiempo, int porciones,
                      Color color, string[] ingredientes, string[] pasos)
        {
            Nombre = nombre;
            Categoria = categoria;
            Tiempo = tiempo;
            Porciones = porciones;
            Color = color;
            Ingredientes = ingredientes;
            Pasos = pasos;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
