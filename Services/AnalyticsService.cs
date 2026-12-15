using GymManagement.Data;
using GymManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services;

public interface IAnalyticsService
{
    Task<DashboardViewModel> GetDashboardAsync();
}

public class AnalyticsService : IAnalyticsService
{
    private readonly GymDbContext _context;

    public AnalyticsService(GymDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var now = DateTime.Now;
        return new DashboardViewModel
        {
            Members = await _context.Members.CountAsync(),
            ActiveMembers = await _context.Members.CountAsync(member =>
                member.Memberships.Any(m => m.StartDate <= now && m.EndDate > now)),
            Trainers = await _context.Trainers.CountAsync(),
            ActivePlans = await _context.Plans.CountAsync(p => p.IsActive),
            Upcoming = await _context.Sessions.CountAsync(s => s.StartDate > now),
            Ongoing = await _context.Sessions.CountAsync(s => s.StartDate <= now && now < s.EndDate),
            Completed = await _context.Sessions.CountAsync(s => s.EndDate <= now)
        };
    }
}
