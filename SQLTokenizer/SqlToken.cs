namespace SQLTokenizer;

public record SqlToken(
    SqlTokenKind Kind,
    string Text,
    Position Position,
    int Length
)
{
    public override string ToString()
    {
        return $$"""
                 SqlToken { Kind: {{Kind}}, Text: {{Text}}, Position: {{Position}}, Length: {{Length}} }
               """;
    }
}