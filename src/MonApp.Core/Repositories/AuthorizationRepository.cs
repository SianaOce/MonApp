using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class AuthorizationRepository : IAuthorizationRepository
{
    private readonly DbConnectionFactory _factory;

    public AuthorizationRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<Authorization>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Authorization>(
            "SELECT * FROM authorizations ORDER BY card_number, id");
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Authorization>> GetByCardNumberAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Authorization>(
            "SELECT * FROM authorizations WHERE card_number = $cardNumber ORDER BY id",
            new { cardNumber });
        return rows.AsList();
    }

    public async Task AddAsync(Authorization authorization)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO authorizations (card_number, id, date_of_issue, level)
            VALUES ($CardNumber, $Id, $DateOfIssue, $Level)
            """,
            authorization);
    }

    public async Task UpdateAsync(Authorization authorization)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            UPDATE authorizations
            SET date_of_issue = $DateOfIssue, level = $Level
            WHERE card_number = $CardNumber AND id = $Id
            """,
            authorization);
    }

    public async Task<bool> DeleteAsync(string cardNumber, int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM authorizations WHERE card_number = $cardNumber AND id = $id",
            new { cardNumber, id });
        return rows > 0;
    }
}
