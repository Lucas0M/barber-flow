using BarberFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberFlow.Api.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services", table =>
        {
            table.HasCheckConstraint("CK_Services_Price", """ "Price" > 0""");
            table.HasCheckConstraint("CK_Services_DurationInMinutes", """ "DurationInMinutes" > 0""");
        });

        builder.HasKey(x=> x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

        builder.Property(x => x.Price).IsRequired().HasPrecision(10, 2);

        builder.Property(x => x.DurationInMinutes).IsRequired();
        
        builder.Property(x => x.Active).IsRequired();
    }
}