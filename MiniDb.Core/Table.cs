using System.Text;

namespace MiniDb.Core;

public class Table
{
    public string Name { get; }
    public List<FieldDefinition> Fields { get; } = new();
    public List<TableRow> Rows { get; } = new();

    public Table(string name, IEnumerable<FieldDefinition> fields)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Table name cannot be empty.", nameof(name));

        Name = name;
        Fields.AddRange(fields);
    }

    public TableRow CreateRow(Dictionary<string, object?> rawValues)
    {
        var row = new TableRow();

        foreach (var field in Fields)
        {
            rawValues.TryGetValue(field.Name, out var value);
            row[field.Name] = ValidateValue(field, value);
        }

        Rows.Add(row);
        return row;
    }

    public void UpdateRow(int index, Dictionary<string, object?> newValues)
    {
        if (index < 0 || index >= Rows.Count)
            throw new IndexOutOfRangeException("Row index out of range.");

        var existing = Rows[index];

        foreach (var field in Fields)
        {
            if (!newValues.ContainsKey(field.Name)) continue;

            var value = newValues[field.Name];
            existing[field.Name] = ValidateValue(field, value);
        }
    }

    private object? ValidateValue(FieldDefinition field, object? value)
    {
        switch (field.Type)
        {
            case FieldType.Integer:
                if (value is int) return value;
                if (int.TryParse(Convert.ToString(value), out var iv)) return iv;
                throw new ArgumentException($"Field {field.Name} expects integer.");

            case FieldType.Real:
                if (value is double or float or decimal) return Convert.ToDouble(value);
                if (double.TryParse(Convert.ToString(value), out var dv)) return dv;
                throw new ArgumentException($"Field {field.Name} expects real number.");

            case FieldType.Char:
                {
                    var s = Convert.ToString(value) ?? "";
                    if (s.Length == 1) return s[0];
                    throw new ArgumentException($"Field {field.Name} expects single character.");
                }

            case FieldType.String:
                return Convert.ToString(value) ?? "";

            case FieldType.HtmlFile:
                {
                    var path = Convert.ToString(value) ?? "";
                    if (!path.EndsWith(".html", StringComparison.OrdinalIgnoreCase) &&
                        !path.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ArgumentException($"Field {field.Name} expects path to .html file.");
                    }
                    return path;
                }

            case FieldType.StringInvl:
                {
                    var s = Convert.ToString(value) ?? "";
                    // мінімальна перевірка формату "X..Y"
                    if (!s.Contains(".."))
                        throw new ArgumentException($"Field {field.Name} expects interval like \"A..Z\".");
                    return s;
                }

            default:
                throw new NotSupportedException($"Unknown field type {field.Type}");
        }
    }

    // ПРОЕКЦІЯ: нова таблиця з обраними стовпцями
    public Table Project(string newName, IEnumerable<string> fieldNames)
    {
        var fieldSet = new HashSet<string>(fieldNames);
        var newFields = Fields.Where(f => fieldSet.Contains(f.Name)).ToList();

        var projected = new Table(newName, newFields);

        foreach (var row in Rows)
        {
            var values = new Dictionary<string, object?>();
            foreach (var f in newFields)
            {
                values[f.Name] = row.Values[f.Name];
            }
            projected.CreateRow(values);
        }

        return projected;
    }
}
