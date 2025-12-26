using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BookingSystem.Core.Data;
using BookingSystem.Core.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace BookingSystem.Tests
{
    public class ApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
            db.Bookings.RemoveRange(db.Bookings);
            db.SaveChanges();

        }
        [Fact]
        public async Task CreateBooking_Then_GetBookings_ShouldReturnOne()
        {
            // Arrange
            var request = new
            {
                roomId = "A",
                start = "2025-01-01T10:00:00",
                end = "2025-01-01T11:00:00"
            };

            // Act: Create booking
            var createResponse = await _client.PostAsJsonAsync("/api/booking", request);
            createResponse.EnsureSuccessStatusCode();

            // Act: Get bookings
            var bookings = await _client.GetFromJsonAsync<List<Booking>>("/api/booking/A");

            // Assert
            Assert.Single(bookings);
        }

        [Fact]
        public async Task CreateBooking_Then_CreateOverlappingBooking_ShouldReturnBadRequest()
        {
            // Arrange
            var booking1 = new
            {
                roomId = "A",
                start = "2025-01-01T10:00:00",
                end = "2025-01-01T13:00:00"
            };

            var booking2 = new
            {
                roomId = "A",
                start = "2025-01-01T12:30:00",
                end = "2025-01-01T13:30:00"
            };

            // Act 1: Create first booking
            var response1 = await _client.PostAsJsonAsync("/api/booking", booking1);
            response1.EnsureSuccessStatusCode();

            // Act 2: Try to create overlapping booking
            var response2 = await _client.PostAsJsonAsync("/api/booking", booking2);

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response2.StatusCode);

            var message = await response2.Content.ReadAsStringAsync();
            Assert.Contains("overlap", message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task GetBookings_ShouldReturnEmptyList_WhenNoBookingsExist()
        {
            var bookings = await _client.GetFromJsonAsync<List<Booking>>("/api/booking/A");

            Assert.Empty(bookings);
        }

        [Fact]
        public async Task GetBookings_ShouldReturnAllBookingsForRoom()
        {
            var b1 = new { roomId = "A", start = "2025-01-01T10:00:00", end = "2025-01-01T11:00:00" };
            var b2 = new { roomId = "A", start = "2025-01-01T12:00:00", end = "2025-01-01T13:00:00" };

            await _client.PostAsJsonAsync("/api/booking", b1);
            await _client.PostAsJsonAsync("/api/booking", b2);

            var bookings = await _client.GetFromJsonAsync<List<Booking>>("/api/booking/A");

            Assert.Equal(2, bookings.Count);
        }

        [Theory]
        [InlineData("2025-01-01T10:00:00", "2025-01-01T11:00:00", false)]
        [InlineData("2025-01-01T10:30:00", "2025-01-01T11:30:00", false)]
        [InlineData("2025-01-01T09:00:00", "2025-01-01T10:00:00", true)]
        public async Task CheckAvailability_ShouldReturnExpectedResult(string start, string end, bool expected)
        {
            // Arrange
            var booking = new
            {
                roomId = "A",
                start = "2025-01-01T10:00:00",
                end = "2025-01-01T11:00:00"
            };

            await _client.PostAsJsonAsync("/api/booking", booking);

            // Act
            var json = await _client.GetFromJsonAsync<JsonElement>($"/api/booking/availability?roomId=A&start={start}&end={end}");

            bool available = json.GetProperty("available").GetBoolean();

            Console.WriteLine($"CASE: {start} - {end}, expected={expected}, actual={available}");



            // Assert
            Assert.Equal(expected, available);
        }

        [Fact]
        public async Task BookingsInDifferentRooms_ShouldNotConflict()
        {
            var b1 = new { roomId = "A", start = "2025-01-01T10:00:00", end = "2025-01-01T11:00:00" };
            var b2 = new { roomId = "B", start = "2025-01-01T10:00:00", end = "2025-01-01T11:00:00" };

            var r1 = await _client.PostAsJsonAsync("/api/booking", b1);
            var r2 = await _client.PostAsJsonAsync("/api/booking", b2);

            r1.EnsureSuccessStatusCode();
            r2.EnsureSuccessStatusCode();
        }
        [Fact]
        public async Task CreateBooking_ShouldReturnBadRequest_WhenStartIsAfterEnd()
        {
            var invalid = new
            {
                roomId = "A",
                start = "2025-01-01T12:00:00",
                end = "2025-01-01T10:00:00"
            };

            var response = await _client.PostAsJsonAsync("/api/booking", invalid);

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }
        [Fact]
        public async Task CreateBooking_ShouldReturnOkWithMessage()
        {
            var booking = new
            {
                roomId = "A",
                start = "2025-01-01T10:00:00",
                end = "2025-01-01T11:00:00"
            };

            var response = await _client.PostAsJsonAsync("/api/booking", booking);
            response.EnsureSuccessStatusCode();

            var message = await response.Content.ReadAsStringAsync();
            Assert.Contains("OK", message);
        }

    }
}