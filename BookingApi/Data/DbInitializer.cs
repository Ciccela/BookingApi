using BookingApi.Models;

namespace BookingApi.Data;

public static class DbInitializer
{
    public static void Seed(BookingDbContext context)
    {
        if (context.Rooms.Any())
        {
            return;
        }

        var rooms = new List<Room>
        {
            new Room { Name = "Alpha Room", Capacity = 8 },
            new Room { Name = "Beta Room", Capacity = 12 },
            new Room { Name = "Gamma Room", Capacity = 20 }
        };

        context.Rooms.AddRange(rooms);
        context.SaveChanges();
    }
}