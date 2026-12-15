using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IMemberRepository
{
    List<Member> GetAll();
    Member? GetById(int id);
    bool ContactExists(string email, string phone, int exceptId);
    void Add(Member member);
    void Delete(Member member);
    void SaveChanges();
}
