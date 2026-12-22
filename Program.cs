using System.Threading.RateLimiting;
using KakaowyDoradca.Models;
using KakaowyDoradca.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection(OllamaOptions.SectionName));

builder.Services.AddHttpClient<OllamaService>((provider, client) =>
{
    var settings = provider.GetRequiredService<IOptions<OllamaOptions>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromMinutes(settings.TimeoutMinutes);
});

var requestsPerMinute = builder.Configuration.GetValue("App:RequestsPerMinute", 20);

builder.Services.AddRateLimiter(limiter =>
{
    limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    limiter.AddPolicy("ask", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = requestsPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    limiter.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Za dużo zapytań. Poczekaj chwilę i spróbuj ponownie.", token);
    };
});

var app = builder.Build();

<<<<<<< HEAD
app.UseDefaultFiles();
=======
app.UseDefaultFiles();   
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
app.UseStaticFiles();
app.UseRateLimiter();

app.MapGet("/api/modes", () => ChatModes.All.Select(mode => new { mode.Id, mode.Label, mode.Placeholder }));

app.MapGet("/api/health", async (OllamaService ollama, CancellationToken token) =>
    Results.Ok(await ollama.GetStatusAsync(token)));

app.MapPost("/api/ask", async (AskRequest request, OllamaService ollama, HttpContext context) =>
{
    context.Response.ContentType = "text/plain; charset=utf-8";

    var mode = ChatModes.Find(request.Mode);
    if (mode is null)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Nieznany tryb.");
        return;
    }

    if (string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > 1000)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Wpisz od 1 do 1000 znaków.");
        return;
    }

    try
    {
        var messages = PromptBuilder.Build(request, mode);
        await foreach (var part in ollama.StreamAsync(messages, context.RequestAborted))
        {
            await context.Response.WriteAsync(part, context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
        }
    }
    catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
    {
<<<<<<< HEAD
=======
    
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Błąd podczas rozmowy z Ollama");
        if (!context.Response.HasStarted) context.Response.StatusCode = 502;
        await context.Response.WriteAsync(
            "\nNie udało się uzyskać odpowiedzi. Sprawdź, czy Ollama działa, i zajrzyj do terminala.");
    }
}).RequireRateLimiting("ask");

<<<<<<< HEAD
app.Run(builder.Configuration["App:Url"] ?? "http://localhost:5080");
=======
app.Run("http://localhost:5080");

>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
