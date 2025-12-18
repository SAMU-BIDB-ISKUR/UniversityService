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
    public class DirectorateTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private DirectorateController CreateController(AppDbContext context)
        {
            var dirRepo = new DirectorateRepository(context);
            var gsRepo = new GeneralSecretariatRepository(context);
            var service = new DirectorateService(dirRepo, gsRepo);
            return new DirectorateController(service);
        }

        [Fact]
        public async Task Create_ShouldAddDirectorate_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var gs = new GeneralSecretariatEntity { Name = "Main Secretariat" };
            context.GeneralSecretariats.Add(gs);
            await context.SaveChangesAsync();

            // Act
            await controller.Create("IT Directorate", gs.Id);

            // Assert
            var directorate = await context.Directorates.FirstOrDefaultAsync(d => d.Name == "IT Directorate");
            Assert.NotNull(directorate);
            Assert.Equal(gs.Id, directorate.GeneralSecretariatId);
        }

        [Fact]
        public async Task Create_ShouldThrowException_WhenGeneralSecretariatNotFound()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Create("IT Directorate", Guid.NewGuid()));
            Assert.Equal("General Secretariat not found", exception.Message);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfDirectorates()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var gs = new GeneralSecretariatEntity { Name = "Main Secretariat" };
            context.GeneralSecretariats.Add(gs);

            context.Directorates.Add(new DirectorateEntity { Name = "D1", GeneralSecretariatId = gs.Id });
            context.Directorates.Add(new DirectorateEntity { Name = "D2", GeneralSecretariatId = gs.Id });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyDirectorateName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var gs = new GeneralSecretariatEntity { Name = "Main Secretariat" };
            context.GeneralSecretariats.Add(gs);

            var directorate = new DirectorateEntity { Name = "Old Name", GeneralSecretariatId = gs.Id };
            context.Directorates.Add(directorate);
            await context.SaveChangesAsync();

            var updateDto = new UpdateDirectorateDto("New Name");

            // Act
            await controller.Update(directorate.Id, updateDto);

            // Assert
            var updatedDirectorate = await context.Directorates.FindAsync(directorate.Id);
            Assert.NotNull(updatedDirectorate);
            Assert.Equal("New Name", updatedDirectorate.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveDirectorate()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var gs = new GeneralSecretariatEntity { Name = "Main Secretariat" };
            context.GeneralSecretariats.Add(gs);

            var directorate = new DirectorateEntity { Name = "To Delete", GeneralSecretariatId = gs.Id };
            context.Directorates.Add(directorate);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(directorate.Id);

            // Assert
            var deletedDirectorate = await context.Directorates.FindAsync(directorate.Id);
            Assert.Null(deletedDirectorate);
        }
    }
}
