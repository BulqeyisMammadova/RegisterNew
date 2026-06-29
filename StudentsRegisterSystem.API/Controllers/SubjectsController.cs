using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Services.Abstarctions;

namespace StudentsRegisterSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SubjectsController(ISubjectService _service) : ControllerBase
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
        var subject = await _service.GetByIdAsync(id);

        if (subject == null) return NotFound();

        return Ok(subject);

    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(SubjectCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Ok(created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, SubjectCreateDto dto)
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

    [HttpGet("{subjectId}/teachers")]
    public async Task<IActionResult> GetTeachers(int subjectId)
    {
        var teachers = await _service.GetTeachersAsync(subjectId);
        return Ok(teachers);
    }
}