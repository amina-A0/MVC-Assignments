using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly GymDbContext _context;

    public GenericRepository(GymDbContext context)
    {
        _context = context;
    }

    public virtual List<T> GetAll() => _context.Set<T>().AsNoTracking().ToList();
    public virtual T? GetById(int id) => _context.Set<T>().Find(id);
    public void Add(T entity) => _context.Set<T>().Add(entity);
    public void Update(T entity) => _context.Set<T>().Update(entity);
    public void Delete(T entity) => _context.Set<T>().Remove(entity);
    public void SaveChanges() => _context.SaveChanges();
}
