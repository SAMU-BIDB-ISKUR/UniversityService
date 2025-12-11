using Microsoft.EntityFrameworkCore;
using UniversityService.Modules.General.Model;
using MongoDB.EntityFrameworkCore.Extensions;

namespace UniversityService.Config;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<RectorateEntity> Rectorates { get; set; }
    public DbSet<GeneralSecretariatEntity> GeneralSecretariats { get; set; }
    public DbSet<DirectorateEntity> Directorates { get; set; }
    public DbSet<BranchEntity> Branches { get; set; }
    public DbSet<FacultyEntity> Faculties { get; set; }
    public DbSet<DepartmentEntity> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RectorateEntity>().ToCollection("Rectorates");
        modelBuilder.Entity<GeneralSecretariatEntity>().ToCollection("GeneralSecretariats");
        modelBuilder.Entity<DirectorateEntity>().ToCollection("Directorates");
        modelBuilder.Entity<BranchEntity>().ToCollection("Branches");
        modelBuilder.Entity<FacultyEntity>().ToCollection("Faculties");
        modelBuilder.Entity<DepartmentEntity>().ToCollection("Departments");
    }
}
