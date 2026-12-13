using KakaowyDoradca.Models;
using KakaowyDoradca.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<OllamaService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
    client.Timeout = TimeSpan.FromMinutes(5);
});

var app = builder.Build();

app.UseDefaultFiles();   // "/" otwiera wwwroot/index.html
app.UseStaticFiles();

app.MapPost("/api/ask", async (AskRequest request, OllamaService ollama, HttpContext context) =>
{
    context.Response.ContentType = "text/plain; charset=utf-8";

    if (string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > 1000)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Wpisz od 1 do 1000 znaków.");
        return;
    }

    try
    {
        var prompt = PromptBuilder.Build(request);
        await foreach (var part in ollama.StreamAsync(prompt, context.RequestAborted))
        {
            await context.Response.WriteAsync(part, context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
        }
    }
    catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
    {
        // Użytkownik kliknął "Zatrzymaj" albo zamknął stronę.
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Błąd podczas rozmowy z Ollama");
        if (!context.Response.HasStarted) context.Response.StatusCode = 502;
        await context.Response.WriteAsync(
            "\nNie udało się uzyskać odpowiedzi. Sprawdź, czy Ollama działa, i zajrzyj do terminala.");
    }
});

app.Run("http://localhost:5080");
