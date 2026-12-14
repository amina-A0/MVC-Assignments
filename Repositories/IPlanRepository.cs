using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IPlanRepository
{
    List<Plan> GetAll();
    Plan? Find(int id);
    void SaveChanges();
}
