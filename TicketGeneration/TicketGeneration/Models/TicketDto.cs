namespace FlamingoTicketApi.Models
{
    public class TicketDto
    {
        public string FlightNumber { get; set; } = string.Empty;
        public string PassengerName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Pnr { get; set; } = string.Empty;
        public int NumberOfSeats { get; set; }
        public decimal Price { get; set; }
    }
}
