namespace KakaowyDoradca.Services;

public class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "gemma3:4b";
    public int TimeoutMinutes { get; set; } = 5;
    public double Temperature { get; set; } = 0.7;
    public int MaxTokens { get; set; } = 700;
    public string KeepAlive { get; set; } = "10m";
}
