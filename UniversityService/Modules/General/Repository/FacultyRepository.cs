using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class FacultyRepository
{
    private readonly AppDbContext _context;

    public FacultyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(FacultyEntity entity)
    {
        await _context.Faculties.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<FacultyEntity>> GetAllAsync()
    {
        return await _context.Faculties.ToListAsync();
    }
    
    public async Task<FacultyEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Faculties.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, FacultyEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.Faculties.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Faculties.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
