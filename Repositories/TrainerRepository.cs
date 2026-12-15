using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
{
    public TrainerRepository(GymDbContext context) : base(context) { }

    public override List<Trainer> GetAll()
    {
        return _context.Trainers.AsNoTracking().OrderBy(x => x.Name).ToList();
    }

    public override Trainer? GetById(int id)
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
}
