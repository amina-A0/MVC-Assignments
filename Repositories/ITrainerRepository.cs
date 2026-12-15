using GymManagement.Models;

namespace GymManagement.Repositories;

public interface ITrainerRepository
{
    List<Trainer> GetAll();
    Trainer? GetById(int id);
    bool ContactExists(string email, string phone, int exceptId);
    void Add(Trainer trainer);
    void Delete(Trainer trainer);
    void SaveChanges();
}
