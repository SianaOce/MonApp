using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IEventRepository
{
    Task<IReadOnlyList<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task AddAsync(Event workEvent);
    Task UpdateAsync(Event workEvent);
    Task<bool> DeleteAsync(int id);
}
