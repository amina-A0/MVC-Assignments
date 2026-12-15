namespace GymManagement.ViewModels;

public class DashboardViewModel
{
    public int Members { get; set; }
    public int ActiveMembers { get; set; }
    public int Trainers { get; set; }
    public int ActivePlans { get; set; }
    public int Upcoming { get; set; }
    public int Ongoing { get; set; }
    public int Completed { get; set; }
    public int Total => Upcoming + Ongoing + Completed;
    public int Coverage => Members == 0 ? 0 : (int)Math.Round(100.0 * ActiveMembers / Members);
}
