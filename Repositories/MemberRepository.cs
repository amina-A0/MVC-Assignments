using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(GymDbContext context) : base(context) { }

    public override List<Member> GetAll()
    {
        return _context.Members.AsNoTracking().OrderBy(x => x.Name).ToList();
    }

    public override Member? GetById(int id)
    {
        return _context.Members
            .Include(x => x.Memberships).ThenInclude(x => x.Plan)
            .FirstOrDefault(x => x.Id == id);
    }

    public bool ContactExists(string email, string phone, int exceptId)
    {
        return _context.Members.Any(x => x.Id != exceptId &&
            (x.Email.ToLower() == email.ToLower() || x.Phone == phone));
    }
}
