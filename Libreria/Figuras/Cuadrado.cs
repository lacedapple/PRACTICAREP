using System.Diagnostics;

namespace Libreria.Figuras
{
    public class Cuadrado
    {
        public decimal CalcularArea(decimal lado)
        {
            return lado * lado;
        }

        public decimal CalcularPerimetro(decimal lado)
        {
            return lado * 4;
        }
    }
}
