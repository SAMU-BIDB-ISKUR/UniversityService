using Microsoft.AspNetCore.Mvc;
using UniversityService.Common;
using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Service;

namespace UniversityService.Modules.General.Endpoints;

[ApiController]
[Route("api/[controller]")]
public class BranchController : ControllerBase
{
    private readonly BranchService _service;

    public BranchController(BranchService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ApiResponse<object>> Create(string name, Guid directorateId)
    {
        await _service.AddAsync(name, directorateId);
        return ApiResponse<object>.Succeed(null);
    }

    [HttpGet]
    public async Task<ApiResponse<List<BranchEntity>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return ApiResponse<List<BranchEntity>>.Succeed(result);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> Update(Guid id, [FromBody] UpdateBranchDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return ApiResponse<object>.Succeed(null);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse<object>> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return ApiResponse<object>.Succeed(null);
    }
}
