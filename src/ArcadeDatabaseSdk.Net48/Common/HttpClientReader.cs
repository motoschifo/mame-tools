#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NLog;

namespace ArcadeDatabaseSdk.Net48.Common;

public class HttpClientReader
{
    private static readonly HttpClient _client;
    private static int _timeoutSeconds = 30;
    private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

    static HttpClientReader()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip
        };

        _client = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(_timeoutSeconds)
        };

        _client.DefaultRequestHeaders.Add("User-Agent", "ArcadeDatabaseSdk.Net48/1.1");

        // Register code page encoding provider once per process
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static void SetTimeout(int seconds)
    {
        if (seconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(seconds), "Timeout must be greater than zero");

        _timeoutSeconds = seconds;
        _client.Timeout = TimeSpan.FromSeconds(_timeoutSeconds);
    }

    public static async Task<T?> GetDataFromUrlAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or whitespace", nameof(url));

        try
        {
            var response = await _client.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<T>(content);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TimeoutException ex)
        {
            _logger.Error(ex, "Timeout reading data from url: {Url}", url);
            throw new TimeoutException($"Errore di timeout: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error reading data from url: {Url}", url);
            throw new Exception($"Errore durante la lettura dei dati: {ex.Message}", ex);
        }
    }

    private static async Task<ApiResponse<T>> GetService<T>(
        string url,
        Dictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or whitespace", nameof(url));

        string requestUrl = BuildUrl(url, parameters);

        try
        {
            HttpResponseMessage response = await _client
                .GetAsync(requestUrl, cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            var mediaType = response.Content.Headers.ContentType?.MediaType;
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "unknown";
            var responseBody = await ReadResponseContentAsync(response).ConfigureAwait(false);

            if (string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(responseBody))
                    throw new Exception("Missing response");

                try
                {
                    var result = JsonConvert.DeserializeObject<ApiResponse<T>>(responseBody)
                        ?? throw new Exception("Failed to deserialize API response");
                    return result;
                }
                catch (JsonException ex)
                {
                    throw new Exception($"Invalid Json result: {ex.Message}", ex);
                }
            }

            throw new Exception($"Invalid content type: {contentType}");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TimeoutException ex)
        {
            _logger.Error(ex, "Connection timeout, url: {Url}", requestUrl);
            throw new Exception($"Connection timeout: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error reading data from website, url: {Url}", requestUrl);
            throw new Exception($"Error reading data from website: {ex.Message}", ex);
        }
    }

    private static async Task<string> ReadResponseContentAsync(HttpResponseMessage response)
    {
        using Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync().ConfigureAwait(false);
    }

    public static Task<Stream> GetFileAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        return GetFileAsync(url, parameters: null, cancellationToken);
    }

    public static async Task<Stream> GetFileAsync(
        string url,
        Dictionary<string, string?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or whitespace", nameof(url));

        string requestUrl = BuildUrl(url, parameters);

        try
        {
            var response = await _client
                .GetAsync(requestUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                throw new HttpStatusException(response.StatusCode, $"HTTP {(int)response.StatusCode} {response.StatusCode}");
            return await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TimeoutException ex)
        {
            throw new TimeoutException("The request timed out while reading data", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new HttpRequestException($"Error requesting '{requestUrl}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error reading data from '{requestUrl}': {ex.Message}", ex);
        }
    }

    private static string BuildUrl(string url, Dictionary<string, string?>? parameters)
    {
        var query = new QueryBuilder(url);
        if (parameters is not null && parameters.Count > 0)
        {
            foreach (var parameter in parameters)
            {
                query.AddParameter(parameter.Key, parameter.Value);
            }
        }
        return query.Build();
    }

    public static Task<ApiResponse<T>> GetBaseService<T>(string operation, Dictionary<string, string?>? parameters = null)
    {
        return GetService<T>($"{Constants.ApiUrl}/{operation}", parameters);
    }

    public static Task<ApiResponse<T>> GetMameService<T>(string operation, Dictionary<string, string?>? parameters = null)
    {
        return GetService<T>($"{Constants.MameApiUrl}/{operation}", parameters);
    }

    public static Task<ApiResponse<T>> GetClassificationsService<T>(string operation, Dictionary<string, string?>? parameters = null)
    {
        return GetService<T>($"{Constants.ClassificationsApiUrl}/{operation}", parameters);
    }

    public static Task<ApiResponse<T>> GetEmulatorsService<T>(string operation, Dictionary<string, string?>? parameters = null)
    {
        return GetService<T>($"{Constants.EmulatorsApiUrl}/{operation}", parameters);
    }

    public static Task<ApiResponse<T>> GetSystemsService<T>(string operation, Dictionary<string, string?>? parameters = null)
    {
        return GetService<T>($"{Constants.SystemsApiUrl}/{operation}", parameters);
    }
}

