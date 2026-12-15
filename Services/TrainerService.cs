using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _repository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<TrainerViewModel> GetAll()
    {
        return _mapper.Map<List<TrainerViewModel>>(_repository.GetAll());
    }

    public TrainerDetailsViewModel? GetTrainerDetails(int id)
    {
        var trainer = _repository.GetById(id);
        if (trainer == null) return null;

        var details = _mapper.Map<TrainerDetailsViewModel>(trainer);
        details.HireDate = trainer.HireDate.ToString("dd MMM yyyy");
        details.SessionCount = trainer.Sessions.Count;
        details.DeleteWarning = DeleteWarning(trainer);
        return details;
    }

    public UpdateTrainerViewModel? GetForEdit(int id)
    {
        return _mapper.Map<UpdateTrainerViewModel>(_repository.GetById(id));
    }

    public bool Create(CreateTrainerViewModel model)
    {
        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, 0)) return false;

        var trainer = _mapper.Map<Trainer>(model);
        trainer.HireDate = DateTime.Today;
        _repository.Add(trainer);
        _repository.SaveChanges();
        return true;
    }

    public bool? Update(int id, UpdateTrainerViewModel model)
    {
        var trainer = _repository.GetById(id);
        if (trainer == null) return null;

        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, id)) return false;

        _mapper.Map(model, trainer);
        trainer.UpdatedAt = DateTime.Now;
        _repository.SaveChanges();
        return true;
    }

    private static string? DeleteWarning(Trainer trainer)
    {
        if (trainer.Sessions.Any(x => x.StartDate > DateTime.Now))
            return "This trainer has upcoming sessions and cannot be deleted.";
        if (trainer.Sessions.Any())
            return "This trainer has sessions on record. Deletion would remove the session history.";
        return null;
    }

    public bool? Delete(int id)
    {
        var trainer = _repository.GetById(id);
        if (trainer == null) return null;
        if (DeleteWarning(trainer) != null) return false;

        _repository.Delete(trainer);
        _repository.SaveChanges();
        return true;
    }
}
