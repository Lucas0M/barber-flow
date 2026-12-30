using System.ComponentModel.DataAnnotations;

namespace BarberFlow.Api.DTOs.Barbers;

public class UpdateBarberRequest
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }
}