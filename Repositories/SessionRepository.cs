using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class SessionRepository : GenericRepository<Session>, ISessionRepository
{
    public SessionRepository(GymDbContext context) : base(context) { }

    public List<Session> GetAllWithTrainer()
    {
        return _context.Sessions.AsNoTracking().Include(s => s.Trainer)
            .OrderByDescending(s => s.StartDate).ToList();
    }

    public Session? GetWithTrainer(int id)
    {
        return _context.Sessions.AsNoTracking().Include(s => s.Trainer)
            .FirstOrDefault(s => s.Id == id);
    }

    public bool Overlaps(int trainerId, DateTime start, DateTime end, int exceptId)
    {
        // Back-to-back classes are allowed. Skip the current row during an edit.
        return _context.Sessions.Any(s => s.Id != exceptId && s.TrainerId == trainerId
            && start < s.EndDate && end > s.StartDate);
    }
}
