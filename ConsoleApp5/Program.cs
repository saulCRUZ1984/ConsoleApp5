// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ConsolaCursos
{
    internal class Program
    {
        static List<Curso> cursos = new List<Curso>();
        static int siguienteId = 1;
        static string archivo = "cursos.txt";

        static void Main(string[] args)
        {
            CargarCursos();
            Menu();
        }

        static void CargarCursos()
        {
            if (!File.Exists(archivo)) return;

            var lineas = File.ReadAllLines(archivo);
            foreach (var linea in lineas)
            {
                var partes = linea.Split('|');
                if (partes.Length == 6)
                {
                    cursos.Add(new Curso
                    {
                        Id = siguienteId++,
                        Nombre = partes[0],
                        Descripcion = partes[1],
                        Creditos = int.Parse(partes[2]),
                        Semestre = int.Parse(partes[3]),
                        Carrera = partes[4],
                        Activo = partes[5] == "1"
                    });
                }
            }
        }

        static void GuardarCursos()
        {
            var lineas = cursos.Select(c =>
                $"{c.Nombre}|{c.Descripcion}|{c.Creditos}|{c.Semestre}|{c.Carrera}|{(c.Activo ? "1" : "0")}"
            );
            File.WriteAllLines(archivo, lineas);
        }

        static void Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("GESTIÓN DE CURSOS");
                Console.WriteLine("1.- Ingresar nuevo curso");
                Console.WriteLine("2.- Eliminar curso");
                Console.WriteLine("3.- Listar cursos");
                Console.WriteLine("4.- Salir");
                Console.Write("Ingrese una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": IngresarCurso(); break;
                    case "2": EliminarCurso(); break;
                    case "3": ListarCursos(); break;
                    case "4": GuardarCursos(); return;
                    default:
                        Console.WriteLine(" Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void IngresarCurso()
        {
            Console.Clear();
            Console.WriteLine("📥 INGRESO DE CURSO");

            Console.Write("Nombre del curso: ");
            string nombre = Console.ReadLine();

            Console.Write("Descripción: ");
            string descripcion = Console.ReadLine();

            Console.Write("Créditos: ");
            if (!int.TryParse(Console.ReadLine(), out int creditos))
            {
                Console.WriteLine(" Créditos inválidos.");
                Console.ReadKey();
                return;
            }

            Console.Write("Semestre: ");
            if (!int.TryParse(Console.ReadLine(), out int semestre))
            {
                Console.WriteLine(" Semestre inválido.");
                Console.ReadKey();
                return;
            }

            Console.Write("Carrera: ");
            string carrera = Console.ReadLine();

            Console.Write("¿Está activo? (s/n): ");
            bool activo = Console.ReadLine().ToLower() == "s";

            var curso = new Curso
            {
                Id = siguienteId++,
                Nombre = nombre,
                Descripcion = descripcion,
                Creditos = creditos,
                Semestre = semestre,
                Carrera = carrera,
                Activo = activo
            };

            cursos.Add(curso);
            GuardarCursos();

            Console.WriteLine("\n Curso ingresado correctamente.");
            Console.ReadKey();
        }

        static void EliminarCurso()
        {
            Console.Clear();
            Console.WriteLine(" ELIMINAR CURSO");

            Console.Write("Ingrese el ID del curso a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine(" ID inválido.");
                Console.ReadKey();
                return;
            }

            var cursoEliminar = cursos.FirstOrDefault(c => c.Id == id);

            if (cursoEliminar != null)
            {
                cursos.Remove(cursoEliminar);
                GuardarCursos();
                Console.WriteLine(" Curso eliminado correctamente.");
            }
            else
            {
                Console.WriteLine($" El curso con ID {id} no existe.");
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }

        static void ListarCursos()
        {
            Console.Clear();
            Console.WriteLine(" LISTADO DE CURSOS");

            if (cursos.Count == 0)
            {
                Console.WriteLine(" No hay cursos registrados.");
            }
            else
            {
                int id = 1;
                foreach (var curso in cursos)
                {
                    Console.WriteLine($" ID: {id++}");
                    Console.WriteLine($" Nombre: {curso.Nombre}");
                    Console.WriteLine($" Descripción: {curso.Descripcion}");
                    Console.WriteLine($" Créditos: {curso.Creditos}");
                    Console.WriteLine($" Semestre: {curso.Semestre}");
                    Console.WriteLine($" Carrera: {curso.Carrera}");
                    Console.WriteLine($" Activo: {(curso.Activo ? "Sí" : "No")}");
                    Console.WriteLine("-----------------------------");
                }
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }

    class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Creditos { get; set; }
        public int Semestre { get; set; }
        public string Carrera { get; set; }
        public bool Activo { get; set; }
    }
}




