// D - Dependency Inversion Principle (DIP)
// Los módulos de alto nivel no deben depender de los de bajo nivel.
// Ambos deben depender de abstracciones.

namespace SOLID.DIP
{
    // MAL: Clase de alto nivel depende directamente de la implementación concreta
    class MySqlDatabase
    {
        public void Guardar(string data) => Console.WriteLine($"[MySQL] Guardando: {data}");
    }

    class ServicioUsuarioMal
    {
        private MySqlDatabase _db = new MySqlDatabase(); // acoplado a MySQL

        public void RegistrarUsuario(string nombre) => _db.Guardar(nombre);
    }

    // BIEN: Depender de la abstracción, no de la implementación
    interface IBaseDeDatos
    {
        void Guardar(string data);
    }

    class MySqlDb : IBaseDeDatos
    {
        public void Guardar(string data) => Console.WriteLine($"[MySQL] Guardando: {data}");
    }

    class MongoDb : IBaseDeDatos
    {
        public void Guardar(string data) => Console.WriteLine($"[MongoDB] Guardando: {data}");
    }

    class ServicioUsuario
    {
        private readonly IBaseDeDatos _db;

        // La dependencia se inyecta desde afuera (Dependency Injection)
        public ServicioUsuario(IBaseDeDatos db)
        {
            _db = db;
        }

        public void RegistrarUsuario(string nombre)
        {
            Console.WriteLine($"Registrando usuario: {nombre}");
            _db.Guardar(nombre);
        }
    }

    class DIPEjemplo
    {
        public static void Run()
        {
            Console.WriteLine("--- MAL: ServicioUsuarioMal acoplado directamente a MySQL ---");
            var servicioMal = new ServicioUsuarioMal();
            servicioMal.RegistrarUsuario("Carlos");

            Console.WriteLine("\n--- BIEN: Dependencia inyectada, fácil de cambiar de motor ---");
            var servicioMysql = new ServicioUsuario(new MySqlDb());
            servicioMysql.RegistrarUsuario("Ana");

            var servicioMongo = new ServicioUsuario(new MongoDb());
            servicioMongo.RegistrarUsuario("Luis");
        }
    }
}
