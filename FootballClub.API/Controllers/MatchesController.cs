using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.API.Controllers;
[ApiController, Route("api/matches")]
public class MatchesController(IRepository<Match> repository, ClubContext db) : CrudController<Match>(repository)
{
    [HttpGet] public Task<IActionResult> GetAll() => ListCore();
    [HttpGet("{id:guid}")] public Task<IActionResult> Get(Guid id) => ReadCore(id);
    [HttpPost] public Task<IActionResult> Post(Match item) => CreateCore(item);
    [HttpPut("{id:guid}")] public Task<IActionResult> Put(Guid id, Match item) => UpdateCore(id, item);
    [HttpDelete("{id:guid}")] public Task<IActionResult> Delete(Guid id) => DeleteCore(id);
    protected override async Task<string?> ValidateAsync(Match item)
    {
        if (!await db.Teams.AnyAsync(t => t.Id == item.TeamId)) return "Выберите существующую команду.";
        if (item.GoalsFor.HasValue != item.GoalsAgainst.HasValue) return "Укажите обе части счёта или оставьте обе пустыми.";
        var count = await db.Goals.CountAsync(g => g.MatchId == item.Id);
        if (count > 0 && (item.GoalsFor is null || item.GoalsFor < count)) return "Счёт не может быть меньше количества зарегистрированных голов.";
        if (count > 0 && await db.Matches.AnyAsync(m => m.Id == item.Id && m.TeamId != item.TeamId)) return "Нельзя менять команду матча с голевыми событиями.";
        return null;
    }
}
