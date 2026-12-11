namespace FootballClub.Domain;
public interface IRepository<T> where T : class, IEntity
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetAsync(Guid id);
    Task<T> CreateAsync(T item);
    Task<bool> UpdateAsync(Guid id, T item);
    Task<bool> DeleteAsync(Guid id);
}
