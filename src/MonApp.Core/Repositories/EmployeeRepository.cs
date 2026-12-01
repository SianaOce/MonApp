using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DbConnectionFactory _factory;

    public EmployeeRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Employee>(
            "SELECT * FROM employee ORDER BY last_name, first_name");
        return rows.AsList();
    }

    public async Task<Employee?> GetByCardNumberAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        return await connection.QuerySingleOrDefaultAsync<Employee>(
            "SELECT * FROM employee WHERE card_number = $cardNumber",
            new { cardNumber });
    }

    public async Task AddAsync(Employee employee)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO employee (card_number, first_name, last_name, login)
            VALUES ($CardNumber, $FirstName, $LastName, $Login)
            """,
            employee);
    }

    public async Task UpdateAsync(Employee employee)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            UPDATE employee
            SET first_name = $FirstName, last_name = $LastName, login = $Login
            WHERE card_number = $CardNumber
            """,
            employee);
    }

    public async Task<bool> DeleteAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM employee WHERE card_number = $cardNumber",
            new { cardNumber });
        return rows > 0;
    }
}
