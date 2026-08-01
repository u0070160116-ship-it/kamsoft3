public record ParseResponse(
    string Status,
    int ProcessedCount,
    List<ParsedRow> Data
);