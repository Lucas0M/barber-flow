namespace BarberFlow.Api.Entities;

public class Barber
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public bool Active { get; private set; } = true;

    public ICollection<Appointment> Appointments { get; } = [];

    public ICollection<Service> Services { get; } = [];
    
    public void Activate() => Active = true;
    public void Deactivate() => Active = false;
}