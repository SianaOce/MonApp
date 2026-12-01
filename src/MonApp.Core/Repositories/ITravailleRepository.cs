using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface ITravailleRepository
{
    Task<IReadOnlyList<Travaille>> GetAllAsync();
    Task<IReadOnlyList<Travaille>> GetByCardNumberAsync(string cardNumber);
    Task AddAsync(Travaille travaille);
    Task<bool> CloseAsync(string cardNumber, int id, string endDate);
    Task<bool> DeleteAsync(string cardNumber, int id);
}
