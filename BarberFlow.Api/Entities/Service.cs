namespace BarberFlow.Api.Entities;

public class Service
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int DurationInMinutes { get; set; }
    public bool Active { get; private set; } = true;

    public ICollection<Appointment> Appointments { get; } = [];

    public ICollection<Barber> Barbers { get; } = [];

    public void Activate() => Active = true;
    public void Deactivate() => Active = false;
}