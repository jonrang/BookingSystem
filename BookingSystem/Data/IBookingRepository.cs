using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingSystem.Core.Models;

namespace BookingSystem.Core.Data
{
    public interface IBookingRepository
    {
        void Add(Booking booking);
        IEnumerable<Booking> GetBookingsForRoom(string roomId);
    }
}
