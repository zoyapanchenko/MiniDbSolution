using System.Text.Json;

namespace MiniDb.Core;

public class Database
{
    public string Name { get; }
    public List<Table> Tables { get; } = new();

    public Database(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Database name cannot be empty.", nameof(name));

        Name = name;
    }

    public Table CreateTable(string name, IEnumerable<FieldDefinition> fields)
    {
        if (Tables.Any(t => t.Name == name))
            throw new InvalidOperationException($"Table {name} already exists.");

        var table = new Table(name, fields);
        Tables.Add(table);
        return table;
    }

    public void DropTable(string name)
    {
        var table = Tables.SingleOrDefault(t => t.Name == name)
                    ?? throw new InvalidOperationException($"Table {name} not found.");
        Tables.Remove(table);
    }

    public Table GetTable(string name)
    {
        return Tables.SingleOrDefault(t => t.Name == name)
               ?? throw new InvalidOperationException($"Table {name} not found.");
    }

    // ----- ЗБЕРЕЖЕННЯ / ЗАВАНТАЖЕННЯ НА ДИСК -----

    public void SaveToFile(string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true
        };

        // серіалізуємо просту DTO-структуру, щоб уникнути проблем з приватними полями
        var dto = DatabaseDto.FromModel(this);
        var json = JsonSerializer.Serialize(dto, options);
        File.WriteAllText(filePath, json);
    }

    public static Database LoadFromFile(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions
        {
            IncludeFields = true
        };
        var dto = JsonSerializer.Deserialize<DatabaseDto>(json, options)
                  ?? throw new InvalidOperationException("Failed to deserialize database.");
        return dto.ToModel();
    }
    public void AddTable(Table table)
    {
        if (Tables.Any(t => t.Name == table.Name))
            throw new InvalidOperationException($"Table {table.Name} already exists.");
        Tables.Add(table);
    }

    // ВСПОМОГАТЕЛЬНЫЕ DTO-КЛАССЫ
    private class DatabaseDto
    {
        public string Name { get; set; } = "";
        public List<TableDto> Tables { get; set; } = new();

        public static DatabaseDto FromModel(Database db)
        {
            return new DatabaseDto
            {
                Name = db.Name,
                Tables = db.Tables.Select(TableDto.FromModel).ToList()
            };
        }

        public Database ToModel()
        {
            var db = new Database(Name);
            foreach (var t in Tables)
            {
                var table = t.ToModel();
                db.Tables.Add(table);
            }
            return db;
        }
    }

    private class TableDto
    {
        public string Name { get; set; } = "";
        public List<FieldDefinitionDto> Fields { get; set; } = new();
        public List<Dictionary<string, object?>> Rows { get; set; } = new();

        public static TableDto FromModel(Table table)
        {
            return new TableDto
            {
                Name = table.Name,
                Fields = table.Fields.Select(FieldDefinitionDto.FromModel).ToList(),
                Rows = table.Rows.Select(r => new Dictionary<string, object?>(r.Values)).ToList()
            };
        }

        public Table ToModel()
        {
            var fields = Fields.Select(f => f.ToModel()).ToList();
            var table = new Table(Name, fields);

            foreach (var rowDict in Rows)
            {
                table.CreateRow(rowDict);
            }

            return table;
        }
    }

    private class FieldDefinitionDto
    {
        public string Name { get; set; } = "";
        public FieldType Type { get; set; }

        public static FieldDefinitionDto FromModel(FieldDefinition f)
        {
            return new FieldDefinitionDto
            {
                Name = f.Name,
                Type = f.Type
            };
        }

        public FieldDefinition ToModel()
        {
            return new FieldDefinition(Name, Type);
        }
    }
}
