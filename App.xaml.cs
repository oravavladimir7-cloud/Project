using System.IO;
using System.Windows;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RepairDesk.Application.Dto;
using RepairDesk.Application.UseCases;
using RepairDesk.Application.Validation;
using RepairDesk.Infrastructure;
using RepairDesk.Infrastructure.Logging;
using RepairDesk.UI.Services;
using RepairDesk.UI.ViewModels;
using RepairDesk.UI.Views;

namespace RepairDesk.UI;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;
    private ServiceProvider? _sp;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Logging
        var appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RepairDesk");
        Directory.CreateDirectory(appData);
        var logDir = Path.Combine(appData, "logs");
        Directory.CreateDirectory(logDir);
        var logFile = Path.Combine(logDir, "app-.log");

        var loggerFactory = LoggingConfig.CreateLoggerFactory(logFile);
        services.AddSingleton<ILoggerFactory>(loggerFactory);
        services.AddLogging();

        // EF Core (SQLite file)
        var dbPath = Path.Combine(appData, "repairdesk.db");
        var cs = $"Data Source={dbPath}";
        services.AddInfrastructure(cs);

        // Validation (FluentValidation)
        services.AddSingleton<IValidator<AssetEditDto>, AssetEditValidator>();
        services.AddSingleton<IValidator<WorkOrderSearchCriteria>, WorkOrderSearchValidator>();

        // UseCases
        services.AddScoped<CustomerService>();
        services.AddScoped<AssetService>();
        services.AddScoped<WorkOrderService>();

        // UI services
        services.AddSingleton<IMessageService, MessageService>();

        // ViewModels
        services.AddTransient<AssetsViewModel>();
        services.AddTransient<WorkOrdersViewModel>();
        services.AddTransient<WorkflowViewModel>();

        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DashboardViewModel>();

        // Views
        services.AddTransient<MainWindow>();

        _sp = services.BuildServiceProvider();
        Services = _sp;

        var mainWindow = _sp.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _sp.GetRequiredService<MainWindowViewModel>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _sp?.Dispose();
        base.OnExit(e);
    }
}
