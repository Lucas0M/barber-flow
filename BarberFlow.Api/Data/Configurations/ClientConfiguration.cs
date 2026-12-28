using BarberFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberFlow.Api.Data.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(x=> x.Id);

        builder.Property(x => x.Name).IsRequired().HasMaxLength(150);

        builder.Property(x => x.Phone).IsRequired().HasMaxLength(20);

        builder.HasIndex(x => x.Phone);
    }
}