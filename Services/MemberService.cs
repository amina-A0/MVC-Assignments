using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repository;
    private readonly IMapper _mapper;

    private readonly IAttachmentService _photos;

    public MemberService(IMemberRepository repository, IMapper mapper, IAttachmentService photos)
    {
        _repository = repository;
        _mapper = mapper;
        _photos = photos;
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
            details.MembershipStatus = subscription.StartDate > DateTime.Now ? "Upcoming" : subscription.Status;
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

    public async Task<string?> CreateAsync(CreateMemberViewModel model, CancellationToken ct)
    {
        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, 0)) return "Email or phone is already in use.";
        var member = _mapper.Map<Member>(model);
        _repository.Add(member);
        return await SaveWithPhoto(member, model.PhotoFile, ct);
    }

    public async Task<string?> UpdateAsync(int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        var member = _repository.GetById(id);
        if (member == null) return "Member not found.";
        model.Email = model.Email.Trim();
        if (_repository.ContactExists(model.Email, model.Phone, id)) return "Email or phone is already in use.";

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;
        return await SaveWithPhoto(member, model.PhotoFile, ct);
    }

    private async Task<string?> SaveWithPhoto(Member member, IFormFile? file, CancellationToken ct)
    {
        var previous = member.Photo;
        if (file != null)
        {
            using var stream = file.OpenReadStream();
            var name = await _photos.UploadAsync(stream, file.FileName, "members", ct);
            if (name == null) return "Select a valid PNG or JPEG photo up to 5 MB.";
            member.Photo = name;
        }

        try
        {
            _repository.SaveChanges();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            if (file != null) _photos.Delete(member.Photo, "members");
            return "Could not save the member. Check the contact details and try again.";
        }
        if (file != null && previous != null) _photos.Delete(previous, "members");
        return null;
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
        _photos.Delete(member.Photo, "members");
        return true;
    }
}
