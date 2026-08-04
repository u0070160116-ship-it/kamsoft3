# Kamsoft3

Projekt ASP.NET Core z dwoma klientami konsolowymi: `ClientCsv` i `ClientJson`.

## STRUKTURA KATALOGÓW

1. `Backend/` - aplikacja webowa ASP.NET Core, z udostępnionym enpointem.
2. `ClientCsv/` - klient konsolowy wysyłający żądanie z danymi typu `CSV`.
3. `ClientJson/` - klient konsolowy wysyłający żądanie z danymi typu `INTERNAL_JSON`.

## KOLEJNOŚĆ URUCHOMIENIA APLIKACJI

1. backend;
2. w dowolnej kolejności: klient CSV oraz klient JSON.

## URUCHOMIENIE BACKENDU

1. otwarcie terminala ( powershell )
2. zbudowanie projektu z poziomu katalogu `Backend/`:
    -> dotnet build
3. uruchomienie aplikacji:
    -> dotnet run
4. Backend nasłuchuje domyślnie na adresach:
    - `https://localhost:7777`
    - `http://localhost:5000`
5. Adres endpointu (POST):  
    - `https://localhost:7777/api/v1/parse-content`

## URUCHOMIENIE KLIENTA

1. otwarcie nowej instancji terminala ( powershell )
2. zbudowanie projektu z poziomu katalogu `ClientCsv/` lub `ClientJson/`:
    -> dotnet build
3. uruchomienie aplikacji:
    -> dotnet run

## PRZYKŁADOWE ŻĄDANIE

Przykład body JSON, wysyłanego do endpointu:

```json
{
  "type": "CSV",
  "content": "TGFzdE5hbWUKTm93YWtCb3R0bw=="
}
```
Gdzie `content` to zawartość zakodowana Base64, a `type` to jeden z:

1. `CSV`
2. `INTERNAL_JSON`

## MODELE DANYCH (BACKEND)

1. `ParseRequest` z polami `Type` i `Content`
2. `ParseResponse` z polami `Status`, `ProcessedCount` i `Data`


