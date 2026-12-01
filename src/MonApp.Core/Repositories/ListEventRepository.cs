using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class ListEventRepository : IListEventRepository
{
    private readonly DbConnectionFactory _factory;

    public ListEventRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<ListEvent>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<ListEvent>(
            "SELECT * FROM list_events ORDER BY date_event DESC");
        return rows.AsList();
    }

    public async Task<IReadOnlyList<ListEvent>> GetByCardNumberAsync(string cardNumber)
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<ListEvent>(
            "SELECT * FROM list_events WHERE card_number = $cardNumber ORDER BY date_event DESC",
            new { cardNumber });
        return rows.AsList();
    }

    public async Task AddAsync(ListEvent listEvent)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO list_events (card_number, id, date_event, created_date, canceled_date, maker)
            VALUES ($CardNumber, $Id, $DateEvent, $CreatedDate, $CanceledDate, $Maker)
            """,
            listEvent);
    }

    public async Task<bool> CancelAsync(string cardNumber, int id, DateTime canceledDate)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            """
            UPDATE list_events
            SET canceled_date = $canceledDate
            WHERE card_number = $cardNumber AND id = $id
            """,
            new { cardNumber, id, canceledDate });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(string cardNumber, int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM list_events WHERE card_number = $cardNumber AND id = $id",
            new { cardNumber, id });
        return rows > 0;
    }
}
