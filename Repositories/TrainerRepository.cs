using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _context;

    public TrainerRepository(GymDbContext context)
    {
        _context = context;
    }

    public List<Trainer> GetAll()
    {
        return _context.Trainers.AsNoTracking().OrderBy(x => x.Name).ToList();
    }

    public Trainer? GetById(int id)
    {
        return _context.Trainers
            .Include(x => x.Sessions)
            .FirstOrDefault(x => x.Id == id);
    }

    public bool ContactExists(string email, string phone, int exceptId)
    {
        return _context.Trainers.Any(x => x.Id != exceptId &&
            (x.Email.ToLower() == email.ToLower() || x.Phone == phone));
    }

    public void Add(Trainer trainer) => _context.Trainers.Add(trainer);
    public void Delete(Trainer trainer) => _context.Trainers.Remove(trainer);
    public void SaveChanges() => _context.SaveChanges();
}
