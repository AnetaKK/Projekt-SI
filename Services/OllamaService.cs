using System.Runtime.CompilerServices;
using System.Text.Json;

namespace KakaowyDoradca.Services;

public class OllamaService(HttpClient http)
{
    private const string Model = "gemma3:4b"; 
    public async IAsyncEnumerable<string> StreamAsync(
        string prompt, [EnumeratorCancellation] CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = JsonContent.Create(new
            {
                model = Model,
                messages = new[] { new { role = "user", content = prompt } },
                stream = true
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
}
