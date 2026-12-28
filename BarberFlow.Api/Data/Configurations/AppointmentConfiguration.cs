using BarberFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberFlow.Api.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartDateTime).IsRequired();

        builder.Property(x => x.Status).IsRequired();

        builder.HasIndex(x => new
        {
            x.BarberId,
            x.StartDateTime
        });

        builder.HasOne(x => x.Barber)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.BarberId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Client)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Service)
            .WithMany(x => x.Appointments)
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}