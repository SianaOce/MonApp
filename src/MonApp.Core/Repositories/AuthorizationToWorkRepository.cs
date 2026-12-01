using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class AuthorizationToWorkRepository : IAuthorizationToWorkRepository
{
    private readonly DbConnectionFactory _factory;

    public AuthorizationToWorkRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<AuthorizationToWork>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<AuthorizationToWork>(
            "SELECT * FROM authorization_to_work ORDER BY name");
        return rows.AsList();
    }

    public async Task<AuthorizationToWork?> GetByIdAsync(int id)
    {
        using var connection = _factory.Create();
        return await connection.QuerySingleOrDefaultAsync<AuthorizationToWork>(
            "SELECT * FROM authorization_to_work WHERE id = $id",
            new { id });
    }

    public async Task AddAsync(AuthorizationToWork authorizationToWork)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            "INSERT INTO authorization_to_work (id, name) VALUES ($Id, $Name)",
            authorizationToWork);
    }

    public async Task UpdateAsync(AuthorizationToWork authorizationToWork)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            "UPDATE authorization_to_work SET name = $Name WHERE id = $Id",
            authorizationToWork);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM authorization_to_work WHERE id = $id",
            new { id });
        return rows > 0;
    }
}
