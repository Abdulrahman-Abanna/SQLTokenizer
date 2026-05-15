public readonly struct Position(int Offset, int Line, int Column)
{
    public static Position Zero = new(0, 1, 1);
    public static Position From(int offset, int line, int column) => new(offset, line, column);

    public static  implicit operator Position((int offset, int line, int column) pos)
    {
        return new(pos.offset, pos.line, pos.column);
    }

    public override string ToString()
    {
        return $"Position(offset:{Offset}, line: {Line}, column: {Column})";
    }
}
