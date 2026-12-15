using GymManagement.ViewModels;

namespace GymManagement.Services;

public interface IMemberService
{
    List<MemberViewModel> GetAll();
    MemberDetailsViewModel? GetMemberDetails(int id);
    UpdateMemberViewModel? GetForEdit(int id);
    Task<string?> CreateAsync(CreateMemberViewModel model, CancellationToken ct);
    Task<string?> UpdateAsync(int id, UpdateMemberViewModel model, CancellationToken ct);
    bool? Delete(int id);
}
