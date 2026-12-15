using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext context) : base(context) { }

    public override List<Plan> GetAll()
    {
        return _context.Plans.AsNoTracking()
            .OrderBy(p => p.DurationDays).ToList();
    }
}
