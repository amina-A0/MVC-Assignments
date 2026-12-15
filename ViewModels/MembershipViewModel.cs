using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels;

public class CreateMembershipViewModel
{
    [Display(Name = "Member"), Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    public int MemberId { get; set; }

    [Display(Name = "Plan"), Range(1, int.MaxValue, ErrorMessage = "Choose a plan.")]
    public int PlanId { get; set; }

    [Display(Name = "Start date"), DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }
}

public class MembershipViewModel
{
    public int Id { get; set; }
    public string MemberName { get; set; } = "";
    public string PlanName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status => StartDate > DateTime.Now ? "Upcoming" : "Active";
    public int DaysLeft => (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays);
}
