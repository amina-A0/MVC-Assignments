using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IMembershipRepository : IGenericRepository<Membership>
{
    List<Membership> GetCurrent();
    DateTime? LatestEnd(int memberId);
}
