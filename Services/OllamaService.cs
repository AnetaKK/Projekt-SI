using System.Runtime.CompilerServices;
using System.Text.Json;
using KakaowyDoradca.Models;
using Microsoft.Extensions.Options;

namespace KakaowyDoradca.Services;

public class OllamaService(HttpClient http, IOptions<OllamaOptions> options)
{
    private readonly OllamaOptions settings = options.Value;

    public async IAsyncEnumerable<string> StreamAsync(
        IReadOnlyList<ChatMessage> messages, [EnumeratorCancellation] CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = JsonContent.Create(new
            {
                model = settings.Model,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }),
                stream = true,
                keep_alive = settings.KeepAlive,
                options = new
                {
                    temperature = settings.Temperature,
                    num_predict = settings.MaxTokens
                }
            })
        };

        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
        response.EnsureSuccessStatusCode();

        using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(token));

        while (await reader.ReadLineAsync(token) is { } line)
        {
            if (line.Length == 0) continue;

            using var json = JsonDocument.Parse(line);

            if (json.RootElement.TryGetProperty("error", out var error))
                throw new InvalidOperationException(error.GetString());

            if (json.RootElement.TryGetProperty("message", out var message))
                yield return message.GetProperty("content").GetString() ?? "";
        }
    }

    public async Task<OllamaStatus> GetStatusAsync(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));

        try
        {
            using var response = await http.GetAsync("/api/tags", timeout.Token);
            if (!response.IsSuccessStatusCode)
                return new OllamaStatus(false, false, settings.Model);

            await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: timeout.Token);

            var installed = json.RootElement.TryGetProperty("models", out var models)
                && models.EnumerateArray().Any(model =>
                    model.TryGetProperty("name", out var name)
                    && (name.GetString() == settings.Model || name.GetString() == $"{settings.Model}:latest"));

            return new OllamaStatus(true, installed, settings.Model);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return new OllamaStatus(false, false, settings.Model);
        }
    }
}
