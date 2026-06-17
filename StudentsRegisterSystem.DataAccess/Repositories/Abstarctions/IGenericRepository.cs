using StudentsRegisterSystem.Core.Entities.Common;

namespace StudentsRegisterSystem.DataAccess.Repositories.Abstarctions;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    IQueryable<T> Query();
}
