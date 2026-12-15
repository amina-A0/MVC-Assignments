using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services;

public interface ISessionService
{
    List<SessionViewModel> GetAll();
    SessionViewModel? Details(int id);
    SelectList Trainers();
    string? Create(SessionForm model);
    string? Edit(int id, SessionForm model);
    string? Delete(int id);
}
