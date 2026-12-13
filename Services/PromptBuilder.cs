using KakaowyDoradca.Models;

namespace KakaowyDoradca.Services;

public static class PromptBuilder
{
    public static string Build(AskRequest request)
    {
        var task = request.Mode switch
        {
            "dobierz" => "Zaproponuj 3 rodzaje czekolady (pochodzenie ziarna, nuty smakowe, dodatki) pasujące do opisu.",
            "przepis" => "Podaj jeden przepis z czekoladą: nazwa, czas, składniki z ilościami, kroki.",
            "polacz" => "Zaproponuj, z czym połączyć czekoladę i podany produkt lub napój. Krótko uzasadnij każde połączenie.",
            _ => "Odpowiedz rzeczowo i zwięźle na pytanie o czekoladę i kakao."
        };

        return $"""
            Jesteś doświadczonym czekoladnikiem. Odpowiadaj po polsku, zwykłym tekstem
            bez znaczników Markdown, maksymalnie 200 słów.
            Ulubiona zawartość kakao użytkownika: {Math.Clamp(request.Cocoa, 30, 100)}%.
            Zadanie: {task}
            Tekst użytkownika: {request.Text}
            """;
    }
}
