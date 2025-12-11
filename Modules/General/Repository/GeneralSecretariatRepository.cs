using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class GeneralSecretariatRepository
{
    private readonly AppDbContext _context;

    public GeneralSecretariatRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(GeneralSecretariatEntity entity)
    {
        await _context.GeneralSecretariats.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<GeneralSecretariatEntity>> GetAllAsync()
    {
        return await _context.GeneralSecretariats.ToListAsync();
    }

    public async Task<GeneralSecretariatEntity?> GetByIdAsync(Guid id)
    {
        return await _context.GeneralSecretariats.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, GeneralSecretariatEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.GeneralSecretariats.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.GeneralSecretariats.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
