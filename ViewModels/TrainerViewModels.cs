using System.ComponentModel.DataAnnotations;
using GymManagement.Models;

namespace GymManagement.ViewModels;

public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Gender { get; set; } = "";
    public string Specialties { get; set; } = "";
}

public class TrainerDetailsViewModel : TrainerViewModel
{
    public string Address { get; set; } = "";
    public string DateOfBirth { get; set; } = "";
    public string? DeleteWarning { get; set; }
    public string HireDate { get; set; } = "";
    public int SessionCount { get; set; }
}

public class UpdateTrainerViewModel
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    [Required, Phone, RegularExpression(@"^(010|011|012|015)[0-9]{8}$",
        ErrorMessage = "Enter 11 digits starting with 010, 011, 012 or 015.")]
    public string Phone { get; set; } = "";

    [Required, EnumDataType(typeof(Specialties))]
    [Display(Name = "Specialty")]
    public Specialties? Specialties { get; set; }

    [Range(1, int.MaxValue), Display(Name = "Building number")]
    public int BuildingNumber { get; set; }

    [Required, StringLength(100)]
    [RegularExpression(@"^[A-Za-zء-ي0-9 ]+$", ErrorMessage = "Use letters, numbers and spaces only.")]
    public string Street { get; set; } = "";

    [Required, StringLength(60)]
    [RegularExpression(@"^[A-Za-zء-ي0-9 ]+$", ErrorMessage = "Use letters, numbers and spaces only.")]
    public string City { get; set; } = "";
}

public class CreateTrainerViewModel : UpdateTrainerViewModel
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Required, EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}
