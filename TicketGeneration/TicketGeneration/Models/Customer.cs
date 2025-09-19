using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlamingoAirwaysDB.Models
{
    [Table("Customers")] 
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public ICollection<Booking> Bookings { get; set; }
    }
}