// Copyright Information
// ==================================
// AutoLot - AutoLot.Models - Radio.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Models.Entities;

[Serializable]
[Table("Radios", Schema = "dbo")]
[EntityTypeConfiguration(typeof(RadioConfiguration))]
public class Radio : BaseEntity
{
    public bool HasTweeters { get; set; }
    public bool HasSubWoofers { get; set; }

    [Required]
    [MaxLength(50)]
    public string RadioId { get; set; }

    [Column("InventoryId")]
    public int CarId { get; set; }

    [XmlIgnore]
    [ForeignKey(nameof(CarId))]
    [InverseProperty(nameof(Car.RadioNavigation))]
    public Car CarNavigation { get; set; }
}