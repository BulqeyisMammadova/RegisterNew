using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Business.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace StudentsRegisterSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UniversitiesController(IUniversityService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams p)
    {
        var list = await _service.GetAllAsync(p);
        return Ok(list);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var university = await _service.GetByIdAsync(id);
        if (university == null) return NotFound();
        return Ok(university);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(UniversityCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Ok(created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UniversityCreateDto dto)
    {
        var success = await _service.UpdateAsync(id, dto);

        if (success == false) return NotFound();

        return Ok(dto);
    }
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);

        if (success == false) return NotFound();
        return Ok();

    }
}
