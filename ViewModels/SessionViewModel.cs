using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels;

public class SessionForm
{
    [Required, StringLength(250)]
    public string Description { get; set; } = "";

    [Display(Name = "Trainer"), Range(1, int.MaxValue, ErrorMessage = "Choose a trainer.")]
    public int TrainerId { get; set; }

    [Range(1, 25)]
    public int Capacity { get; set; } = 10;

    [Display(Name = "Start date and time")]
    public DateTime StartDate { get; set; }

    [Display(Name = "End date and time")]
    public DateTime EndDate { get; set; }
}

public class SessionViewModel : SessionForm
{
    public int Id { get; set; }
    public string TrainerName { get; set; } = "";
    public string Status { get; set; } = "";
    public bool CanEdit => Status == "Upcoming";
    public bool CanDelete => Status != "Ongoing";
}
