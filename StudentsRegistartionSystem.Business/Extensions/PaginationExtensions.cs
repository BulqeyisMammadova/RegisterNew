using Microsoft.EntityFrameworkCore;
using StudentsRegisterSystem.Business.DTOs;

namespace StudentsRegisterSystem.Business.Extensions;

public static class PaginationExtensions
{
    public static async Task<List<T>> ToPagedAsync<T>(
        this IQueryable<T> query, PaginationParams p)
    {
        return await query
            .Skip((p.PageNumber - 1) * p.PageSize)
            .Take(p.PageSize)
            .ToListAsync();
    }
}