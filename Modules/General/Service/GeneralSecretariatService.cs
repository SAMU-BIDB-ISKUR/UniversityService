using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class GeneralSecretariatService
{
    private readonly GeneralSecretariatRepository _generalSecretariatRepository;
    private readonly RectorateRepository _rectorateRepository;

    public GeneralSecretariatService(GeneralSecretariatRepository generalSecretariatRepository, RectorateRepository rectorateRepository)
    {
        _generalSecretariatRepository = generalSecretariatRepository;
        _rectorateRepository = rectorateRepository;
    }

    public async Task AddAsync(string name, Guid rectorateId)
    {
        var rectorate = await _rectorateRepository.GetByIdAsync(rectorateId);
        if (rectorate == null)
        {
            throw new Exception("Rectorate not found");
        }

        var entity = new GeneralSecretariatEntity
        {
            Id = Guid.NewGuid(),
            Name = name,
            RectorateId = rectorateId
        };
        await _generalSecretariatRepository.AddAsync(entity);
    }

    public async Task<List<GeneralSecretariatEntity>> GetAllAsync()
    {
        return await _generalSecretariatRepository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateGeneralSecretariatDto dto)
    {
        var entity = new GeneralSecretariatEntity { Name = dto.Name };
        await _generalSecretariatRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _generalSecretariatRepository.DeleteAsync(id);
    }
}
