using FlamingoTicketApi.Data;
using FlamingoTicketApi.Models;
using FlamingoAirwaysDB.Models;
using FlamingoFlights.Models;
using FlamingoAirways.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlamingoTicketApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly FlamingoDbContext _db;
        private readonly ILogger<TicketController> _logger;

        public TicketController(FlamingoDbContext db, ILogger<TicketController> logger)
        {
            _db = db;
            _logger = logger;
        }

      
        [HttpGet("passengers")]
        public async Task<ActionResult<IEnumerable<string>>> GetPassengers()
        {
            var passengers = await _db.Bookings
                .AsNoTracking()
                .Select(b => b.PassengerName)
                .Distinct()
                .ToListAsync();

            return Ok(passengers);
        }

      
        [HttpGet("by-passenger/{passengerName}")]
        public async Task<ActionResult<TicketDto>> GetTicketByPassengerName(string passengerName)
        {
            var booking = await _db.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.PassengerName == passengerName);

            if (booking == null)
                return NotFound(new { message = "Booking not found for passenger." });

            var flight = await _db.Flights.AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightID == booking.FlightID);

            if (flight == null)
                return NotFound(new { message = "Flight not found for booking." });

            var payment = await _db.Payment.AsNoTracking()
                .Where(p => p.FlightID == booking.FlightID)
                .Where(p => p.PassengerName == booking.PassengerName)
                .FirstOrDefaultAsync();

            var dto = new TicketDto
            {
                FlightNumber = flight.FlightNumber ?? string.Empty,
                PassengerName = booking.PassengerName,
                Age = booking.PassengerAge,
                Gender = booking.PassengerGender,
                Origin = flight.Origin ?? string.Empty,
                Destination = flight.Destination ?? string.Empty,
                Date = flight.TravelDate,
                Pnr = payment?.PNR ?? string.Empty,
                NumberOfSeats = booking.NoOfSeats,
                Price = flight.Price
            };

            return Ok(dto);
        }


       
        [HttpGet("booking/{bookingId:int}")]
        public async Task<ActionResult<TicketDto>> GetTicketByBooking(int bookingId)
        {
            var booking = await _db.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BookingID == bookingId);

            if (booking == null)
                return NotFound(new { message = "Booking not found." });

            var flight = await _db.Flights.AsNoTracking().FirstOrDefaultAsync(f => f.FlightID == booking.FlightID);
            if (flight == null)
                return NotFound(new { message = "Flight not found for booking." });

            var payment = await _db.Payment.AsNoTracking()
                .Where(p => p.FlightID == booking.FlightID)
                .Where(p => p.PassengerName == booking.PassengerName)
                .Where(p => p.PassengerCount == booking.NoOfSeats)
                .FirstOrDefaultAsync();

            if (payment == null)
            {
                payment = await _db.Payment.AsNoTracking()
                    .Where(p => p.FlightID == booking.FlightID)
                    .FirstOrDefaultAsync();
            }

            var dto = new TicketDto
            {
                FlightNumber = flight.FlightNumber ?? string.Empty,
                PassengerName = booking.PassengerName,
                Age = booking.PassengerAge,
                Gender = booking.PassengerGender,
                Origin = flight.Origin ?? string.Empty,
                Destination = flight.Destination ?? string.Empty,
                Date = flight.TravelDate,
                Pnr = payment?.PNR ?? string.Empty,
                NumberOfSeats = booking.NoOfSeats,
                Price = flight.Price
            };

            return Ok(dto);
        }

       
        [HttpGet("pnr/{pnr}")]
        public async Task<ActionResult<TicketDto>> GetTicketByPnr(string pnr)
        {
            var payment = await _db.Payment.AsNoTracking().FirstOrDefaultAsync(p => p.PNR == pnr);

            if (payment == null)
                return NotFound(new { message = "Payment/PNR not found." });

            var flight = await _db.Flights.AsNoTracking().FirstOrDefaultAsync(f => f.FlightID == payment.FlightID);
            if (flight == null)
                return NotFound(new { message = "Flight not found for PNR." });

            var booking = await _db.Bookings.AsNoTracking()
                .Where(b => b.FlightID == payment.FlightID)
                .Where(b => b.PassengerName == payment.PassengerName)
                .Where(b => b.NoOfSeats == payment.PassengerCount)
                .FirstOrDefaultAsync();

            if (booking == null)
            {
                booking = await _db.Bookings.AsNoTracking()
                    .Where(b => b.FlightID == payment.FlightID)
                    .FirstOrDefaultAsync();
            }

            var dto = new TicketDto
            {
                FlightNumber = flight.FlightNumber ?? string.Empty,
                PassengerName = booking?.PassengerName ?? payment.PassengerName,
                Age = booking?.PassengerAge ?? 0,
                Gender = booking?.PassengerGender ?? string.Empty,
                Origin = flight.Origin ?? string.Empty,
                Destination = flight.Destination ?? string.Empty,
                Date = flight.TravelDate,
                Pnr = payment.PNR,
                NumberOfSeats = booking?.NoOfSeats ?? payment.PassengerCount,
                Price = flight.Price
            };

            return Ok(dto);
        }
    }
}
