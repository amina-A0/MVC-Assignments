using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _context;

    public MemberRepository(GymDbContext context)
    {
        _context = context;
    }

    public List<Member> GetAll()
    {
        return _context.Members.AsNoTracking().OrderBy(x => x.Name).ToList();
    }

    public Member? GetById(int id)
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

    public void Add(Member member) => _context.Members.Add(member);
    public void Delete(Member member) => _context.Members.Remove(member);
    public void SaveChanges() => _context.SaveChanges();
}
