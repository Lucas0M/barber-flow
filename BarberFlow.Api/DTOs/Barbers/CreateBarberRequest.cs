using System.ComponentModel.DataAnnotations;

namespace BarberFlow.Api.DTOs.Barbers;

public class CreateBarberRequest
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }
}