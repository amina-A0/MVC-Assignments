using GymManagement.ViewModels;

namespace GymManagement.Services;

public interface IMemberService
{
    List<MemberViewModel> GetAll();
    MemberDetailsViewModel? GetMemberDetails(int id);
    UpdateMemberViewModel? GetForEdit(int id);
    bool Create(CreateMemberViewModel model);
    bool? Update(int id, UpdateMemberViewModel model);
    bool? Delete(int id);
}
