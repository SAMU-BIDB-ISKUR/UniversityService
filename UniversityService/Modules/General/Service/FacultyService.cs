using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class FacultyService
{
    private readonly FacultyRepository _facultyRepository;
    private readonly RectorateRepository _rectorateRepository;

    public FacultyService(FacultyRepository facultyRepository, RectorateRepository rectorateRepository)
    {
        _facultyRepository = facultyRepository;
        _rectorateRepository = rectorateRepository;
    }

    public async Task AddAsync(string name, Guid rectorateId)
    {
        var rectorate = await _rectorateRepository.GetByIdAsync(rectorateId);
        if (rectorate == null)
        {
            throw new Exception("Rectorate not found");
        }

        var entity = new FacultyEntity
        {
            Id = Guid.NewGuid(),
            Name = name,
            RectorateId = rectorateId
        };
        await _facultyRepository.AddAsync(entity);
    }

    public async Task<List<FacultyEntity>> GetAllAsync()
    {
        return await _facultyRepository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateFacultyDto dto)
    {
        var entity = new FacultyEntity { Name = dto.Name };
        await _facultyRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _facultyRepository.DeleteAsync(id);
    }
}
