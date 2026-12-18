using Polly;
using Polly.Retry;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;

namespace DotNetCore.Services;

public abstract class HttpService : IHttpService
{
    private static readonly SocketsHttpHandler Handler = new() { PooledConnectionLifetime = TimeSpan.FromMinutes(2) };

    private readonly HttpClient _client;

    private readonly ResiliencePipeline<HttpResponseMessage> _pipeline;

    protected HttpService(HttpOptions options)
    {
        var builder = new ResiliencePipelineBuilder<HttpResponseMessage>();

        if (options.RetryCount > 0)
        {
            builder.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>().Handle<HttpRequestException>().HandleResult(response => !response.IsSuccessStatusCode),
                MaxRetryAttempts = options.RetryCount,
                Delay = TimeSpan.FromSeconds(options.RetrySeconds),
                BackoffType = DelayBackoffType.Constant
            });
        }

        _pipeline = builder.Build();

        _client = new HttpClient(Handler, false) { Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds) };

        _client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(nameof(HttpService), string.Empty));

        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

        if (options.BaseAddress is not null) _client.BaseAddress = new Uri(options.BaseAddress);

        if (options.Authentication is not null) _client.DefaultRequestHeaders.Authorization = options.Authentication;
    }

    public Task<HttpStatusCode> DeleteAsync(string uri) => StatusCodeAsync(token => _client.DeleteAsync(uri, token));

    public Task<(HttpStatusCode, TResponse)> GetAsync<TResponse>(string uri) => ResponseAsync<TResponse>(token => _client.GetAsync(uri, token));

    public Task<HttpStatusCode> PatchAsync(string uri, object value) => StatusCodeAsync(token => _client.PatchAsJsonAsync(uri, value, token));

    public Task<HttpStatusCode> PostAsync(string uri, object value) => StatusCodeAsync(token => _client.PostAsJsonAsync(uri, value, token));

    public Task<(HttpStatusCode, TResponse)> PostAsync<TResponse>(string uri, object value) => ResponseAsync<TResponse>(token => _client.PostAsJsonAsync(uri, value, token));

    public Task<HttpStatusCode> PutAsync(string uri, object value) => StatusCodeAsync(token => _client.PutAsJsonAsync(uri, value, token));

    private async Task<HttpStatusCode> StatusCodeAsync(Func<CancellationToken, Task<HttpResponseMessage>> request)
    {
        using var response = await SendAsync(request).ConfigureAwait(false);

        return response.StatusCode;
    }

    private async Task<(HttpStatusCode, TResponse)> ResponseAsync<TResponse>(Func<CancellationToken, Task<HttpResponseMessage>> request)
    {
        using var response = await SendAsync(request).ConfigureAwait(false);

        return (response.StatusCode, await response.Content.ReadFromJsonAsync<TResponse>().ConfigureAwait(false));
    }

    private ValueTask<HttpResponseMessage> SendAsync(Func<CancellationToken, Task<HttpResponseMessage>> request) => _pipeline.ExecuteAsync(async token => await request(token).ConfigureAwait(false));
}
