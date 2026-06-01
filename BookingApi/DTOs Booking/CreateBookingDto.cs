using System.ComponentModel.DataAnnotations;

namespace BookingApi.DTOs.Booking;

public class CreateBookingDto
{
    [Required]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }
}