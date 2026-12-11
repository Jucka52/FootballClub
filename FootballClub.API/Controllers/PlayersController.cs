using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.API.Controllers;
[ApiController, Route("api/players")]
public class PlayersController(IRepository<Player> repository, ClubContext db) : CrudController<Player>(repository)
{
    [HttpGet] public Task<IActionResult> GetAll() => ListCore();
    [HttpGet("{id:guid}")] public Task<IActionResult> Get(Guid id) => ReadCore(id);
    [HttpPost] public Task<IActionResult> Post(Player item) => CreateCore(item);
    [HttpPut("{id:guid}")] public Task<IActionResult> Put(Guid id, Player item) => UpdateCore(id, item);
    [HttpDelete("{id:guid}")] public Task<IActionResult> Delete(Guid id) => DeleteCore(id);
    protected override async Task<string?> ValidateAsync(Player item)
    {
        if (!await db.Teams.AnyAsync(t => t.Id == item.TeamId)) return "Выберите существующую команду.";
        if (!new[] { "Вратарь", "Защитник", "Полузащитник", "Нападающий" }.Contains(item.Position)) return "Укажите корректную позицию.";
        if (await db.Players.AnyAsync(p => p.TeamId == item.TeamId && p.Number == item.Number && p.Id != item.Id)) return "Этот номер уже занят в команде.";
        if (await db.Players.AnyAsync(p => p.Id == item.Id && p.TeamId != item.TeamId) && await db.Goals.AnyAsync(g => g.ScorerId == item.Id || g.AssisterId == item.Id)) return "Нельзя менять команду игрока, участвующего в голевых событиях.";
        return null;
    }
}
