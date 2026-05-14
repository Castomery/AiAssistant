using System.Runtime.InteropServices;
using System.Windows;
using AiAssistant.Core.Services;
using AiAssistant.WPF.Services;
using AiAssistant.WPF.Tray;
using AiAssistant.WPF.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AiAssistant.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(config =>
            {
                config.AddJsonFile("appsettings.json", optional: false);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddHttpClient<IAiService, GroqService>();
                services.AddSingleton<IHotkeyService, HotkeyService>();
                services.AddSingleton<IClipboardService,ClipboardService>();
                services.AddSingleton<TrayManager>();
                services.AddSingleton<ChatWindow>();
            })
            .Build();

        _host.Start();

        var tray = _host.Services.GetRequiredService<TrayManager>();

        var chatWindow = _host.Services.GetRequiredService<ChatWindow>();
        chatWindow.Show();
        chatWindow.Hide();

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if(_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}

