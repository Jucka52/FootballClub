using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.API.Controllers;
[ApiController, Route("api/goals")]
public class GoalsController(IRepository<Goal> repository, ClubContext db) : CrudController<Goal>(repository)
{
    [HttpGet] public Task<IActionResult> GetAll() => ListCore();
    [HttpGet("{id:guid}")] public Task<IActionResult> Get(Guid id) => ReadCore(id);
    [HttpPost] public Task<IActionResult> Post(Goal item) => CreateCore(item);
    [HttpPut("{id:guid}")] public Task<IActionResult> Put(Guid id, Goal item) => UpdateCore(id, item);
    [HttpDelete("{id:guid}")] public Task<IActionResult> Delete(Guid id) => DeleteCore(id);
    protected override async Task<string?> ValidateAsync(Goal item)
    {
        var match = await db.Matches.AsNoTracking().SingleOrDefaultAsync(m => m.Id == item.MatchId);
        if (match is null || match.GoalsFor is null) return "Выберите матч с введённым результатом.";
        if (!await db.Players.AnyAsync(p => p.Id == item.ScorerId && p.TeamId == match.TeamId)) return "Автор гола должен принадлежать команде матча.";
        if (item.AssisterId == item.ScorerId) return "Автор гола не может быть автором передачи самому себе.";
        if (item.AssisterId is Guid a && !await db.Players.AnyAsync(p => p.Id == a && p.TeamId == match.TeamId)) return "Автор передачи должен принадлежать команде матча.";
        if (await db.Goals.CountAsync(g => g.MatchId == item.MatchId && g.Id != item.Id) >= match.GoalsFor.Value) return "Все голы по этому результату уже зарегистрированы.";
        return null;
    }
}
