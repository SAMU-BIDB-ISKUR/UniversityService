using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Repository;

namespace UniversityService.Modules.General.Service;

public class DepartmentService
{
    private readonly DepartmentRepository _departmentRepository;
    private readonly FacultyRepository _facultyRepository;

    public DepartmentService(DepartmentRepository departmentRepository, FacultyRepository facultyRepository)
    {
        _departmentRepository = departmentRepository;
        _facultyRepository = facultyRepository;
    }

    public async Task AddAsync(string name, Guid facultyId)
    {
        var faculty = await _facultyRepository.GetByIdAsync(facultyId);
        if (faculty == null)
        {
            throw new Exception("Faculty not found");
        }

        var entity = new DepartmentEntity
        {
            Id = Guid.NewGuid(),
            Name = name,
            FacultyId = facultyId
        };
        await _departmentRepository.AddAsync(entity);
    }

    public async Task<List<DepartmentEntity>> GetAllAsync()
    {
        return await _departmentRepository.GetAllAsync();
    }

    public async Task UpdateAsync(Guid id, UpdateDepartmentDto dto)
    {
        var entity = new DepartmentEntity { Name = dto.Name };
        await _departmentRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _departmentRepository.DeleteAsync(id);
    }
}
