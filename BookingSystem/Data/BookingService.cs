using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingSystem.Core.Models;

namespace BookingSystem.Core.Data
{
    public class BookingService
    {
        private readonly IBookingRepository _repo;

        public BookingService(IBookingRepository repo)
        {
            _repo = repo;
        }

        public (bool Success, string Message) CreateBooking(string roomId, DateTime start, DateTime end)
        {
            bool available = IsAvailable(roomId, start, end);

            if (!available)
            {
                return (false, "Booking overlaps with an existing booking");
            }

            _repo.Add(new Booking
            {
                RoomId = roomId,
                Start = start,
                End = end
            });

            return (true, "OK");
        }

        public bool IsAvailable(string roomId, DateTime start, DateTime end)
        {
            var existing = _repo.GetBookingsForRoom(roomId);

            bool overlaps = existing.Any(b =>
                start < b.End &&
                end > b.Start
            );

            return !overlaps;
        }
        public IEnumerable<Booking> GetBookings(string roomId)
        {
            return _repo.GetBookingsForRoom(roomId);
        }


    }

}
