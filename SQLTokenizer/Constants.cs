namespace SQLTokenizer;

public static class Constants
{
    public static HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "SELECT",
        "FROM",
        "WHERE",
        "INSERT",
        "UPDATE",
        "DELETE",
        "JOIN",
        "GROUP",
        "ORDER",
        "LIMIT",
        "OFFSET",
        "UNION",
        "DISTINCT",
        "ON",
        "AS",
        "CASE",
        "WHEN",
        "THEN",
        "BY"
    };
    
    public static SqlTokenKind ClassifyText(string val) 
    {
        return Keywords.Contains(val) ? SqlTokenKind.Keyword : SqlTokenKind.Identifier;
    }
}