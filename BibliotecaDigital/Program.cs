namespace BibliotecaDigital
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Año { get; set; }
        public string Descripcion { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---- Datos iniciales para pruebas ----
            List<Libro> libros = new List<Libro>()
            {
                new Libro {Titulo = "Programación Básica", Autor = "Ana López", Año = 2018, Descripcion="Introducción a variables y lógica."},
                new Libro {Titulo = "Algoritmos y Estructuras", Autor = "Carlos Pérez", Año = 2020, Descripcion="Temas de algoritmos, pilas y colas."},
                new Libro {Titulo = "Diseño Web", Autor = "María Gómez", Año = 2015, Descripcion="HTML, CSS y JavaScript para principiantes."},
                new Libro {Titulo = "Ciencia de Datos", Autor = "Laura Torres", Año = 2022, Descripcion="Conceptos de machine learning."},
                new Libro {Titulo = "Bases de Datos", Autor = "Carlos Pérez", Año = 2019, Descripcion="Modelo relacional y SQL."}
            };

            // Lista ordenada de autores para la búsqueda binaria
            string[] autoresOrdenados = { "Ana López", "Carlos Pérez", "Laura Torres", "María Gómez" };

            int opcion = -1;

            while (opcion != 0)
            {
                Console.WriteLine("\n========== SISTEMA DE BÚSQUEDA - BIBLIOTECA DIGITAL ==========");
                Console.WriteLine("1. Búsqueda lineal de libro por título");
                Console.WriteLine("2. Búsqueda binaria de autor");
                Console.WriteLine("3. Buscar libro más reciente y más antiguo");
                Console.WriteLine("4. Buscar coincidencias en descripciones");
                Console.WriteLine("5. Salir");
                Console.Write("Selecciona una opción: ");
                opcion = int.Parse(Console.ReadLine()!);

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        BuscarLibroPorTitulo(libros);
                        break;

                    case 2:
                        BuscarAutorBinario(autoresOrdenados);
                        break;

                    case 3:
                        BuscarLibrosExtremos(libros);
                        break;

                    case 4:
                        BuscarCoincidenciasDescripcion(libros);
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}
