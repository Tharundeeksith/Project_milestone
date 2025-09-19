using FlamingoFlights.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlamingoAirwaysDB.Models
{
    [Table("Bookings")]
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [ForeignKey("Customer")]
        public int CustomerID { get; set; }

        [ForeignKey("Flight")]
        public int FlightID { get; set; }

        public string PassengerName { get; set; } = string.Empty;
        public int PassengerAge { get; set; }
        public string PassengerGender { get; set; } = string.Empty;
        public int NoOfSeats { get; set; }
        public DateTime? BookingDate { get; set; }
        public string? Status { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public Flight Flight { get; set; } = null!;

        [System.Text.Json.Serialization.JsonIgnore]
        public Customer Customer { get; set; } = null!;
    }
}
