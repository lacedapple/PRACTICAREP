namespace Libreria.Figuras
{
    public class Rectangulo
    {
        public decimal CalcularArea(decimal baseRectangulo, decimal altura)
        {
            return baseRectangulo * altura;
        }

        public decimal CalcularPerimetro(decimal baseRectangulo, decimal altura)
        {
            return 2 * (baseRectangulo + altura);
        }
    }
}
