// Copyright Information
// ==================================
// AutoLot - AutoLot.Models - CarDriver.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Models.Entities;

[Serializable]
[Table("InventoryToDrivers", Schema = "dbo")]
[EntityTypeConfiguration(typeof(CarDriverConfiguration))]
public class CarDriver : BaseEntity
{
    public int DriverId { get; set; }


    [Column("InventoryId")]
    public int CarId { get; set; }

    [XmlIgnore]
    [ForeignKey(nameof(CarId))]
    [InverseProperty(nameof(Car.CarDrivers))]
    public Car CarNavigation { get; set; }

    [XmlIgnore]
    [ForeignKey(nameof(DriverId))]
    [InverseProperty(nameof(Driver.CarDrivers))]
    public Driver DriverNavigation { get; set; }
}