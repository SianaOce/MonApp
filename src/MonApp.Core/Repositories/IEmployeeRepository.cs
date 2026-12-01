using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetAllAsync();
    Task<Employee?> GetByCardNumberAsync(string cardNumber);
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(string cardNumber);
}
