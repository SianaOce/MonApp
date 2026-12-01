using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class EventRepository : IEventRepository
{
    private readonly DbConnectionFactory _factory;

    public EventRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<Event>(
            "SELECT * FROM events ORDER BY name");
        return rows.AsList();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        using var connection = _factory.Create();
        return await connection.QuerySingleOrDefaultAsync<Event>(
            "SELECT * FROM events WHERE id = $id",
            new { id });
    }

    public async Task AddAsync(Event workEvent)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO events (id, name, present_at_work, included_as_staff, partial)
            VALUES ($Id, $Name, $PresentAtWork, $IncludedAsStaff, $Partial)
            """,
            workEvent);
    }

    public async Task UpdateAsync(Event workEvent)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            UPDATE events
            SET name = $Name,
                present_at_work = $PresentAtWork,
                included_as_staff = $IncludedAsStaff,
                partial = $Partial
            WHERE id = $Id
            """,
            workEvent);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM events WHERE id = $id",
            new { id });
        return rows > 0;
    }
}
