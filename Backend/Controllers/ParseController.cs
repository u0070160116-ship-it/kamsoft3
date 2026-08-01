using Kamsoft3.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;

namespace Kamsoft3.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ContentParserController : ControllerBase
{
    private readonly ParserFactory _parserFactory;

    // Kontener IoC automatycznie wstrzykuje tutaj naszą fabrykę
    public ContentParserController(ParserFactory parserFactory)
    {
        _parserFactory = parserFactory;
    }

    // Nadpisujemy trasę metody POST, aby dokładnie odpowiadała wymaganiom zadania
    [HttpPost("/api/v1/parse-content")]
    [Consumes("application/json")] // Wymusza nagłówek Content-Type: application/json
    public IActionResult ParseContent([FromBody] ParseRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest(new { Error = "Niepoprawne żądanie lub brak zawartości 'content'." });
        }

        if (!Enum.IsDefined(typeof(PayloadType), request.Type))
        {
            return BadRequest(new { Error = $"Typ '{request.Type}' nie jest obsługiwany." });
        }

        try
        {
            // Dekodowanie danych z Base64 do czystego tekstu string
            string decodedContent;
            try
            {
                var base64Bytes = Convert.FromBase64String(request.Content);
                decodedContent = Encoding.UTF8.GetString(base64Bytes);
            }
            catch (FormatException)
            {
                return BadRequest(new { Error = "Zawartość pola 'content' nie jest poprawnym ciągiem Base64." });
            }

            // Wybór parsera i procesowanie danych
            var parser = _parserFactory.GetParser(request.Type);
            List<ParsedRow> parsedData = parser.Parse(decodedContent);

            // Zwrócenie ujednoliconego kontraktu odpowiedzi
            var response = new ParseResponse(
                Status: "Success",
                ProcessedCount: parsedData.Count,
                Data: parsedData
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = $"Błąd przetwarzania danych: {ex.Message}" });
        }
    }
}