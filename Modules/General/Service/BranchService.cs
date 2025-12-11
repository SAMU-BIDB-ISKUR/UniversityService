using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class BranchService
{
    private readonly BranchRepository _branchRepository;
    private readonly DirectorateRepository _directorateRepository;

    public BranchService(BranchRepository branchRepository, DirectorateRepository directorateRepository)
    {
        _branchRepository = branchRepository;
        _directorateRepository = directorateRepository;
    }

    public async Task AddAsync(string name, Guid directorateId)
    {
        var parent = await _directorateRepository.GetByIdAsync(directorateId);
        if (parent == null)
        {
            throw new Exception("Directorate not found");
        }

        var entity = new BranchEntity
        {
            Id = Guid.NewGuid(),
            Name = name,
            DirectorateId = directorateId
        };
        await _branchRepository.AddAsync(entity);
    }

    public async Task<List<BranchEntity>> GetAllAsync()
    {
        return await _branchRepository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateBranchDto dto)
    {
        var entity = new BranchEntity { Name = dto.Name };
        await _branchRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _branchRepository.DeleteAsync(id);
    }
}
