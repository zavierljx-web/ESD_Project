using facilityBooking.Data;
using facilityBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace facilityBooking.Controllers
{
    [Route("api/[controller]/{action}")]
    [ApiController]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly BookingDatacs _context;
        public BookingController (BookingDatacs context) {
            _context = context;
        }
        [Authorize(Roles = UserRoles.Admin)]

        [HttpGet]
        public IActionResult GetAll() {
            return Ok(_context.booking);     
        }

        
        [HttpGet ("{BookingID}")]
        public IActionResult GetById(int? BookingID)
        {
            var booking = _context.booking.FirstOrDefault(e => e.BookingID == BookingID);
            if (booking == null)
                return Problem(detail: "Booking with id" + BookingID + "is not found.", statusCode: 404);
            return Ok(booking);
        }


        [HttpGet("{BookedBy}")]
        public IActionResult GetByName(string? BookedBy)
        {
            var booking = _context.booking.FirstOrDefault(e => e.BookedBy == BookedBy);
            if (booking == null)
                return Problem(detail: "Booking with " + BookedBy + "is not found.", statusCode: 404);
            return Ok(booking);
        }

        [HttpPost]
        public IActionResult Post(BookingModel booking)
        {
            _context.booking.Add(booking);
            _context.SaveChanges();

            return CreatedAtAction("Post", new { id = booking.BookingID }, booking);
        }

        [HttpPut]
        public IActionResult Put(int id, BookingModel booking)
        {
            var entity = _context.booking.FirstOrDefault(e => e.BookingID == id);
            if (entity == null)
                return Problem(detail: "Booking with id " + id + " is not found.", statusCode: 404);

            entity.BookingID = booking.BookingID;
            entity.FacilityDescription = booking.FacilityDescription;
            entity.BookingDateFrom = booking.BookingDateFrom;
            entity.BookingDateTo = booking.BookingDateTo;
            entity.BookedBy = booking.BookedBy;
            entity.BookingStatus = booking.BookingStatus;

            _context.SaveChanges();

            return Ok(entity);
        }

        [HttpDelete]
        public IActionResult Delete(int id, BookingModel booking)
        {
            var entity = _context.booking.FirstOrDefault(e => e.BookingID == id);
            if (entity == null)
                return Problem(detail: "booking with id " + id + " is not found.", statusCode: 404);

            _context.booking.Remove(entity);
            _context.SaveChanges();

            return Ok(entity);
        }
    }
}
