using FlamingoAirwaysDB.Models;
using FlamingoFlights.Models;
using FlamingoAirways.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FlamingoTicketApi.Data
{
    public class FlamingoDbContext : DbContext
    {
        public FlamingoDbContext(DbContextOptions<FlamingoDbContext> options) : base(options) { }

        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Flight> Flights { get; set; } = null!;
        public DbSet<Payment> Payment { get; set; }  


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>().ToTable("Bookings");
            modelBuilder.Entity<Flight>().ToTable("Flights");
            modelBuilder.Entity<Payment>().ToTable("Payment");

                 modelBuilder.Entity<Booking>()
                .HasOne(b => b.Flight)
                .WithMany() 
                .HasForeignKey(b => b.FlightID)
                .OnDelete(DeleteBehavior.Restrict);

    
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Flight)
                .WithMany()
                .HasForeignKey(p => p.FlightID)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
