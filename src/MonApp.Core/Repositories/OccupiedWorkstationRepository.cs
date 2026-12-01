using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class OccupiedWorkstationRepository : IOccupiedWorkstationRepository
{
    private readonly DbConnectionFactory _factory;

    public OccupiedWorkstationRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<OccupiedWorkstation>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<OccupiedWorkstation>(
            "SELECT * FROM occupied_workstation ORDER BY card_number");
        return rows.AsList();
    }

    public async Task<OccupiedWorkstation?> GetByCardNumberAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        return await connection.QuerySingleOrDefaultAsync<OccupiedWorkstation>(
            "SELECT * FROM occupied_workstation WHERE card_number = $cardNumber",
            new { cardNumber });
    }

    public async Task AssignAsync(OccupiedWorkstation workstation)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT OR REPLACE INTO occupied_workstation (card_number, Jour, id)
            VALUES ($CardNumber, $Jour, $Id)
            """,
            workstation);
    }

    public async Task<bool> DeleteAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM occupied_workstation WHERE card_number = $cardNumber",
            new { cardNumber });
        return rows > 0;
    }
}
