using BookingApi.Data;
using BookingApi.DTOs.Booking;
using BookingApi.Models;
using BookingApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly BookingDbContext _context;
    private readonly BookingService _bookingService;

    public BookingsController(BookingDbContext context, BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetBookings()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomId = b.RoomId,
                RoomName = b.Room != null ? b.Room.Name : string.Empty,
                CustomerName = b.CustomerName,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingResponseDto>> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking is null)
            return NotFound();

        var response = new BookingResponseDto
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            RoomName = booking.Room?.Name ?? string.Empty,
            CustomerName = booking.CustomerName,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedAt = booking.CreatedAt
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponseDto>> CreateBooking(CreateBookingDto dto)
    {
        if (dto.StartTime >= dto.EndTime)
            return BadRequest("StartTime must be earlier than EndTime.");

        var roomExists = await _bookingService.RoomExistsAsync(dto.RoomId);
        if (!roomExists)
            return NotFound("Room not found.");

        var hasConflict = await _bookingService.HasConflictAsync(dto.RoomId, dto.StartTime, dto.EndTime);
        if (hasConflict)
            return Conflict("The room is already booked during that time.");

        var booking = new Booking
        {
            RoomId = dto.RoomId,
            CustomerName = dto.CustomerName,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var room = await _context.Rooms.FindAsync(dto.RoomId);

        var response = new BookingResponseDto
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            RoomName = room?.Name ?? string.Empty,
            CustomerName = booking.CustomerName,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedAt = booking.CreatedAt
        };

        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);

        if (booking is null)
            return NotFound();

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}