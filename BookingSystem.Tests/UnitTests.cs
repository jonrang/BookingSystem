using BookingSystem.Core.Data;
using BookingSystem.Core.Models;

namespace BookingSystem.Tests
{
    public class UnitTests
    {
        [Fact]
        public void CreateBooking()
        {
            // Arrange
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            repo.Add(new Booking
            {
                RoomId = "A",
                Start = DateTime.Parse("2025-01-01 10:00"),
                End = DateTime.Parse("2025-01-01 11:00")
            });

            // Act
            var result = service.CreateBooking(
                "A",
                DateTime.Parse("2025-01-01 10:30"),
                DateTime.Parse("2025-01-01 11:30")
            );

            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void IsAvailableOverlap()
        {
            // Arrange
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            repo.Add(new Booking
            {
                RoomId = "A",
                Start = DateTime.Parse("2025-01-01 10:00"),
                End = DateTime.Parse("2025-01-01 11:00")
            });

            // Act
            var available = service.IsAvailable(
                "A",
                DateTime.Parse("2025-01-01 10:30"),
                DateTime.Parse("2025-01-01 11:30")
            );

            // Assert
            Assert.False(available);
        }

        [Fact]
        public void IsAvailableNoOverlap()
        {
            // Arrange
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            repo.Add(new Booking
            {
                RoomId = "A",
                Start = DateTime.Parse("2025-01-01 10:00"),
                End = DateTime.Parse("2025-01-01 11:00")
            });

            // Act
            var available = service.IsAvailable(
                "A",
                DateTime.Parse("2025-01-01 11:00"),
                DateTime.Parse("2025-01-01 12:00")
            );

            // Assert
            Assert.True(available);
        }

        [Fact]
        public void GetBookings()
        {
            // Arrange
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            repo.Add(new Booking { RoomId = "A", Start = DateTime.Now, End = DateTime.Now.AddHours(1) });
            repo.Add(new Booking { RoomId = "A", Start = DateTime.Now.AddHours(2), End = DateTime.Now.AddHours(3) });
            repo.Add(new Booking { RoomId = "B", Start = DateTime.Now, End = DateTime.Now.AddHours(1) });

            // Act
            var bookings = service.GetBookings("A");

            // Assert
            Assert.Equal(2, bookings.Count());
        }

        [Fact]
        public void CreateBooking_ShouldAllowSameTimeInDifferentRooms()
        {
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            service.CreateBooking(
                "A",
                DateTime.Parse("2025-01-01 10:00"),
                DateTime.Parse("2025-01-01 11:00")
            );

            var result = service.CreateBooking(
                "B",
                DateTime.Parse("2025-01-01 10:00"),
                DateTime.Parse("2025-01-01 11:00")
            );

            Assert.True(result.Success);
        }
        [Fact]
        public void GetBookings_ShouldReturnOnlyBookingsForSpecifiedRoom()
        {
            var repo = new InMemoryBookingRepository();
            var service = new BookingService(repo);

            repo.Add(new Booking { RoomId = "A", Start = DateTime.Now, End = DateTime.Now.AddHours(1) });
            repo.Add(new Booking { RoomId = "B", Start = DateTime.Now, End = DateTime.Now.AddHours(1) });

            var bookings = service.GetBookings("A");

            Assert.Single(bookings);
        }

    }
}
