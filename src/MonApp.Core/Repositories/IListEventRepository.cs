using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IListEventRepository
{
    Task<IReadOnlyList<ListEvent>> GetAllAsync();
    Task<IReadOnlyList<ListEvent>> GetByCardNumberAsync(string cardNumber);
    Task AddAsync(ListEvent listEvent);
    Task<bool> CancelAsync(string cardNumber, int id, DateTime canceledDate);
    Task<bool> DeleteAsync(string cardNumber, int id);
}
