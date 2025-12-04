using MiniDb.Core;
using Microsoft.Extensions.Hosting;

namespace MiniDb.Web.Services
{
    public class DatabaseService
    {
        private readonly string _dbFolder;

        public Database? CurrentDatabase { get; private set; }
        public string? CurrentPath { get; private set; }

        public bool HasDatabase => CurrentDatabase != null;

        public DatabaseService(IHostEnvironment env)
        {
            // Папка для всіх баз даних усередині проєкту
            _dbFolder = Path.Combine(env.ContentRootPath, "Databases");
            Directory.CreateDirectory(_dbFolder);
        }

        // Ім'я файлу для БД (ім'я = назва бази)
        private string GetPathForName(string name)
        {
            var safeName = name.Trim();
            // можна ще додати фільтр на недопустимі символи, але для лаби ок
            return Path.Combine(_dbFolder, safeName + ".mdbjson");
        }

        /// <summary>
        /// Список доступних баз (по імені = назва файлу без .mdbjson)
        /// </summary>
        public IEnumerable<string> ListDatabaseNames()
        {
            if (!Directory.Exists(_dbFolder))
                yield break;

            foreach (var file in Directory.EnumerateFiles(_dbFolder, "*.mdbjson"))
            {
                yield return Path.GetFileNameWithoutExtension(file);
            }
        }
        public void DeleteDatabase(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Database name cannot be empty.", nameof(name));

            var path = GetPathForName(name);

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            // Якщо видалили поточну базу — скидаємо стан
            if (CurrentDatabase != null && string.Equals(CurrentDatabase.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                CurrentDatabase = null;
                CurrentPath = null;
            }
        }

        public void CreateNew(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Database name cannot be empty.", nameof(name));

            var path = GetPathForName(name);

            CurrentDatabase = new Database(name);
            CurrentPath = path;

            // одразу зберігаємо нову порожню базу на диск
            CurrentDatabase.SaveToFile(CurrentPath);
        }

        public void LoadByName(string name)
        {
            var path = GetPathForName(name);
            if (!File.Exists(path))
                throw new FileNotFoundException("Database file not found.", path);

            CurrentDatabase = Database.LoadFromFile(path);
            CurrentPath = path;
        }

        public void LoadFromFile(string path)
        {
            CurrentDatabase = Database.LoadFromFile(path);
            CurrentPath = path;
        }

        public void Save(string? path = null)
        {
            if (CurrentDatabase == null)
                throw new InvalidOperationException("No database to save.");

            if (!string.IsNullOrWhiteSpace(path))
                CurrentPath = path;

            if (CurrentPath == null)
                throw new InvalidOperationException("No path specified for saving database.");

            CurrentDatabase.SaveToFile(CurrentPath);
        }
    }
}
