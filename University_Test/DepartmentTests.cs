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
    public class DepartmentTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private DepartmentController CreateController(AppDbContext context)
        {
            var deptRepo = new DepartmentRepository(context);
            var facRepo = new FacultyRepository(context);
            var service = new DepartmentService(deptRepo, facRepo);
            return new DepartmentController(service);
        }

        [Fact]
        public async Task Create_ShouldAddDepartment_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var faculty = new FacultyEntity { Name = "Engineering Faculty" };
            context.Faculties.Add(faculty);
            await context.SaveChangesAsync();

            // Act
            await controller.Create("Computer Engineering", faculty.Id);

            // Assert
            var department = await context.Departments.FirstOrDefaultAsync(d => d.Name == "Computer Engineering");
            Assert.NotNull(department);
            Assert.Equal(faculty.Id, department.FacultyId);
        }

        [Fact]
        public async Task Create_ShouldThrowException_WhenFacultyNotFound()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Create("Computer Engineering", Guid.NewGuid()));
            Assert.Equal("Faculty not found", exception.Message);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfDepartments()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var faculty = new FacultyEntity { Name = "Engineering Faculty" };
            context.Faculties.Add(faculty);

            context.Departments.Add(new DepartmentEntity { Name = "D1", FacultyId = faculty.Id });
            context.Departments.Add(new DepartmentEntity { Name = "D2", FacultyId = faculty.Id });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyDepartmentName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var faculty = new FacultyEntity { Name = "Engineering Faculty" };
            context.Faculties.Add(faculty);

            var department = new DepartmentEntity { Name = "Old Name", FacultyId = faculty.Id };
            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var updateDto = new UpdateDepartmentDto("New Name");

            // Act
            await controller.Update(department.Id, updateDto);

            // Assert
            var updatedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.NotNull(updatedDepartment);
            Assert.Equal("New Name", updatedDepartment.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveDepartment()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var faculty = new FacultyEntity { Name = "Engineering Faculty" };
            context.Faculties.Add(faculty);

            var department = new DepartmentEntity { Name = "To Delete", FacultyId = faculty.Id };
            context.Departments.Add(department);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(department.Id);

            // Assert
            var deletedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.Null(deletedDepartment);
        }
    }
}
