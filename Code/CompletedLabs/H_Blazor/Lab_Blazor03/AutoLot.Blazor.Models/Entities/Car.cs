// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor.Models - Car.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Models.Entities;

[ValidatableType]
public class Car : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Color { get; set; }

    public string Price { get; set; }

    [DisplayName("Is Drivable")]
    public bool IsDrivable { get; set; } = true;

    [Display(Name = "Date Built")]
    public DateTime? DateBuilt { get; set; }
    public string Display { get; set; }

    [Required]
    [MaxLength(50)]
    [DisplayName("Pet Name")]
    public string PetName { get; set; }

    [Required]
    [DisplayName("Make")]
    [MustBeGreaterThanZero]
    public int MakeId { get; set; }

    public Make MakeNavigation { get; set; }
    public string MakeName => MakeNavigation?.Name ?? "Unknown";

    public override string ToString() => $"{PetName ?? "**No Name**"} is a {Color} {MakeNavigation?.Name} with ID {Id}.";
}
