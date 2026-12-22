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

<<<<<<< HEAD
## Funkcje

- Sześć trybów: dobór czekolady, przepis, łączenie smaków, plan degustacji, zamienniki składników i pytanie ogólne.
- Odpowiedzi strumieniowane na żywo, z możliwością zatrzymania i skopiowania.
- Opcjonalny kontekst: model widzi 3 ostatnie odpowiedzi z historii.
- Historia w przeglądarce (do 20 wpisów): ulubione, ponowne użycie zapytania, usuwanie pojedynczych wpisów i eksport do pliku `.txt`.
- Zapamiętywanie ustawień (tryb, zawartość kakao, kontekst) oraz skrót Ctrl + Enter do wysyłania.
- Wskaźnik stanu Ollamy i modelu (`/api/health`), limit zapytań na adres IP.

## Konfiguracja

Ustawienia są w `appsettings.json`:

| Klucz | Domyślnie | Opis |
|---|---|---|
| `App:Url` | `http://localhost:5080` | adres, na którym działa aplikacja |
| `App:RequestsPerMinute` | `20` | limit zapytań na minutę z jednego adresu IP |
| `Ollama:BaseUrl` | `http://localhost:11434` | adres serwera Ollama |
| `Ollama:Model` | `gemma3:4b` | używany model |
| `Ollama:TimeoutMinutes` | `5` | maksymalny czas odpowiedzi |
| `Ollama:Temperature` | `0.7` | kreatywność odpowiedzi |
| `Ollama:MaxTokens` | `700` | maksymalna długość odpowiedzi |
| `Ollama:KeepAlive` | `10m` | jak długo model zostaje w pamięci |

Każdą wartość można nadpisać zmienną środowiskową, np. `Ollama__Model=llama3.2:3b`.

## API

- `GET /api/modes` - lista trybów (id, nazwa, podpowiedź).
- `GET /api/health` - stan Ollamy i informacja, czy model jest pobrany.
- `POST /api/ask` - pola `mode`, `text`, `cocoa` i opcjonalnie `history`; odpowiedź jest strumieniem tekstu.

=======
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
## Najczęstsze problemy

- **"Nie udało się uzyskać odpowiedzi"** - Ollama nie działa albo brakuje modelu. Sprawdź `ollama list`, czy jest `gemma3:4b`.
- **Pierwsza odpowiedź trwa długo** - Ollama ładuje model do pamięci, kolejne odpowiedzi są szybsze.
- **Błąd o wersji .NET** - zainstaluj .NET 11 SDK (sprawdź wersję: `dotnet --version`).
<<<<<<< HEAD
- **Port 5080 zajęty** - zmień `App:Url` w `appsettings.json`.
- **Błąd 429** - przekroczono limit zapytań, poczekaj minutę lub zwiększ `App:RequestsPerMinute`.
=======
- **Port 5080 zajęty** - zmień adres w ostatniej linii `Program.cs`.
>>>>>>> 1993522000291b8cbadaf4052e6091ea677f942c
