using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Services;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _subscriptions;
    private readonly IGenericRepository<Member> _members;
    private readonly IPlanRepository _plans;

    public MembershipService(IMembershipRepository subscriptions, IGenericRepository<Member> members,
        IPlanRepository plans)
    {
        _subscriptions = subscriptions;
        _members = members;
        _plans = plans;
    }

    public SelectList Members() => new SelectList(_members.GetAll().OrderBy(m => m.Name), "Id", "Name");
    public SelectList Plans() => new SelectList(_plans.GetAll().Where(p => p.IsActive), "Id", "Name");

    public List<MembershipViewModel> GetAll()
    {
        return _subscriptions.GetCurrent().Select(m => new MembershipViewModel
        {
            Id = m.Id, MemberName = m.Member.Name, PlanName = m.Plan.Name,
            StartDate = m.StartDate, EndDate = m.EndDate
        }).ToList();
    }

    public string? Create(CreateMembershipViewModel model)
    {
        if (_members.GetById(model.MemberId) == null) return "Member not found.";
        var plan = _plans.GetById(model.PlanId);
        if (plan == null || !plan.IsActive) return "Select an active plan.";

        var start = model.StartDate?.Date ?? DateTime.Today;
        if (start < DateTime.Today) return "The start date cannot be in the past.";

        // Queue renewals after the last subscription, without shortening a later requested date.
        var latest = _subscriptions.LatestEnd(model.MemberId);
        if (latest > DateTime.Now && latest > start) start = latest.Value;
        if (start > DateTime.MaxValue.AddDays(-plan.DurationDays)) return "Choose an earlier start date.";

        _subscriptions.Add(new Membership
        {
            MemberId = model.MemberId, PlanId = model.PlanId,
            StartDate = start, EndDate = start.AddDays(plan.DurationDays)
        });
        _subscriptions.SaveChanges();
        return null;
    }

    public bool Cancel(int id)
    {
        var item = _subscriptions.GetById(id);
        var now = DateTime.Now;
        if (item == null || item.EndDate <= now) return false;
        if (item.StartDate > now)
            _subscriptions.Delete(item);
        else
        {
            item.EndDate = now;
            item.UpdatedAt = now;
        }
        _subscriptions.SaveChanges();
        return true;
    }
}
