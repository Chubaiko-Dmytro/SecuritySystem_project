using System;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SecuritySystem.Core;
using SecuritySystem.Wpf.Logging;

namespace SecuritySystem.Wpf;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // список правил для DI-контейнера
        var services = new ServiceCollection();

        Directory.CreateDirectory("logs");
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.AddFile("logs/app.log");
        });

        services.AddSingleton<IRepository<SecurityUnit>>(new JsonSecurityUnitRepository("data/units.json"));
        services.AddSingleton<PerimeterSensor>();
        services.AddSingleton<SecurityManager>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();
        
        // зібрка DI-контейнер
        ServiceProvider = services.BuildServiceProvider();

        var logger = ServiceProvider.GetRequiredService<ILogger<App>>();
        DispatcherUnhandledException += (_, args) =>
        {
        logger.LogCritical(args.Exception, "Необроблений критичний виняток у UI-потоці.");
        };
        logger.LogInformation("=== Додаток SecuritySystem.Wpf успішно запущено ===");

        var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
