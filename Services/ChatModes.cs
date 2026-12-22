namespace KakaowyDoradca.Services;

public record ChatMode(string Id, string Label, string Placeholder, string Task);

public static class ChatModes
{
    public static readonly IReadOnlyList<ChatMode> All =
    [
        new("dobierz", "Dobierz czekoladę", "np. deszczowy wieczór z książką i kawą",
            "Zaproponuj 3 rodzaje czekolady (pochodzenie ziarna, nuty smakowe, dodatki) pasujące do opisu."),
        new("przepis", "Przepis", "np. mam jajka, masło i śmietankę",
            "Podaj jeden przepis z czekoladą: nazwa, czas, składniki z ilościami, kroki."),
        new("polacz", "Połącz smaki", "np. maliny albo zielona herbata",
            "Zaproponuj, z czym połączyć czekoladę i podany produkt lub napój. Krótko uzasadnij każde połączenie."),
        new("degustacja", "Plan degustacji", "np. wieczór dla czterech osób, lubimy owocowe nuty",
            "Ułóż plan degustacji 4 czekolad od najłagodniejszej do najintensywniejszej: styl lub pochodzenie, na co zwrócić uwagę (wygląd, zapach, trzask, smak, finisz) oraz czym neutralizować podniebienie."),
        new("zamiennik", "Zamienniki składników", "np. nie mam gorzkiej czekolady do brownie",
            "Podaj do 4 zamienników wskazanego składnika w wypiekach i deserach z czekoladą lub kakao, z proporcjami oraz wpływem na smak i konsystencję."),
        new("pytanie", "Pytanie o czekoladę", "np. dlaczego czekolada bieleje?",
            "Odpowiedz rzeczowo i zwięźle na pytanie o czekoladę i kakao.")
    ];

    public static ChatMode? Find(string? id) =>
        All.FirstOrDefault(mode => string.Equals(mode.Id, id, StringComparison.Ordinal));
}
