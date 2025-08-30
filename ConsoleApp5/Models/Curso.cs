using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System;

namespace ConsoleApp5.Models
{
    [Table("Curso13")]
    public class Curso
    {
        public int Id { get; set; }
        public string NombreCurso { get; set; }
        public string Descripcion { get; set; }
        public int DuracionHoras { get; set; }
        public DateTime FechaInicio { get; set; }
        public double Costo { get; set; }
        public string Profesor { get; set; }
        public bool Activo { get; set; }

        public Curso() { }

        public Curso(string nombre, string descripcion, int duracion, DateTime fecha, double costo, string profesor, bool activo)
        {
            NombreCurso = nombre;
            Descripcion = descripcion;
            DuracionHoras = duracion;
            FechaInicio = fecha;
            Costo = costo;
            Profesor = profesor;
            Activo = activo;
        }

        public void Imprimir()
        {
            Console.WriteLine($"🆔 ID: {Id}");
            Console.WriteLine($"📘 Nombre: {NombreCurso}");
            Console.WriteLine($"📝 Descripción: {Descripcion}");
            Console.WriteLine($"⏱️ Duración: {DuracionHoras} horas");
            Console.WriteLine($"📅 Inicio: {FechaInicio:dd/MM/yyyy}");
            Console.WriteLine($"💰 Costo: ${Costo}");
            Console.WriteLine($"👨‍🏫 Profesor: {Profesor}");
            Console.WriteLine($"🔄 Activo: {(Activo ? "Sí" : "No")}");
        }
    }
}
