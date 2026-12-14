namespace GymManagement.Models;

public class Trainer : GymUser
{
    public DateTime HireDate { get; set; }
    public Specialties Specialties { get; set; }
    public List<Session> Sessions { get; set; } = new();
}
