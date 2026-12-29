namespace BarberFlow.Api.DTOs.Barbers;

public class BarberResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public bool Active { get; set; }
}