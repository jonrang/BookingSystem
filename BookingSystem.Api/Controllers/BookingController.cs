using BookingSystem.Api.Models;
using BookingSystem.Core.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _service;

        public BookingController(BookingService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingRequest request)
        {
            if (request.Start >= request.End)
                return BadRequest("Start must be before end");

            var result = _service.CreateBooking(request.RoomId, request.Start, request.End);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("{roomId}")]
        public IActionResult GetBookings(string roomId)
        {
            var bookings = _service.GetBookings(roomId);
            return Ok(bookings);
        }

        [HttpGet("availability")]
        public IActionResult CheckAvailability(string roomId, DateTime start, DateTime end)
        {
            var available = _service.IsAvailable(roomId, start, end);
            return Ok(new { available });
        }

    }
}
