using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymManagement.ViewModels;

public class UpdatePlanViewModel
{
    [BindNever]
    public string PlanName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a description.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Duration")]
    [Range(1, 365, ErrorMessage = "Enter a duration from 1 to 365 days.")]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Enter a price from 0.01 to 99,999,999.99 EGP.")]
    public decimal Price { get; set; }
}
