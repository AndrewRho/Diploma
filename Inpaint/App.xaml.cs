using System.Windows;
using Inpaint.Abstractions;
using Inpaint.Services;
using Inpaint.WindowServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Inpaint;

public partial class App
{
    private static IHost? AppHost { get; set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((_, services) =>
            {
                services
                    .AddSingleton<MainWindow>()
                    .AddSingleton<IWindowFactory, WindowFactory>()
                    .AddSingleton<IConfigService, ConfigService>()
                    .AddSingleton<IPythonService, PythonService>()
                    .AddSingleton<IMainWindowService, MainWindowService>()
                    .AddSingleton<IDataService, DataService>()
                    .AddScoped<ConfigWindow>()
                    .AddScoped<PromptWindow>()
                    .AddScoped<ProcessLogWindow>();
            })
            .Build();
    }
    
    protected override async void OnStartup(StartupEventArgs e)
    {
        try
        {
            await AppHost!.StartAsync();

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();
        AppHost.Dispose();
        base.OnExit(e);
    }
}

