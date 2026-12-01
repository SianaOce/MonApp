using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IOccupiedWorkstationRepository
{
    Task<IReadOnlyList<OccupiedWorkstation>> GetAllAsync();
    Task<OccupiedWorkstation?> GetByCardNumberAsync(string cardNumber);
    Task AssignAsync(OccupiedWorkstation workstation);
    Task<bool> DeleteAsync(string cardNumber);
}
