using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IAuthorizationToWorkRepository
{
    Task<IReadOnlyList<AuthorizationToWork>> GetAllAsync();
    Task<AuthorizationToWork?> GetByIdAsync(int id);
    Task AddAsync(AuthorizationToWork authorizationToWork);
    Task UpdateAsync(AuthorizationToWork authorizationToWork);
    Task<bool> DeleteAsync(int id);
}
