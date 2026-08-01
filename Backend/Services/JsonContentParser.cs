using System.Text.Json;


namespace Kamsoft3.Services;

public class JsonContentParser : IContentParser
{
    public PayloadType SupportedType => PayloadType.INTERNAL_JSON;

    public List<ParsedRow> Parse(string rawContent)
    {
        using var doc = JsonDocument.Parse(rawContent);
        var result = new List<ParsedRow>();

        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Wewnętrzny JSON musi być tablicą obiektów.");
        }

        foreach (var element in doc.RootElement.EnumerateArray())
        {
            var properties = element.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.ToString());

            var lastName = properties.GetValueOrDefault("LastName") ?? "";
            result.Add(new ParsedRow(Guid.NewGuid(), lastName));
        }
        return result;
    }
}
