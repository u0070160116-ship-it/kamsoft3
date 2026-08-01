namespace Kamsoft3.Services;

public class ParserFactory
{
    private readonly Dictionary<PayloadType, IContentParser> _parsers;

    public ParserFactory(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers.ToDictionary(p => p.SupportedType);
    }

    public IContentParser GetParser(PayloadType type)
    {
        if (!_parsers.TryGetValue(type, out var parser))
        {
            throw new NotSupportedException($"Typ {type} nie jest obsługiwany.");
        }
        return parser;
    }
}
