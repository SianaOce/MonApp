using Dapper;
using Microsoft.Data.Sqlite;

namespace MonApp.Core.Database;

public class DbConnectionFactory
{
    static DbConnectionFactory()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
        => _connectionString = connectionString;

    public SqliteConnection Create()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }
}
