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
            Console.WriteLine("--- MAL: PingüinoMal hereda Volar() pero no puede hacerlo ---");
            var pingüinoMal = new PingüinoMal();
            try { pingüinoMal.Volar(); }
            catch (NotSupportedException e) { Console.WriteLine($"ERROR: {e.Message}"); }

            Console.WriteLine("\n--- BIEN: Interfaces separadas por comportamiento ---");
            HacerVolar(new Aguila());
            var pinguino = new Pinguino();
            pinguino.Comer();
            pinguino.Nadar();
            // HacerVolar(pinguino); // Error de compilación: correcto por diseño
        }
    }
}
