using BarberFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberFlow.Api.Data;

public class BarberFlowDbContext : DbContext
{
    public BarberFlowDbContext(DbContextOptions<BarberFlowDbContext> dbContextOptions) : base(dbContextOptions)
    {
    }

    public DbSet<Barber> Barbers { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
}