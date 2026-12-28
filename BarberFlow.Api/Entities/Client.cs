namespace BarberFlow.Api.Entities;

public class Client
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Phone { get; set; }
    
    public ICollection<Appointment> Appointments { get; } = [];
}