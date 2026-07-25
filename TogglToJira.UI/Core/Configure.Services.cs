using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using TogglToJira.Services.Api;
using TogglToJira.Services.Models;
using TogglToJira.Services.Services;

namespace TogglToJira.UI.Core;

public static class ConfigureServicesExtensions
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        var settings = new RefitSettings
        {
            HttpMessageHandlerFactory = () => new ApiLoggingHandler(new HttpClientHandler(), logResponse: false)
        };
        
        services.AddRefitClient<ITogglApi>(settings)
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.track.toggl.com/api/v9"));
        
        services.AddRefitClient<IJiraApi>(settings)
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://placeholder"))
            .AddHttpMessageHandler<JiraBaseUrlHandler>();

        services.AddSingleton(_ => AppSettings.LoadSettings());
        services.AddSingleton<TogglService>();
        services.AddSingleton<JiraService>();
        
        services.AddSingleton<JiraBaseUrlHandler>();

        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<MainWindow>();
        services.AddTransient<SettingsWindow>();
    }
}