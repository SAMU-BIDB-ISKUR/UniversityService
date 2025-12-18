using Microsoft.EntityFrameworkCore;
using UniversityService.Config;
using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Endpoints;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;
using UniversityService.Modules.General.Service;
using Xunit;

namespace University_Test
{
    public class GeneralSecretariatTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private GeneralSecretariatController CreateController(AppDbContext context)
        {
            var gsRepo = new GeneralSecretariatRepository(context);
            var rectRepo = new RectorateRepository(context);
            var service = new GeneralSecretariatService(gsRepo, rectRepo);
            return new GeneralSecretariatController(service);
        }

        [Fact]
        public async Task Create_ShouldAddGeneralSecretariat_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);
            await context.SaveChangesAsync();

            // Act
            await controller.Create("Main Secretariat", rectorate.Id);

            // Assert
            var gs = await context.GeneralSecretariats.FirstOrDefaultAsync(g => g.Name == "Main Secretariat");
            Assert.NotNull(gs);
            Assert.Equal(rectorate.Id, gs.RectorateId);
        }

        [Fact]
        public async Task Create_ShouldThrowException_WhenRectorateNotFound()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Create("Main Secretariat", Guid.NewGuid()));
            Assert.Equal("Rectorate not found", exception.Message);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfGeneralSecretariats()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);

            context.GeneralSecretariats.Add(new GeneralSecretariatEntity { Name = "GS1", RectorateId = rectorate.Id });
            context.GeneralSecretariats.Add(new GeneralSecretariatEntity { Name = "GS2", RectorateId = rectorate.Id });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyGeneralSecretariatName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);

            var gs = new GeneralSecretariatEntity { Name = "Old Name", RectorateId = rectorate.Id };
            context.GeneralSecretariats.Add(gs);
            await context.SaveChangesAsync();

            var updateDto = new UpdateGeneralSecretariatDto("New Name");

            // Act
            await controller.Update(gs.Id, updateDto);

            // Assert
            var updatedGs = await context.GeneralSecretariats.FindAsync(gs.Id);
            Assert.NotNull(updatedGs);
            Assert.Equal("New Name", updatedGs.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveGeneralSecretariat()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);

            var gs = new GeneralSecretariatEntity { Name = "To Delete", RectorateId = rectorate.Id };
            context.GeneralSecretariats.Add(gs);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(gs.Id);

            // Assert
            var deletedGs = await context.GeneralSecretariats.FindAsync(gs.Id);
            Assert.Null(deletedGs);
        }
    }
}
