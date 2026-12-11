using FootballClub.Domain;
using FootballClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.Infrastructure.Repository;
public class EfRepository<T>(ClubContext db) : IRepository<T> where T : class, IEntity
{
    public Task<List<T>> GetAllAsync() => db.Set<T>().AsNoTracking().ToListAsync();
    public Task<T?> GetAsync(Guid id) => db.Set<T>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
    public async Task<T> CreateAsync(T item) { item.Id = Guid.NewGuid(); db.Add(item); await db.SaveChangesAsync(); return item; }
    public async Task<bool> UpdateAsync(Guid id, T item)
    {
        var current = await db.Set<T>().FindAsync(id);
        if (current is null) return false;
        item.Id = id; db.Entry(current).CurrentValues.SetValues(item); await db.SaveChangesAsync(); return true;
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var item = await db.Set<T>().FindAsync(id);
        if (item is null) return false;
        db.Remove(item); await db.SaveChangesAsync(); return true;
    }
}
