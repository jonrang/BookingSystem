
using BookingSystem.Core.Data;
using BookingSystem.Core.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Tests
{
    public class IntegrationTests :IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<BookingDbContext> _options;

        public IntegrationTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _options = new DbContextOptionsBuilder<BookingDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new BookingDbContext(_options);
            context.Database.EnsureCreated();
        }

        [Fact]
        public void Should_Save_And_Retrieve_Booking()
        {
            // Arrange
            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);

                repo.Add(new Booking
                {
                    RoomId = "A",
                    Start = DateTime.Parse("2025-01-01 10:00"),
                    End = DateTime.Parse("2025-01-01 11:00")
                });
            }

            // Act
            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var bookings = repo.GetBookingsForRoom("A");

                // Assert
                Assert.Single(bookings);
            }
        }


        [Fact]
        public void BookingService_Should_Create_And_Retrieve_Booking()
        {
            // Arrange
            
            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var service = new BookingService(repo);

                service.CreateBooking(
                    "A",
                    DateTime.Parse("2025-01-01 10:00"),
                    DateTime.Parse("2025-01-01 11:00")
                );
            }

            // Act
            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var service = new BookingService(repo);

                var bookings = service.GetBookings("A");

                // Assert
                Assert.Single(bookings);
            }
        }

        [Fact]
        public void BookingService_Should_Deny_Overlapping_Bookings_With_RealDatabase()
        {
            // Arrange

            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var service = new BookingService(repo);

                // First booking
                service.CreateBooking(
                    "A",
                    DateTime.Parse("2025-01-01 10:00"),
                    DateTime.Parse("2025-01-01 11:00")
                );

                // Act
                var result = service.CreateBooking(
                    "A",
                    DateTime.Parse("2025-01-01 10:30"),
                    DateTime.Parse("2025-01-01 11:30")
                );

                // Assert
                Assert.False(result.Success);
            }
        }

        [Fact]
        public void BookingService_Should_Handle_MultipleRooms_InDatabase()
        {
            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var service = new BookingService(repo);

                service.CreateBooking("A", DateTime.Parse("2025-01-01 10:00"), DateTime.Parse("2025-01-01 11:00"));
                service.CreateBooking("B", DateTime.Parse("2025-01-01 10:00"), DateTime.Parse("2025-01-01 11:00"));
            }

            using (var context = new BookingDbContext(_options))
            {
                var repo = new BookingRepository(context);
                var service = new BookingService(repo);

                var roomA = service.GetBookings("A");
                var roomB = service.GetBookings("B");

                Assert.Single(roomA);
                Assert.Single(roomB);
            }
        }


        public void Dispose()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }
}
