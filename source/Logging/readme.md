# DotNetCore.Logging

## Extensions

```cs
public static class Extensions
{
    public static Task LogAsync(this ILogger logger, HttpResponseMessage response) { }

    public static IHostBuilder UseSerilog(this IHostBuilder builder) { }
}
```
