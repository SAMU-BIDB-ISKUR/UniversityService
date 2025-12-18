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
    public class RectorateTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private RectorateController CreateController(AppDbContext context)
        {
            var repo = new RectorateRepository(context);
            var service = new RectorateService(repo);
            return new RectorateController(service);
        }

        [Fact]
        public async Task Create_ShouldAddRectorate_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act
            await controller.Create("Main Rectorate");

            // Assert
            var rectorate = await context.Rectorates.FirstOrDefaultAsync(r => r.Name == "Main Rectorate");
            Assert.NotNull(rectorate);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfRectorates()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            context.Rectorates.Add(new RectorateEntity { Name = "R1" });
            context.Rectorates.Add(new RectorateEntity { Name = "R2" });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyRectorateName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Old Name" };
            context.Rectorates.Add(rectorate);
            await context.SaveChangesAsync();

            var updateDto = new UpdateRectorateDto("New Name");

            // Act
            await controller.Update(rectorate.Id, updateDto);

            // Assert
            var updatedRectorate = await context.Rectorates.FindAsync(rectorate.Id);
            Assert.NotNull(updatedRectorate);
            Assert.Equal("New Name", updatedRectorate.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveRectorate()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "To Delete" };
            context.Rectorates.Add(rectorate);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(rectorate.Id);

            // Assert
            var deletedRectorate = await context.Rectorates.FindAsync(rectorate.Id);
            Assert.Null(deletedRectorate);
        }
    }
}
