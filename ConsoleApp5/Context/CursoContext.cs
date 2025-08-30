using ConsoleApp5.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5.Context
{
    public class GeneralContext : DbContext
    {

      
            
        public DbSet<Models.Curso> Curso13 => Set<Models.Curso>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("Server=PC21_LAB1\\SQLEXPRESS;Database=Curso13;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
