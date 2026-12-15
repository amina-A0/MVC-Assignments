using GymManagement.Models;

namespace GymManagement.Repositories;

public interface ISessionRepository : IGenericRepository<Session>
{
    List<Session> GetAllWithTrainer();
    Session? GetWithTrainer(int id);
    bool Overlaps(int trainerId, DateTime start, DateTime end, int exceptId);
}
