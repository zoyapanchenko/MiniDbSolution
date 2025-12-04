namespace MiniDb.Core;

public class TableRow
{
    public Dictionary<string, object?> Values { get; } = new();

    public object? this[string fieldName]
    {
        get => Values[fieldName];
        set => Values[fieldName] = value;
    }
}
