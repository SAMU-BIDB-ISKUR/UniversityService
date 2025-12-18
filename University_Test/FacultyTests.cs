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
    public class FacultyTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private FacultyController CreateController(AppDbContext context)
        {
            var facultyRepo = new FacultyRepository(context);
            var rectorateRepo = new RectorateRepository(context);
            var service = new FacultyService(facultyRepo, rectorateRepo);
            return new FacultyController(service);
        }

        [Fact]
        public async Task Create_ShouldAddFaculty_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);
            await context.SaveChangesAsync();

            // Act
            await controller.Create("Engineering Faculty", rectorate.Id);

            // Assert
            var faculty = await context.Faculties.FirstOrDefaultAsync(f => f.Name == "Engineering Faculty");
            Assert.NotNull(faculty);
            Assert.Equal(rectorate.Id, faculty.RectorateId);
        }

        [Fact]
        public async Task Create_ShouldThrowException_WhenRectorateNotFound()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Create("Engineering Faculty", Guid.NewGuid()));
            Assert.Equal("Rectorate not found", exception.Message);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfFaculties()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);
            
            context.Faculties.Add(new FacultyEntity { Name = "F1", RectorateId = rectorate.Id });
            context.Faculties.Add(new FacultyEntity { Name = "F2", RectorateId = rectorate.Id });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyFacultyName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);

            var faculty = new FacultyEntity { Name = "Old Name", RectorateId = rectorate.Id };
            context.Faculties.Add(faculty);
            await context.SaveChangesAsync();

            var updateDto = new UpdateFacultyDto("New Name");

            // Act
            await controller.Update(faculty.Id, updateDto);

            // Assert
            var updatedFaculty = await context.Faculties.FindAsync(faculty.Id);
            Assert.NotNull(updatedFaculty);
            Assert.Equal("New Name", updatedFaculty.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveFaculty()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var rectorate = new RectorateEntity { Name = "Main Rectorate" };
            context.Rectorates.Add(rectorate);

            var faculty = new FacultyEntity { Name = "To Delete", RectorateId = rectorate.Id };
            context.Faculties.Add(faculty);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(faculty.Id);

            // Assert
            var deletedFaculty = await context.Faculties.FindAsync(faculty.Id);
            Assert.Null(deletedFaculty);
        }
    }
}
