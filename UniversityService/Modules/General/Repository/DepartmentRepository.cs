using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class DepartmentRepository
{
    private readonly AppDbContext _context;

    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DepartmentEntity entity)
    {
        await _context.Departments.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DepartmentEntity>> GetAllAsync()
    {
        return await _context.Departments.ToListAsync();
    }

    public async Task<DepartmentEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Departments.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, DepartmentEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.Departments.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Departments.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
