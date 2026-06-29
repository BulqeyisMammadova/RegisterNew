using StudentsRegisterSystem.Business.DTOs;
using StudentsRegisterSystem.Business.Extensions;
using StudentsRegisterSystem.Business.Services.Abstarctions;
using StudentsRegisterSystem.Core.Entities;
using StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

namespace StudentsRegisterSystem.Business.Services.Implementations;

public class UniversityService(IUnitOfWork unitOfWork) : IUniversityService
{
    public async Task<UniversityDto> CreateAsync(UniversityCreateDto dto)
    {
        var university = new University
        {
            Name = dto.Name
        };
        await unitOfWork.Universities.AddAsync(university);
        await unitOfWork.SaveChangesAsync();
        return new UniversityDto
        {
            Id = university.Id,
            Name = university.Name
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var university = await unitOfWork.Universities.GetByIdAsync(id);
        if (university == null) return false;
        unitOfWork.Universities.Delete(university);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<List<UniversityDto>> GetAllAsync(PaginationParams p)
    {
        var allUniversity = await unitOfWork.Universities.Query()
        .OrderBy(u => u.Id)
        .Select(u => new UniversityDto { Id = u.Id, Name = u.Name })
        .ToPagedAsync(p);
        return allUniversity;
    }
    

    public async Task<UniversityDto?> GetByIdAsync(int id)
    {
        var university = await unitOfWork.Universities.GetByIdAsync(id);
        if (university == null) return null;

        return new UniversityDto
        {
            Id = university.Id,
            Name = university.Name
        };
    }

    public async Task<bool> UpdateAsync(int id, UniversityCreateDto dto)
    {
        var university = await unitOfWork.Universities.GetByIdAsync(id);
        if (university == null) return false;
        university.Name = dto.Name;
        unitOfWork.Universities.Update(university);
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}