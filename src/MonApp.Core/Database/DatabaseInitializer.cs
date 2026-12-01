using System.Reflection;
using Dapper;

namespace MonApp.Core.Database;

public class DatabaseInitializer
{
    private readonly DbConnectionFactory _factory;

    public DatabaseInitializer(DbConnectionFactory factory)
        => _factory = factory;

    public void Initialize()
    {
        using var connection = _factory.Create();
        connection.Execute(ReadSchema());
    }

    private static string ReadSchema()
    {
        const string resourceName = "MonApp.Core.Database.Schema.sql";
        var assembly = Assembly.GetExecutingAssembly();

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Ressource embarquée introuvable : {resourceName}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
