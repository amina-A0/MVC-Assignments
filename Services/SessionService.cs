using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessions;
    private readonly IGenericRepository<Trainer> _trainers;
    private readonly IMapper _mapper;

    public SessionService(ISessionRepository sessions, IGenericRepository<Trainer> trainers, IMapper mapper)
    {
        _sessions = sessions;
        _trainers = trainers;
        _mapper = mapper;
    }

    public SelectList Trainers() => new SelectList(_trainers.GetAll().OrderBy(t => t.Name), "Id", "Name");

    // Recalculate on each request. The status is never stored in SQL Server.
    private static string Status(Session session)
    {
        var now = DateTime.Now;
        if (now < session.StartDate) return "Upcoming";
        if (now < session.EndDate) return "Ongoing";
        return "Completed";
    }

    private SessionViewModel ToViewModel(Session session)
    {
        var model = _mapper.Map<SessionViewModel>(session);
        model.Status = Status(session);
        return model;
    }

    public List<SessionViewModel> GetAll()
    {
        return _sessions.GetAllWithTrainer().Select(ToViewModel).ToList();
    }

    public SessionViewModel? Details(int id)
    {
        var session = _sessions.GetWithTrainer(id);
        return session == null ? null : ToViewModel(session);
    }

    // A null result means the form passed all the business rules.
    private string? Validate(SessionForm model, int exceptId)
    {
        if (model.StartDate <= DateTime.Now) return "Choose a start time in the future.";
        if (model.EndDate <= model.StartDate) return "End time must be after start time.";
        if (model.Capacity < 1 || model.Capacity > 25) return "Capacity must be from 1 to 25.";
        if (_trainers.GetById(model.TrainerId) == null) return "Choose an existing trainer.";
        if (_sessions.Overlaps(model.TrainerId, model.StartDate, model.EndDate, exceptId))
            return "This trainer already has a session at that time.";
        return null;
    }

    public string? Create(SessionForm model)
    {
        var error = Validate(model, 0);
        if (error != null) return error;

        var session = _mapper.Map<Session>(model);
        session.CreatedAt = DateTime.Now;
        _sessions.Add(session);
        _sessions.SaveChanges();
        return null;
    }

    public string? Edit(int id, SessionForm model)
    {
        var session = _sessions.GetById(id);
        if (session == null) return "Session not found.";
        if (Status(session) != "Upcoming") return "Only upcoming sessions can be edited.";
        var error = Validate(model, id);
        if (error != null) return error;

        _mapper.Map(model, session);
        session.UpdatedAt = DateTime.Now;
        _sessions.SaveChanges();
        return null;
    }

    public string? Delete(int id)
    {
        var session = _sessions.GetById(id);
        if (session == null) return "Session not found.";
        if (Status(session) == "Ongoing") return "An ongoing session cannot be deleted.";

        _sessions.Delete(session);
        _sessions.SaveChanges();
        return null;
    }
}
