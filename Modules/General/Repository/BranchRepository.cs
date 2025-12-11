using UniversityService.Config;
using UniversityService.Modules.General.Model;
using Microsoft.EntityFrameworkCore;

namespace UniversityService.Modules.General.Repository;

public class BranchRepository
{
    private readonly AppDbContext _context;

    public BranchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(BranchEntity entity)
    {
        await _context.Branches.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<BranchEntity>> GetAllAsync()
    {
        return await _context.Branches.ToListAsync();
    }

    public async Task<BranchEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Branches.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateAsync(Guid id, BranchEntity entity)
    {
        var existing = await GetByIdAsync(id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            _context.Branches.Update(existing);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Branches.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
