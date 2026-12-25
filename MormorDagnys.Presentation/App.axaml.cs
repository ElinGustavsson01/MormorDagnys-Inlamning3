using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MormorDagnys.Application;
using MormorDagnys.Infrastructure;

namespace MormorDagnys.Presentation;

public partial class App : global::Avalonia.Application
{
    private ServiceProvider? _serviceProvider;
    private IServiceScope? _windowScope;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    private static string? ReadLocalConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "connection.local.txt");
        return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var connectionString = Environment.GetEnvironmentVariable("MORMOR_DAGNYS_CONNECTION")
                ?? ReadLocalConnectionString()
                ?? "Host=localhost;Port=5432;Database=mormor_dagnys;Username=postgres;Password=postgres";

            var services = new ServiceCollection();
            services.AddApplication();
            services.AddInfrastructure(connectionString);
            _serviceProvider = services.BuildServiceProvider();
            _windowScope = _serviceProvider.CreateScope();
            desktop.MainWindow = new MainWindow(
                _windowScope.ServiceProvider.GetRequiredService<MormorDagnys.Application.Interfaces.ISupplierService>(),
                _windowScope.ServiceProvider.GetRequiredService<MormorDagnys.Application.Interfaces.IRawMaterialService>());
            desktop.Exit += (_, _) => { _windowScope.Dispose(); _serviceProvider.Dispose(); };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
