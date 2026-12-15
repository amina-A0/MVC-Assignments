using GymManagement.ViewModels;

namespace GymManagement.Services;

public interface IPlanService
{
    List<PlanViewModel> GetAll();
    UpdatePlanViewModel? GetForEdit(int id);
    bool? UpdatePlan(int id, UpdatePlanViewModel model);
    bool? ToggleStatus(int id);
}
