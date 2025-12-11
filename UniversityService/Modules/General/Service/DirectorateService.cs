using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class DirectorateService
{
    private readonly DirectorateRepository _directorateRepository;
    private readonly GeneralSecretariatRepository _generalSecretariatRepository;

    public DirectorateService(DirectorateRepository directorateRepository, GeneralSecretariatRepository generalSecretariatRepository)
    {
        _directorateRepository = directorateRepository;
        _generalSecretariatRepository = generalSecretariatRepository;
    }

    public async Task AddAsync(string name, Guid generalSecretariatId)
    {
        var parent = await _generalSecretariatRepository.GetByIdAsync(generalSecretariatId);
        if (parent == null)
        {
            throw new Exception("General Secretariat not found");
        }

        var entity = new DirectorateEntity
        {
            Id = Guid.NewGuid(),
            Name = name,
            GeneralSecretariatId = generalSecretariatId
        };
        await _directorateRepository.AddAsync(entity);
    }

    public async Task<List<DirectorateEntity>> GetAllAsync()
    {
        return await _directorateRepository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateDirectorateDto dto)
    {
        var entity = new DirectorateEntity { Name = dto.Name };
        await _directorateRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _directorateRepository.DeleteAsync(id);
    }
}
