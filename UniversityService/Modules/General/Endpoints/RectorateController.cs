using Microsoft.AspNetCore.Mvc;
using UniversityService.Common;
using UniversityService.Modules.General.DTOs;
using UniversityService.Modules.General.Model;
using UniversityService.Modules.General.Service;

namespace UniversityService.Modules.General.Endpoints;

[ApiController]
[Route("api/[controller]")]
public class RectorateController : ControllerBase
{
    private readonly RectorateService _service;

    public RectorateController(RectorateService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ApiResponse<object>> Create(string name)
    {
        await _service.AddAsync(name);
        return ApiResponse<object>.Succeed(null);
    }

    [HttpGet]
    public async Task<ApiResponse<List<RectorateEntity>>> GetAll()
    {
        var result = await _service.GetAllAsync();
        return ApiResponse<List<RectorateEntity>>.Succeed(result);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> Update(Guid id, [FromBody] UpdateRectorateDto dto)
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
