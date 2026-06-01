using BookingApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingApi.Services;

public class BookingService
{
    private readonly BookingDbContext _context;

    public BookingService(BookingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> RoomExistsAsync(int roomId)
    {
        return await _context.Rooms.AnyAsync(r => r.Id == roomId);
    }

    public async Task<bool> HasConflictAsync(int roomId, DateTime startTime, DateTime endTime)
    {
        return await _context.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            startTime < b.EndTime &&
            endTime > b.StartTime);
    }
}