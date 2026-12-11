using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.API.Controllers;
[ApiController, Route("api/teams")]
public class TeamsController(IRepository<Team> repository) : CrudController<Team>(repository)
{
    [HttpGet] public Task<IActionResult> GetAll() => ListCore();
    [HttpGet("{id:guid}")] public Task<IActionResult> Get(Guid id) => ReadCore(id);
    [HttpPost] public Task<IActionResult> Post(Team item) => CreateCore(item);
    [HttpPut("{id:guid}")] public Task<IActionResult> Put(Guid id, Team item) => UpdateCore(id, item);
    [HttpDelete("{id:guid}")] public Task<IActionResult> Delete(Guid id) => DeleteCore(id);
}
