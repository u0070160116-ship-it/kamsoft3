using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

Console.WriteLine("=== URUCHAMIANIE KLIENTA INTERNAL_JSON ===");

// Przygotowanie danych wejściowych w formacie JSON: nazwisko
string rawJson = """
[
  {
    "LastName": "Zieliński"
  },
  {
    "LastName": "Wiśniewska"
  }
]
""";

byte[] bytes = Encoding.UTF8.GetBytes(rawJson);
string base64Content = Convert.ToBase64String(bytes);

var payload = new { type = "INTERNAL_JSON", content = base64Content };

using var httpClient = new HttpClient();
string url = "https://localhost:7777/api/v1/parse-content";

try
{
    var response = await httpClient.PostAsJsonAsync(url, payload);
    if (response.IsSuccessStatusCode)
    {
        string jsonResult = await response.Content.ReadAsStringAsync();
        Console.WriteLine("\n[Odpowiedź API dla INTERNAL_JSON]:\n" + jsonResult);
    }
    else
    {
        Console.WriteLine($"\n[Błąd]: {response.StatusCode}");
    }
}
catch (Exception ex) { Console.WriteLine($"\n[Błąd połączenia]: {ex.Message}"); }

Console.ReadKey();
