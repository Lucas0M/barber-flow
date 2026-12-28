using BarberFlow.Api.Entities.Enums;

namespace BarberFlow.Api.Entities;

public class Appointment
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime StartDateTime { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public Guid BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    public Guid ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;

    public void Cancel()
    {
        if (Status != AppointmentStatus.Scheduled) throw new InvalidOperationException($"Cannot cancel an appointment with status {Status}.");

        Status = AppointmentStatus.Canceled;
    }

    public void Complete()
    {
        if (Status != AppointmentStatus.Scheduled) throw new InvalidOperationException($"Cannot complete an appointment with status {Status}.");

        Status = AppointmentStatus.Completed;
    }
}