// O - Open/Closed Principle (OCP)
// Las clases deben estar abiertas para extensión, cerradas para modificación.

namespace SOLID.OCP
{
    // MAL: Hay que modificar la clase cada vez que se agrega un descuento nuevo
    class CalculadoraDescuentoMal
    {
        public decimal Calcular(string tipo, decimal precio)
        {
            if (tipo == "VIP") return precio * 0.8m;
            if (tipo == "Estudiante") return precio * 0.9m;
            return precio;
        }
    }

    // BIEN: Se extiende sin modificar la clase base
    abstract class Descuento
    {
        public abstract decimal Aplicar(decimal precio);
    }

    class DescuentoVIP : Descuento
    {
        public override decimal Aplicar(decimal precio) => precio * 0.8m;
    }

    class DescuentoEstudiante : Descuento
    {
        public override decimal Aplicar(decimal precio) => precio * 0.9m;
    }

    // Nuevo descuento: no tocamos nada existente
    class DescuentoPromocion : Descuento
    {
        public override decimal Aplicar(decimal precio) => precio * 0.7m;
    }

    class CalculadoraDescuento
    {
        public decimal Calcular(Descuento descuento, decimal precio) => descuento.Aplicar(precio);
    }

    class OCPEjemplo
    {
        public static void Run()
        {
            decimal precio = 1000m;

            Console.WriteLine("--- MAL: if/else que hay que modificar para cada nuevo tipo ---");
            var calcMal = new CalculadoraDescuentoMal();
            Console.WriteLine($"VIP: {calcMal.Calcular("VIP", precio)}");
            Console.WriteLine($"Estudiante: {calcMal.Calcular("Estudiante", precio)}");

            Console.WriteLine("\n--- BIEN: Extendible sin tocar código existente ---");
            var calc = new CalculadoraDescuento();
            Console.WriteLine($"VIP: {calc.Calcular(new DescuentoVIP(), precio)}");
            Console.WriteLine($"Estudiante: {calc.Calcular(new DescuentoEstudiante(), precio)}");
            Console.WriteLine($"Promoción: {calc.Calcular(new DescuentoPromocion(), precio)}");
        }
    }
}
