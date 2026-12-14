// Copyright Information
// ==================================
// AutoLot - AutoLot.Models - Car.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/24
// ==================================

namespace AutoLot.Models.Entities;

[Table("Inventory", Schema = "dbo")]
[Index(nameof(MakeId), Name = "IX_Inventory_MakeId")]
[EntityTypeConfiguration(typeof(CarConfiguration))]
public class Car : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Color { get; set; }

    public string Price { get; set; }

    [DisplayName("Is Drivable")]
    public bool IsDrivable { get; set; } = true;

    public DateTime? DateBuilt { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public string Display { get; private set; }

    [Required]
    [MaxLength(50)]
    [DisplayName("Pet Name")]
    public string PetName { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [DisplayName("Make")]
    public int MakeId { get; set; }

    [ForeignKey(nameof(MakeId))]
    [InverseProperty(nameof(Make.Cars))]
    public Make MakeNavigation { get; set; }

    [InverseProperty(nameof(Radio.CarNavigation))]
    public Radio RadioNavigation { get; set; }

    [InverseProperty(nameof(CarDriver.CarNavigation))]
    public ICollection<CarDriver> CarDrivers { get; set; } = new List<CarDriver>();

    [InverseProperty(nameof(Driver.Cars))]
    public ICollection<Driver> Drivers { get; set; } = new List<Driver>();

    [NotMapped]
    public string MakeName => MakeNavigation?.Name ?? "Unknown";

    // Since the PetName column could be empty, supply
    // the default name of **No Name**.
    public override string ToString() =>
        $"{PetName ?? "**No Name**"} is a {Color} {MakeNavigation?.Name} with ID {Id}.";
}