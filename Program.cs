using Microsoft.EntityFrameworkCore;
using TicketBookingAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("TicketsDb"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Concerts.Add(new Concert { Id = 1, Name = "Rock Fest 2026", TicketsAvailable = 50 });
    db.SaveChanges();
}

app.MapControllers();
app.Run();