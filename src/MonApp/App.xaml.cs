using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using MonApp.Core.Database;
using MonApp.Core.Repositories;
using MonApp.ViewModels;

namespace MonApp;

public partial class App : Application
{
    private readonly ServiceProvider _services;

    public App()
    {
        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MonApp");
        Directory.CreateDirectory(dataDirectory);
        var connectionString = $"Data Source={Path.Combine(dataDirectory, "app.db")}";

        var services = new ServiceCollection();

        services.AddSingleton(new DbConnectionFactory(connectionString));
        services.AddSingleton(sp =>
        {
            var factory = sp.GetRequiredService<DbConnectionFactory>();
            new DatabaseInitializer(factory).Initialize();
            return factory;
        });

        services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
        services.AddSingleton<IAuthorizationToWorkRepository, AuthorizationToWorkRepository>();
        services.AddSingleton<IEventRepository, EventRepository>();
        services.AddSingleton<ITeamScheduleRepository, TeamScheduleRepository>();
        services.AddSingleton<IAuthorizationRepository, AuthorizationRepository>();
        services.AddSingleton<IListEventRepository, ListEventRepository>();
        services.AddSingleton<ITravailleRepository, TravailleRepository>();
        services.AddSingleton<IOccupiedWorkstationRepository, OccupiedWorkstationRepository>();

        services.AddSingleton<EmployeesViewModel>();

        _services = services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _services.GetRequiredService<DbConnectionFactory>();

        var mainWindow = new MainWindow
        {
            DataContext = _services.GetRequiredService<EmployeesViewModel>()
        };
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services.Dispose();
        base.OnExit(e);
    }
}
