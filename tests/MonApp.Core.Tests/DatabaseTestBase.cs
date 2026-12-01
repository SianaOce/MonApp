using Microsoft.Data.Sqlite;
using MonApp.Core.Database;

namespace MonApp.Core.Tests;

public abstract class DatabaseTestBase : IDisposable
{
    private const string ConnectionString =
        "Data Source=file:MonAppTests?mode=memory&cache=shared";

    private readonly SqliteConnection _keeper;

    protected DatabaseTestBase()
    {
        _keeper = new SqliteConnection(ConnectionString);
        _keeper.Open();

        Factory = new DbConnectionFactory(ConnectionString);
        new DatabaseInitializer(Factory).Initialize();
    }

    protected DbConnectionFactory Factory { get; }

    public void Dispose()
    {
        using var command = _keeper.CreateCommand();
        command.CommandText =
            """
            DROP TABLE IF EXISTS occupied_workstation;
            DROP TABLE IF EXISTS Travaille;
            DROP TABLE IF EXISTS list_events;
            DROP TABLE IF EXISTS authorizations;
            DROP TABLE IF EXISTS team_schedule;
            DROP TABLE IF EXISTS events;
            DROP TABLE IF EXISTS authorization_to_work;
            DROP TABLE IF EXISTS employee;
            """;
        command.ExecuteNonQuery();

        _keeper.Dispose();
    }
}
