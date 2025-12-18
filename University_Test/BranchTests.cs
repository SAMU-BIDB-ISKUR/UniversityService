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
    public class BranchTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private BranchController CreateController(AppDbContext context)
        {
            var branchRepo = new BranchRepository(context);
            var dirRepo = new DirectorateRepository(context);
            var service = new BranchService(branchRepo, dirRepo);
            return new BranchController(service);
        }

        [Fact]
        public async Task Create_ShouldAddBranch_WhenValidRequest()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var directorate = new DirectorateEntity { Name = "IT Directorate" };
            context.Directorates.Add(directorate);
            await context.SaveChangesAsync();

            // Act
            await controller.Create("Help Desk", directorate.Id);

            // Assert
            var branch = await context.Branches.FirstOrDefaultAsync(b => b.Name == "Help Desk");
            Assert.NotNull(branch);
            Assert.Equal(directorate.Id, branch.DirectorateId);
        }

        [Fact]
        public async Task Create_ShouldThrowException_WhenDirectorateNotFound()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => controller.Create("Help Desk", Guid.NewGuid()));
            Assert.Equal("Directorate not found", exception.Message);
        }

        [Fact]
        public async Task GetAll_ShouldReturnListOfBranches()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var directorate = new DirectorateEntity { Name = "IT Directorate" };
            context.Directorates.Add(directorate);

            context.Branches.Add(new BranchEntity { Name = "B1", DirectorateId = directorate.Id });
            context.Branches.Add(new BranchEntity { Name = "B2", DirectorateId = directorate.Id });
            await context.SaveChangesAsync();

            // Act
            var response = await controller.GetAll();

            // Assert
            Assert.NotNull(response.Data);
            Assert.Equal(2, response.Data.Count);
        }

        [Fact]
        public async Task Update_ShouldModifyBranchName()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var directorate = new DirectorateEntity { Name = "IT Directorate" };
            context.Directorates.Add(directorate);

            var branch = new BranchEntity { Name = "Old Name", DirectorateId = directorate.Id };
            context.Branches.Add(branch);
            await context.SaveChangesAsync();

            var updateDto = new UpdateBranchDto("New Name");

            // Act
            await controller.Update(branch.Id, updateDto);

            // Assert
            var updatedBranch = await context.Branches.FindAsync(branch.Id);
            Assert.NotNull(updatedBranch);
            Assert.Equal("New Name", updatedBranch.Name);
        }

        [Fact]
        public async Task Delete_ShouldRemoveBranch()
        {
            // Arrange
            using var context = CreateDbContext();
            var controller = CreateController(context);

            var directorate = new DirectorateEntity { Name = "IT Directorate" };
            context.Directorates.Add(directorate);

            var branch = new BranchEntity { Name = "To Delete", DirectorateId = directorate.Id };
            context.Branches.Add(branch);
            await context.SaveChangesAsync();

            // Act
            await controller.Delete(branch.Id);

            // Assert
            var deletedBranch = await context.Branches.FindAsync(branch.Id);
            Assert.Null(deletedBranch);
        }
    }
}
