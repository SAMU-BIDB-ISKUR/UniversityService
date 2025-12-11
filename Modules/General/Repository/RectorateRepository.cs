using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class RectorateRepository
{
    private readonly AppDbContext _context;

    public RectorateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RectorateEntity entity)
    {
        await _context.Rectorates.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<RectorateEntity>> GetAllAsync()
    {
        return await _context.Rectorates.ToListAsync();
    }

    public async Task<RectorateEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Rectorates.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, RectorateEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.Rectorates.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Rectorates.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
