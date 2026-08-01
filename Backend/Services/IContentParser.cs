public interface IContentParser
{
    PayloadType SupportedType { get; }  
    List<ParsedRow> Parse(string rawContent); 
}