using FootballClub.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.API.Controllers;
public abstract class CrudController<T>(IRepository<T> repository) : ControllerBase where T : class, IEntity
{
    protected virtual Task<string?> ValidateAsync(T item) => Task.FromResult<string?>(null);
    protected async Task<IActionResult> ListCore() => Ok(await repository.GetAllAsync());
    protected async Task<IActionResult> ReadCore(Guid id) => await repository.GetAsync(id) is T item ? Ok(item) : NotFound();
    protected async Task<IActionResult> CreateCore(T item)
    {
        item.Id = Guid.Empty;
        if (await ValidateAsync(item) is string error) return BadRequest(error);
        try { var saved = await repository.CreateAsync(item); return StatusCode(201, saved); }
        catch (DbUpdateException) { return Conflict("Нарушено ограничение базы данных."); }
    }
    protected async Task<IActionResult> UpdateCore(Guid id, T item)
    {
        item.Id = id;
        if (await repository.GetAsync(id) is null) return NotFound();
        if (await ValidateAsync(item) is string error) return BadRequest(error);
        try { return await repository.UpdateAsync(id, item) ? NoContent() : NotFound(); }
        catch (DbUpdateException) { return Conflict("Нарушено ограничение базы данных."); }
    }
    protected async Task<IActionResult> DeleteCore(Guid id)
    {
        try { return await repository.DeleteAsync(id) ? NoContent() : NotFound(); }
        catch (DbUpdateException) { return Conflict("Нельзя удалить запись, пока существуют связанные данные."); }
    }
}
