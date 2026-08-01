using System.Globalization;

using CsvHelper;

namespace Kamsoft3.Services;

public class CsvContentParser : IContentParser
{
    public PayloadType SupportedType => PayloadType.CSV;

    public List<ParsedRow> Parse(string rawContent)
    {
        using var reader = new StringReader(rawContent);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        if (!csv.Read())
        {
            return new List<ParsedRow>();
        }

        csv.ReadHeader();
        var headers = csv.HeaderRecord ?? Array.Empty<string>();

        var result = new List<ParsedRow>();
        while (csv.Read())
        {
            var lastName = GetField(csv, headers, "LastName");
            result.Add(new ParsedRow(Guid.NewGuid(), lastName));
        }
        return result;
    }

    private static string GetField(CsvReader csv, string[] headers, params string[] names)
    {
        var actualHeader = Array.Find(headers, header =>
            Array.Exists(names, name => string.Equals(header, name, StringComparison.OrdinalIgnoreCase)));

        return actualHeader is null ? string.Empty : csv.GetField(actualHeader) ?? string.Empty;
    }
}
