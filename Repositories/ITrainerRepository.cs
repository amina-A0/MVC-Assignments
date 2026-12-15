using GymManagement.Models;

namespace GymManagement.Repositories;

public interface ITrainerRepository : IGenericRepository<Trainer>
{
    bool ContactExists(string email, string phone, int exceptId);
}
