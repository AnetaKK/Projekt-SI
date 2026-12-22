namespace KakaowyDoradca.Models;

public record HistoryTurn(string Question, string Answer);

public record AskRequest(string Mode, string Text, int Cocoa, List<HistoryTurn>? History = null);
