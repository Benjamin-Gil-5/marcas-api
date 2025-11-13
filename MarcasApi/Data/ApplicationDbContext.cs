using MarcasApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MarcasApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MarcaAuto> MarcasAutos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Data Seed
            modelBuilder.Entity<MarcaAuto>().HasData(
                new MarcaAuto
                {
                    Id = 1,
                    Nombre = "Toyota",
                    PaisOrigen = "Japón",
                    AñoFundacion = 1937,
                    Activa = true
                },
                new MarcaAuto
                {
                    Id = 2,
                    Nombre = "Ford",
                    PaisOrigen = "Estados Unidos",
                    AñoFundacion = 1903,
                    Activa = true
                },
                new MarcaAuto
                {
                    Id = 3,
                    Nombre = "Volkswagen",
                    PaisOrigen = "Alemania",
                    AñoFundacion = 1937,
                    Activa = true
                }
            );
        }
    }
}
