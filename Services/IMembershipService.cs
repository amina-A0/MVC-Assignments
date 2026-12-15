using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services;

public interface IMembershipService
{
    List<MembershipViewModel> GetAll();
    SelectList Members();
    SelectList Plans();
    string? Create(CreateMembershipViewModel model);
    bool Cancel(int id);
}
