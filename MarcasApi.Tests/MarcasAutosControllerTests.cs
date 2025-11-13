using MarcasApi.Controllers;
using MarcasApi.Data;
using MarcasApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MarcasApi.Tests
{
    public class MarcasAutosControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            var context = new ApplicationDbContext(options);

            // Limpia la base si existe de pruebas previas
            context.Database.EnsureDeleted();

            context.MarcasAutos.AddRange(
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

            context.SaveChanges();

            return context;
        }

        [Fact]
        public async Task GetMarcas_ReturnsOkResultWithAllMarcas()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new MarcasAutosController(context);

            // Act
            var actionResult = await controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value);

            Assert.Equal(3, marcas.Count());

            // Validamos algunos datos específicos
            var toyota = marcas.FirstOrDefault(m => m.Nombre == "Toyota");
            Assert.NotNull(toyota);
            Assert.Equal("Japón", toyota.PaisOrigen);
            Assert.True(toyota.Activa);
        }
    }
}
