using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext context) : base(context) { }

    public List<Membership> GetCurrent()
    {
        var now = DateTime.Now;
        return _context.Memberships.AsNoTracking()
            .Include(m => m.Member).Include(m => m.Plan)
            .Where(m => m.EndDate > now).OrderBy(m => m.StartDate).ToList();
    }

    public DateTime? LatestEnd(int memberId)
    {
        return _context.Memberships.Where(m => m.MemberId == memberId)
            .Max(m => (DateTime?)m.EndDate);
    }
}
