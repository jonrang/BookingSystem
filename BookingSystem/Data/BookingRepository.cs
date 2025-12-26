using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingSystem.Core.Models;

namespace BookingSystem.Core.Data
{
    public class BookingRepository : IBookingRepository
    {
        private readonly BookingDbContext _context;

        public BookingRepository(BookingDbContext context)
        {
            _context = context;
        }
        public void Add(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public IEnumerable<Booking> GetBookingsForRoom(string roomId)
        {
            return _context.Bookings
                .Where(b  => b.RoomId == roomId)
                .ToList();
        }
    }
}
