// L - Liskov Substitution Principle (LSP)
// Los subtipos deben poder sustituir a sus tipos base sin romper el comportamiento.

namespace SOLID.LSP
{
    // MAL: Pinguino hereda de Ave pero no puede volar → rompe el contrato
    class AveMal
    {
        public virtual void Volar() => Console.WriteLine("Volando...");
    }

    class PingüinoMal : AveMal
    {
        public override void Volar() => throw new NotSupportedException("Los pingüinos no vuelan!");
    }

    // BIEN: Separar comportamientos en interfaces específicas
    interface IAve
    {
        void Comer();
    }

    interface IAveVoladora : IAve
    {
        void Volar();
    }

    class Aguila : IAveVoladora
    {
        public void Comer() => Console.WriteLine("Águila comiendo...");
        public void Volar() => Console.WriteLine("Águila volando alto!");
    }

    class Condor : IAveVoladora
    {
        public void Comer() => Console.WriteLine("Cóndor comiendo...");
        public void Volar() => Console.WriteLine("Cóndor volando en las montañas!");
    }

    class Halcon : IAveVoladora
    {
        public void Comer() => Console.WriteLine("Cóndor comiendo...");
        public void Volar() => Console.WriteLine("Halcon volando en las sierras!");
    }

    class Pinguino : IAve
    {
        public void Comer() => Console.WriteLine("Pingüino comiendo...");
        public void Nadar() => Console.WriteLine("Pingüino nadando!");
    }

    class LSPEjemplo
    {
        static void HacerVolar(IAveVoladora ave) => ave.Volar();

        public static void Run()
        {
            Console.WriteLine("--- MAL: intercambio rompe el programa ---");
            AveMal a = new AveMal();
            a.Volar(); // OK

            a = new PingüinoMal(); // intercambio por la hija
            try { a.Volar(); }
            catch (NotSupportedException e) { Console.WriteLine($"ERROR: {e.Message}"); }

            Console.WriteLine("\n--- BIEN: intercambio funciona sin problemas ---");
            IAveVoladora v = new Aguila();
            HacerVolar(v); // OK

            v = new Condor(); // intercambio por otra hija
            HacerVolar(v); // también OK

            v = new Halcon(); // intercambio por otra hija
            HacerVolar(v); // también OK

        }
    }
}
