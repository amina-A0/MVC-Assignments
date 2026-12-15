using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    List<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    void SaveChanges();
}
