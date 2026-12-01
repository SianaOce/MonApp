using Dapper;
using MonApp.Core.Database;
using MonApp.Core.Models;

namespace MonApp.Core.Repositories;

public class TeamScheduleRepository : ITeamScheduleRepository
{
    private readonly DbConnectionFactory _factory;

    public TeamScheduleRepository(DbConnectionFactory factory)
        => _factory = factory;

    public async Task<IReadOnlyList<TeamSchedule>> GetAllAsync()
    {
        using var connection = _factory.Create();
        var rows = await connection.QueryAsync<TeamSchedule>(
            "SELECT * FROM team_schedule ORDER BY name_cycle");
        return rows.AsList();
    }

    public async Task<TeamSchedule?> GetByIdAsync(int id)
    {
        using var connection = _factory.Create();
        return await connection.QuerySingleOrDefaultAsync<TeamSchedule>(
            "SELECT * FROM team_schedule WHERE id = $id",
            new { id });
    }

    public async Task AddAsync(TeamSchedule teamSchedule)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            INSERT INTO team_schedule (id, name_cycle, pattern, date_origin)
            VALUES ($Id, $NameCycle, $Pattern, $DateOrigin)
            """,
            teamSchedule);
    }

    public async Task UpdateAsync(TeamSchedule teamSchedule)
    {
        using var connection = _factory.Create();
        await connection.ExecuteAsync(
            """
            UPDATE team_schedule
            SET name_cycle = $NameCycle, pattern = $Pattern, date_origin = $DateOrigin
            WHERE id = $Id
            """,
            teamSchedule);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _factory.Create();
        var rows = await connection.ExecuteAsync(
            "DELETE FROM team_schedule WHERE id = $id",
            new { id });
        return rows > 0;
    }
}
