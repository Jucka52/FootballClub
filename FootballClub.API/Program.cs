using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using FootballClub.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "footballclub.db");
builder.Services.AddDbContext<ClubContext>(o => o.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddControllers();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<ClubContext>().Database.EnsureCreatedAsync();
app.MapControllers();
app.MapGet("/", () => "FootballClub API is running. /api/teams, /api/players, /api/matches, /api/goals");
app.Run();
