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
            //  Datos iniciales para pruebas 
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

            // 1. BÚSQUEDA LINEAL

            static void BuscarLibroPorTitulo(List<Libro> libros)
            {
                Console.Write("Introduce el título a buscar: ");
                string titulo = Console.ReadLine()!;

                bool encontrado = false;

                foreach (var libro in libros)
                {
                    if (libro.Titulo.ToLower() == titulo.ToLower())
                    {
                        Console.WriteLine($"\nLibro encontrado:\nTítulo: {libro.Titulo}\nAutor: {libro.Autor}\nAño: {libro.Año}");
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                    Console.WriteLine("No se encontró el libro.");
            }

            // 2. BÚSQUEDA BINARIA EN AUTORES ORDENADOS

            static void BuscarAutorBinario(string[] autores)
            {
                Console.Write("Introduce el nombre del autor: ");
                string autor = Console.ReadLine()!;

                int inicio = 0;
                int fin = autores.Length - 1;

                while (inicio <= fin)
                {
                    int medio = (inicio + fin) / 2;

                    int comparacion = string.Compare(autor, autores[medio], true);

                    if (comparacion == 0)
                    {
                        Console.WriteLine($"Autor encontrado: {autores[medio]}");
                        return;
                    }
                    else if (comparacion > 0)
                    {
                        inicio = medio + 1;
                    }
                    else
                    {
                        fin = medio - 1;
                    }
                }

                Console.WriteLine("El autor no está en la lista.");
            }


            // 3. LIBRO MÁS RECIENTE Y MÁS ANTIGUO

            static void BuscarLibrosExtremos(List<Libro> libros)
            {
                if (libros.Count == 0)
                {
                    Console.WriteLine("No hay libros.");
                    return;
                }

                Libro masAntiguo = libros[0];
                Libro masReciente = libros[0];

                foreach (var libro in libros)
                {
                    if (libro.Año < masAntiguo.Año)
                        masAntiguo = libro;

                    if (libro.Año > masReciente.Año)
                        masReciente = libro;
                }


                Console.WriteLine($"Libro más antiguo: {masAntiguo.Titulo} ({masAntiguo.Año})");
                Console.WriteLine($"Libro más reciente: {masReciente.Titulo} ({masReciente.Año})");

                // 4. COINCIDENCIAS EN DESCRIPCIONES
            }

            static void BuscarCoincidenciasDescripcion(List<Libro> libros)
            {
                Console.Write("Palabra clave: ");
                string palabra = Console.ReadLine()!.ToLower();

                bool encontrado = false;

                foreach (var libro in libros)
                {
                    if (libro.Descripcion.ToLower().Contains(palabra))
                    {
                        Console.WriteLine($"Coincidencia en: {libro.Titulo} → {libro.Descripcion}");
                        encontrado = true;
                    }
                }

                if (!encontrado)
                    Console.WriteLine("No hubo coincidencias.");
            }
        }
    }
}
