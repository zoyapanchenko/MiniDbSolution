namespace MiniDb.Core;

public class FieldDefinition
{
    public string Name { get; }
    public FieldType Type { get; }

    public FieldDefinition(string name, FieldType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Field name cannot be empty.", nameof(name));

        Name = name;
        Type = type;
    }
}
