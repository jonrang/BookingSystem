using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingSystem.Core.Models;

namespace BookingSystem.Core.Data
{
    public class InMemoryBookingRepository : IBookingRepository
    {
        private readonly List<Booking> _bookings = new();

        public void Add(Booking booking)
        {
            _bookings.Add(booking);
        }

        public IEnumerable<Booking> GetBookingsForRoom(string roomId)
        {
            return _bookings.Where(b => b.RoomId == roomId);
        }

    }
}
