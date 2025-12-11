using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class DirectorateRepository
{
    private readonly AppDbContext _context;

    public DirectorateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DirectorateEntity entity)
    {
        await _context.Directorates.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DirectorateEntity>> GetAllAsync()
    {
        return await _context.Directorates.ToListAsync();
    }
    
    public async Task<DirectorateEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Directorates.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, DirectorateEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.Directorates.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Directorates.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
