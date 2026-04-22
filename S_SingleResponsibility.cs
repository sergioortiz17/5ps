// S - Single Responsibility Principle (SRP)
// Una clase debe tener una sola razón para cambiar.

namespace SOLID.SRP
{
    // MAL: Esta clase hace demasiadas cosas
    class FacturaMal
    {
        public void Calcular() => Console.WriteLine("Calculando factura...");
        public void Guardar() => Console.WriteLine("Guardando en base de datos...");
        public void Imprimir() => Console.WriteLine("Imprimiendo factura...");
    }

    // BIEN: Cada clase tiene una sola responsabilidad
    class Factura
    {
        public decimal Total { get; set; }
        public void Calcular() => Console.WriteLine("Calculando factura...");
    }

    class FacturaRepositorio
    {
        public void Guardar(Factura f) => Console.WriteLine("Guardando factura en BD...");
    }

    class FacturaImpresora
    {
        public void Imprimir(Factura f) => Console.WriteLine($"Imprimiendo factura con total: {f.Total}");
    }

    class SRPEjemplo
    {
        public static void Run()
        {
            Console.WriteLine("--- MAL: Una clase con múltiples responsabilidades ---");
            var facturaMal = new FacturaMal();
            facturaMal.Calcular();
            facturaMal.Guardar();
            facturaMal.Imprimir();

            Console.WriteLine("\n--- BIEN: Cada clase con una sola responsabilidad ---");
            var factura = new Factura { Total = 1500m };
            factura.Calcular();
            new FacturaRepositorio().Guardar(factura);
            new FacturaImpresora().Imprimir(factura);
        }
    }
}
