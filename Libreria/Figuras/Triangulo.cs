namespace Libreria.Figuras
{
    public class Triangulo
    {
        public decimal CalcularArea(decimal baseTriangulo, decimal altura)
        {
            return (baseTriangulo * altura) / 2;
        }

        public decimal CalcularPerimetro(decimal lado1, decimal lado2, decimal lado3)
        {
            return lado1 + lado2 + lado3;
        }
    }
}
