using DotNetCore.IoC;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace DotNetCore.Logging;

public static class Extensions
{
    public static async Task LogAsync(this Microsoft.Extensions.Logging.ILogger logger, HttpResponseMessage response)
    {
        var request = response.RequestMessage?.Content is { } content ? await content.ReadAsStringAsync().ConfigureAwait(false) : null;

        logger.Log
        (
            response.IsSuccessStatusCode ? LogLevel.Information : LogLevel.Error,
            "{Url} {Method} {Request} {Response}",
            response.RequestMessage?.RequestUri,
            response.RequestMessage?.Method,
            request,
            await response.Content.ReadAsStringAsync().ConfigureAwait(false)
        );
    }

    public static IHostBuilder UseSerilog(this IHostBuilder builder)
    {
        var configuration = new ConfigurationBuilder().Configuration();

        Serilog.Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();

        return SerilogHostBuilderExtensions.UseSerilog(builder);
    }
}
