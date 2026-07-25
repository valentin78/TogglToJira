using System.Net.Http;

namespace TogglToJira.UI.Core;

public class ApiLoggingHandler(HttpMessageHandler innerHandler, bool logResponse) : DelegatingHandler(innerHandler)
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Api] {request.Method} {Uri.UnescapeDataString(request.RequestUri!.ToString())}");
        if (request.Content != null)
        {
            var body = await request.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine("[Request Body]");
            Console.WriteLine(body);
        }

        var response = await base.SendAsync(request, cancellationToken);

        // Log response
        if (logResponse)
        {
            Console.WriteLine($"[Response] Status: {response.StatusCode}");
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine(responseBody);
        }

        return response;
    }
}