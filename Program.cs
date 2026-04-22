using SOLID.SRP;
using SOLID.OCP;
using SOLID.LSP;
using SOLID.ISP;
using SOLID.DIP;

while (true)
{
    Console.WriteLine("\n=== Principios SOLID ===");
    Console.WriteLine("1. S - Single Responsibility");
    Console.WriteLine("2. O - Open/Closed");
    Console.WriteLine("3. L - Liskov Substitution");
    Console.WriteLine("4. I - Interface Segregation");
    Console.WriteLine("5. D - Dependency Inversion");
    Console.WriteLine("0. Salir");
    Console.Write("\nElegí una opción: ");

    var opcion = Console.ReadLine();

    Console.WriteLine();

    switch (opcion)
    {
        case "1": SRPEjemplo.Run(); break;
        case "2": OCPEjemplo.Run(); break;
        case "3": LSPEjemplo.Run(); break;
        case "4": IspEjemplo.Run(); break;
        case "5": DIPEjemplo.Run(); break;
        case "0": return;
        default: Console.WriteLine("Opción inválida."); break;
    }
}
