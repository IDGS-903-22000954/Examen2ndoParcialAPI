using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen2ndParcial.Models;

namespace Examen2ndParcial.Data
{
    public class Examen2ndParcialContext : DbContext
    {
        public Examen2ndParcialContext (DbContextOptions<Examen2ndParcialContext> options)
            : base(options)
        {
        }

        public DbSet<Participante> Participante { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Participante>().ToTable("Participante");
        }


    }
}
