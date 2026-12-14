// Copyright Information
// ==================================
// AutoLot - AutoLot.Models - DriverConfiguration.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Models.Entities.Configuration;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.Property(e => e.TimeStamp).IsRowVersion().HasConversion<byte[]>();
        builder.ComplexProperty(d => d.PersonInformation).IsRequired();
        builder.Property(d => d.PersonInformation.FirstName).HasColumnName(nameof(Person.FirstName))
            .HasColumnType("nvarchar(50)");
        builder.Property(d => d.PersonInformation.LastName).HasColumnName(nameof(Person.LastName))
            .HasColumnType("nvarchar(50)");
        builder.Property(d => d.PersonInformation.FullName).HasColumnName(nameof(Person.FullName))
            .HasComputedColumnSql("[LastName] + ', ' + [FirstName]");
        builder.ToTable(b => b.IsTemporal(t =>
        {
            t.HasPeriodStart(e => e.ValidFrom);
            t.HasPeriodEnd(e => e.ValidTo);
            t.UseHistoryTable("DriversAudit", "dbo");
        }));
    }
}