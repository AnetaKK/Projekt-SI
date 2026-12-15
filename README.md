# Kakaowy doradca

Aplikacja webowa w ASP.NET Core, która doradza w sprawach czekolady i kakao. Odpowiedzi generuje lokalny model AI przez Ollamę, więc nie trzeba żadnego klucza API.

## Wymagania

- .NET SDK 11
- Ollama (https://ollama.com/download)
- Git

## Uruchomienie

1. Pobierz projekt:

```bash
git clone https://github.com/AnetaKK/Projekt-SI.git
cd Projekt-SI
```

2. Pobierz model (jednorazowo):

```bash
ollama pull gemma3:4b
```

3. Upewnij się, że Ollama działa. Na Windowsie i macOS startuje sama po instalacji. Na Linuxie uruchom w osobnym terminalu:

```bash
ollama serve
```

4. Uruchom aplikację:

```bash
dotnet run --no-launch-profile
```

5. Otwórz w przeglądarce: http://localhost:5080

Zatrzymanie aplikacji: `Ctrl+C` w terminalu.

## Najczęstsze problemy

- **"Nie udało się uzyskać odpowiedzi"** - Ollama nie działa albo brakuje modelu. Sprawdź `ollama list`, czy jest `gemma3:4b`.
- **Pierwsza odpowiedź trwa długo** - Ollama ładuje model do pamięci, kolejne odpowiedzi są szybsze.
- **Błąd o wersji .NET** - zainstaluj .NET 11 SDK (sprawdź wersję: `dotnet --version`).
- **Port 5080 zajęty** - zmień adres w ostatniej linii `Program.cs`.
