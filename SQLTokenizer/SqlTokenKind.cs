namespace SQLTokenizer;

public enum SqlTokenKind
{
    Keyword,
    Identifier,
    StringLiteral,
    Number,
    Star,
    Dot,
    Comma,
    Semicolon,
    Operator,
    OpenParen,
    CloseParen,
    EndOfFile
}