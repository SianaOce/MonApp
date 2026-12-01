using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IAuthorizationRepository
{
    Task<IReadOnlyList<Authorization>> GetAllAsync();
    Task<IReadOnlyList<Authorization>> GetByCardNumberAsync(string cardNumber);
    Task AddAsync(Authorization authorization);
    Task UpdateAsync(Authorization authorization);
    Task<bool> DeleteAsync(string cardNumber, int id);
}
