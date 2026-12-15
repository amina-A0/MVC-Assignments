using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IMemberRepository : IGenericRepository<Member>
{
    bool ContactExists(string email, string phone, int exceptId);
}
