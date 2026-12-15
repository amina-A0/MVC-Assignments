using AutoMapper;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _repository;
    private readonly IMapper _mapper;

    public PlanService(IPlanRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<PlanViewModel> GetAll()
    {
        return _mapper.Map<List<PlanViewModel>>(_repository.GetAll());
    }

    public UpdatePlanViewModel? GetForEdit(int id)
    {
        var plan = _repository.GetById(id);
        if (plan == null || !plan.IsActive) return null;
        return _mapper.Map<UpdatePlanViewModel>(plan);
    }

    public bool? UpdatePlan(int id, UpdatePlanViewModel model)
    {
        var plan = _repository.GetById(id);
        if (plan == null) return null;
        if (!plan.IsActive) return false;

        plan.Description = model.Description.Trim();
        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.UpdatedAt = DateTime.Now;
        _repository.SaveChanges();
        return true;
    }

    public bool? ToggleStatus(int id)
    {
        var plan = _repository.GetById(id);
        if (plan == null) return null;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;
        _repository.SaveChanges();
        return plan.IsActive;
    }
}
