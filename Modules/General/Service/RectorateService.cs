using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class RectorateService
{
    private readonly RectorateRepository _repository;

    public RectorateService(RectorateRepository repository)
    {
        _repository = repository;
    }

    public async Task AddAsync(string name)
    {
        var entity = new RectorateEntity
        {
            Id = Guid.NewGuid(),
            Name = name
        };
        await _repository.AddAsync(entity);
    }

    public async Task<List<RectorateEntity>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateRectorateDto dto)
    {
        var entity = new RectorateEntity { Name = dto.Name };
        await _repository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
