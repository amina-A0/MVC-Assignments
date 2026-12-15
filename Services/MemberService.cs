using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public List<MemberViewModel> GetAll()
    {
        return _mapper.Map<List<MemberViewModel>>(_repository.GetAll());
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        var member = _repository.GetById(id);
        if (member == null) return null;

        var details = _mapper.Map<MemberDetailsViewModel>(member);
        var subscription = member.Memberships.OrderByDescending(x => x.EndDate).FirstOrDefault();
        if (subscription != null)
        {
            details.PlanName = subscription.Plan.Name;
            details.MembershipStatus = subscription.Status;
            details.MembershipStartDate = subscription.StartDate.ToString("dd MMM yyyy");
            details.MembershipEndDate = subscription.EndDate.ToString("dd MMM yyyy");
        }
        details.DeleteWarning = DeleteWarning(member);
        return details;
    }

    public UpdateMemberViewModel? GetForEdit(int id)
    {
        return _mapper.Map<UpdateMemberViewModel>(_repository.GetById(id));
    }

    public bool Create(CreateMemberViewModel model)
    {
        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, 0)) return false;

        var member = _mapper.Map<Member>(model);
        _repository.Add(member);
        _repository.SaveChanges();
        return true;
    }

    public bool? Update(int id, UpdateMemberViewModel model)
    {
        var member = _repository.GetById(id);
        if (member == null) return null;

        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, id)) return false;

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;
        _repository.SaveChanges();
        return true;
    }

    private static string? DeleteWarning(Member member)
    {
        if (member.Memberships.Any(x => x.IsActive))
            return "This member has an active membership. End it before deleting the member.";
        return null;
    }

    public bool? Delete(int id)
    {
        var member = _repository.GetById(id);
        if (member == null) return null;
        if (DeleteWarning(member) != null) return false;

        _repository.Delete(member);
        _repository.SaveChanges();
        return true;
    }
}
