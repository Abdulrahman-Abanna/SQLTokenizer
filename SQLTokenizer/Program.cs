// SELECT * FROM users WHERE id = 1;
// SELECT id,_name_ FROM users WHERE id=1;

/*

SELECT name,

startPos = 0
col = 1
pos 9
7, 9

*/

using SQLTokenizer;

Console.WriteLine();
const string sql = "SELECT id,name FROM users WHERE id=1;";
SqlTokenizer.Tokenize(sql);

public static class SqlTokenizer
{
    private static int line = 1;
    private static int column = 0;
    private static int position = 0;

    public static IEnumerable<SqlToken> Tokenize(string sql)
    {
        while (position < sql.Length)
        {
            char current = sql[position]; //7

            if (char.IsLetter(current) || current == '_')
            {
                var token = ReadKeywordOrIdentifier(sql);
                Console.WriteLine(token);
            }

            if (char.IsDigit(current))
            {
                var token = ReadNumber(sql);
                Console.WriteLine(token);
            }
            //space
            if (current == ' ')
            {
                position++;
                column++;
            }
            // comma
           if (current == ';')
             {
                 var token =ReadComma(sql);
                 Console.WriteLine(token);
             }
             // star
           if (current == '*')
             {
                 var token =ReadStar(sql);
                 Console.WriteLine(token);
             }

            position++;
        }

        return [];
    }

    private static SqlToken Read(
        string sql,
        Predicate<char> predicate,
        Func<string, Position, int, SqlToken> builder
    )
    {
        int startPosition = position;
        int startLine = line;
        int startColumn = column + 1;

        while (position < sql.Length)
        {
            char current = sql[position];
            if (predicate(current))
            {
                position++;
                column++;
            }
            else
            {
                break;
            }
        }

        int length = position - startPosition; // 9 - 7
        string text = sql.Substring(startPosition, length);
        var pos = (offset: startPosition, line: startLine, column: startColumn);
        var token = builder.Invoke(text, pos, length);
        return token;
    }

    private static SqlToken ReadKeywordOrIdentifier(string sql)
    {
        return Read(sql,
            current => char.IsLetterOrDigit(current) || current == '_',
            (text, pos, length)
                => new SqlToken(Constants.ClassifyText(text), text, pos, length));
    }

    private static SqlToken ReadNumber(string sql)
    {
        return Read(
            sql,
            char.IsDigit,
            (text, pos, length) => new SqlToken(SqlTokenKind.Number, text, pos, length)
        );
    }

    // ';'
    private static SqlToken ReadComma(string sql)
    {
        return Read(
            sql,
            comma => comma == ';',
            (text, pos, length) => new SqlToken(SqlTokenKind.Comma, text, pos, length)
        );
    }
    // '*'
    private static SqlToken ReadComma(string sql)
    {
        return Read(
            sql,
            star => star == '*',
            (text, pos, length) => new SqlToken(SqlTokenKind.Star, text, pos, length)
        );
    }
}