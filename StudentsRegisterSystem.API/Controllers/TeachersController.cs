using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Business.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace StudentsRegisterSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TeachersController(ITeacherService _service) : ControllerBase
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
        var teacher = await _service.GetByIdAsync(id);

        if (teacher == null) return NotFound();
        return Ok(teacher);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(TeacherCreateDto dto)
    {
        if (dto.Phones == null) return NotFound();

        var created = await _service.CreateAsync(dto);

        if (created == null) return NotFound();
        return Ok(created);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, TeacherCreateDto dto)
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

    [HttpPost("{id}/phones")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> AddPhone(int id, [FromBody] string number)
    {
        var success = await _service.AddPhoneAsync(id, number);

        if (success == false) return NotFound();
        return Ok();
    }

    [HttpPost("{teacherId}/subjects/{subjectId}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> AssignSubject(int teacherId, int subjectId)
    {
        var success = await _service.AssignSubjectAsync(teacherId, subjectId);

        if (success == false) return NotFound();


        return Ok();

    }

    [HttpGet("{teacherId}/subjects")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetSubjects(int teacherId, [FromQuery] PaginationParams p)
    {
        var subjects = await _service.GetSubjectsAsync(teacherId, p);
        return Ok(subjects);
    }



   
  




    [HttpPost("{teacherId}/students/{studentId}")]

    public async Task<IActionResult> AssignStudent(int teacherId, int studentId)
    {
        var success = await _service.AssignStudentAsync(teacherId, studentId);

        if (success == false) return NotFound();

        return Ok();

    }

    [HttpGet("{teacherId}/students")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetStudents(int teacherId, [FromQuery] PaginationParams p)
    {
        var students = await _service.GetStudentsAsync(teacherId,p);
        return Ok(students);
    }

    
   
}