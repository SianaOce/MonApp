using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class TravailleRepository : ITravailleRepository
{
    private readonly DbConnectionFactory _factory;

    public TravailleRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<Travaille>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Travaille>(
            "SELECT * FROM Travaille ORDER BY card_number, id");
        return rows.AsList();
    }

    public async Task<IReadOnlyList<Travaille>> GetByCardNumberAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Travaille>(
            "SELECT * FROM Travaille WHERE card_number = $cardNumber ORDER BY id",
            new { cardNumber });
        return rows.AsList();
    }

    public async Task AddAsync(Travaille travaille)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO Travaille (card_number, id, start_date, end_date)
            VALUES ($CardNumber, $Id, $StartDate, $EndDate)
            """,
            travaille);
    }

    public async Task<bool> CloseAsync(string cardNumber, int id, string endDate)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            """
            UPDATE Travaille
            SET end_date = $endDate
            WHERE card_number = $cardNumber AND id = $id
            """,
            new { cardNumber, id, endDate });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(string cardNumber, int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM Travaille WHERE card_number = $cardNumber AND id = $id",
            new { cardNumber, id });
        return rows > 0;
    }
}
