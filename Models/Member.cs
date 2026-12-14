namespace GymManagement.Models;

public class Member : GymUser
{
    public string? Photo { get; set; }
    public List<Membership> Memberships { get; set; } = new();
}
