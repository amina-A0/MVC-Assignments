using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _context;

    public PlanRepository(GymDbContext context)
    {
        _context = context;
    }

    public List<Plan> GetAll()
    {
        return _context.Plans.AsNoTracking()
            .OrderBy(p => p.DurationDays).ToList();
    }

    public Plan? Find(int id)
    {
        return _context.Plans.Find(id);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}
