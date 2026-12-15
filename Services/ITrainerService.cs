using GymManagement.ViewModels;

namespace GymManagement.Services;

public interface ITrainerService
{
    List<TrainerViewModel> GetAll();
    TrainerDetailsViewModel? GetTrainerDetails(int id);
    UpdateTrainerViewModel? GetForEdit(int id);
    bool Create(CreateTrainerViewModel model);
    bool? Update(int id, UpdateTrainerViewModel model);
    bool? Delete(int id);
}
