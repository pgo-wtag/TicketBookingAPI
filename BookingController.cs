using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TicketBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BookingController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("concerts/{id}")]
        public IActionResult GetConcert(int id)
        {
            var concert = _db.Concerts.FirstOrDefault(c => c.Id == id);
            if (concert == null) return NotFound();
            return Ok(concert);
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookTicket([FromBody] BookingRequest request)
        {
            var concert = await _db.Concerts.FirstOrDefaultAsync(c => c.Id == request.ConcertId);
            if (concert == null || concert.TicketsAvailable <= 0) 
                return BadRequest("Sold out or not found.");

            using var httpClient = new HttpClient();
            
            var paymentResult = await httpClient.PostAsJsonAsync("https://api.dummy-payment.com/charge", new { request.UserId, Amount = 100 });

            if (paymentResult.IsSuccessStatusCode)
            {
                concert.TicketsAvailable -= 1;
                
                var booking = new Booking { ConcertId = concert.Id, UserId = request.UserId, BookingDate = DateTime.UtcNow };
                _db.Bookings.Add(booking);
                
                await _db.SaveChangesAsync();
                
                return Ok("Ticket Booked!");
            }

            return BadRequest("Payment failed.");
        }
    }

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Concert> Concerts { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }

    public class Concert
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TicketsAvailable { get; set; }
    }

    public class Booking
    {
        public int Id { get; set; }
        public int ConcertId { get; set; }
        public string UserId { get; set; }
        public DateTime BookingDate { get; set; }
    }

    public record BookingRequest(int ConcertId, string UserId);
}