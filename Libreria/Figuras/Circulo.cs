using System.Reflection.Metadata.Ecma335;

namespace Libreria.Figuras
{
    public class Circulo
    {
        public decimal CalcularArea(decimal radio)
        {
            return 3.14M * radio * radio;
        }

        public decimal CalcularPerimetro(decimal radio)
        {
            decimal diametro = 2 * radio;
            return 3.14M * diametro;
        }
    }
}
