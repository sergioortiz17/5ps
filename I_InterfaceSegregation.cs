// I - Interface Segregation Principle (ISP)
// Los clientes no deben depender de interfaces que no usan.

namespace SOLID.ISP
{
    // MAL: Una interfaz gorda obliga a implementar métodos innecesarios
    interface IWorkerMal
    {
        void Trabajar();
        void Comer();
        void Dormir();
    }

    class RobotMal : IWorkerMal
    {
        public void Trabajar() => Console.WriteLine("Robot trabajando...");
        public void Comer() => throw new NotImplementedException(); // Los robots no comen
        public void Dormir() => throw new NotImplementedException(); // Los robots no duermen
    }

    // BIEN: Interfaces pequeñas y específicas
    interface ILaborable
    {
        void Trabajar();
    }

    interface IDescansable
    {
        void Comer();
        void Dormir();
    }

    class Empleado : ILaborable, IDescansable
    {
        public void Trabajar() => Console.WriteLine("Empleado trabajando...");
        public void Comer() => Console.WriteLine("Empleado comiendo...");
        public void Dormir() => Console.WriteLine("Empleado durmiendo...");
    }

    class Robot : ILaborable
    {
        public void Trabajar() => Console.WriteLine("Robot trabajando 24/7...");
    }
/////////////////////////////////////////////////////EJEMPLO DE USO
    static class IspEjemplo
    {
        public static void Run()
        {
            Console.WriteLine("--- MAL: RobotMal obligado a implementar métodos que no usa ---");
            var robotMal = new RobotMal();
            robotMal.Trabajar();
            try { robotMal.Comer(); }
            catch (NotImplementedException) { Console.WriteLine("ERROR: Robot.Comer() - NotImplementedException"); }
            try { robotMal.Dormir(); }
            catch (NotImplementedException) { Console.WriteLine("ERROR: Robot.Dormir() - NotImplementedException"); }

            Console.WriteLine("\n--- BIEN: Interfaces pequeñas, cada clase implementa solo lo que necesita ---");
            ILaborable[] trabajadores = { new Empleado(), new Robot() };
            foreach (var t in trabajadores)
                t.Trabajar();
        }
    }
}
