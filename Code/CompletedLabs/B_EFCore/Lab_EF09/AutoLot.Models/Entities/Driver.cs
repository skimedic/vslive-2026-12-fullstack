// Copyright Information
// ==================================
// AutoLot - AutoLot.Models - Driver.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Models.Entities;

[Serializable]
[Table("Drivers", Schema = "dbo")]
[EntityTypeConfiguration(typeof(DriverConfiguration))]
public class Driver : BaseEntity
{
    public Person PersonInformation { get; set; } = new();

    [XmlIgnore]
    [InverseProperty(nameof(Car.Drivers))]
    public ICollection<Car> Cars { get; set; } = new List<Car>();

    [XmlIgnore]
    [InverseProperty(nameof(CarDriver.DriverNavigation))]
    public ICollection<CarDriver> CarDrivers { get; set; } = new List<CarDriver>();
}