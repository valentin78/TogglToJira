using System.Net;
using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TogglToJira.Services.Models;

namespace TogglToJira.UI.Core;

public class JiraBaseUrlHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var settings = App.ServiceProvider.GetRequiredService<AppSettings>();
        var baseUrl = settings.JiraBaseUrl;

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
            MessageBox.Show($"Wrong Jira Url: '{baseUrl}'. Must be a valid absolute URI");

        var builder = new UriBuilder(baseUri!)
        {
            Path = request.RequestUri?.PathAndQuery
        };
        request.RequestUri = builder.Uri;

        return base.SendAsync(request, cancellationToken);
    }
}