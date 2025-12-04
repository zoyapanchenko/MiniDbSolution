using Microsoft.AspNetCore.Mvc;
using MiniDb.Core;
using MiniDb.Web.Services;

namespace MiniDb.Web.Controllers
{
    public class TablesController : Controller
    {
        private readonly DatabaseService _dbService;

        public TablesController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        private Database? Db => _dbService.CurrentDatabase;

        // GET: /Tables/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (Db == null)
            {
                return RedirectToAction("Index", "Database");
            }

            // просто повертаємо форму
            return View();
        }

        // POST: /Tables/Create
        [HttpPost]
        public IActionResult Create(string name, string[] fieldNames, string[] fieldTypes)
        {
            if (Db == null)
            {
                return RedirectToAction("Index", "Database");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Table name cannot be empty.");
            }

            if (fieldNames == null || fieldTypes == null || fieldNames.Length == 0)
            {
                ModelState.AddModelError("", "At least one field is required.");
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            // Формуємо список FieldDefinition
            var fields = new List<FieldDefinition>();

            for (int i = 0; i < fieldNames.Length; i++)
            {
                var fname = fieldNames[i]?.Trim();
                var ftypeStr = i < fieldTypes.Length ? fieldTypes[i] : null;

                if (string.IsNullOrWhiteSpace(fname))
                    continue; // пропускаємо порожні рядки

                if (string.IsNullOrWhiteSpace(ftypeStr) ||
                    !Enum.TryParse<FieldType>(ftypeStr, out var ftype))
                {
                    ModelState.AddModelError("", $"Invalid type for field '{fname}'.");
                    return View();
                }

                fields.Add(new FieldDefinition(fname, ftype));
            }

            if (fields.Count == 0)
            {
                ModelState.AddModelError("", "Table must have at least one valid field.");
                return View();
            }

            try
            {
                Db.CreateTable(name, fields);
                _dbService.Save();

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to create table: {ex.Message}");
                return View();
            }

            return RedirectToAction("Index", "Database");
        }

        // GET: /Tables/Details?name=Products
        [HttpGet]
        public IActionResult Details(string name)
        {
            if (Db == null)
            {
                return RedirectToAction("Index", "Database");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectToAction("Index", "Database");
            }

            try
            {
                var table = Db.GetTable(name);
                return View(table);
            }
            catch
            {
                return RedirectToAction("Index", "Database");
            }
        }
        // GET: /Tables/AddRow?name=Products
        [HttpGet]
        public IActionResult AddRow(string name)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            try
            {
                var table = Db.GetTable(name);
                return View(table);
            }
            catch
            {
                return RedirectToAction("Index", "Database");
            }
        }
        // POST: /Tables/AddRow
        [HttpPost]
        public IActionResult AddRow(string name, string[] fieldNames, string[] fieldValues)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);

            var values = new Dictionary<string, object?>();

            for (int i = 0; i < fieldNames.Length; i++)
            {
                var fname = fieldNames[i];
                var fval = i < fieldValues.Length ? fieldValues[i] : null;

                // порожній текст → null
                if (string.IsNullOrEmpty(fval))
                    values[fname] = null;
                else
                    values[fname] = fval;
            }

            try
            {
                table.CreateRow(values);
                _dbService.Save();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to add row: {ex.Message}");
                return View(table); // покажемо помилку на формі
            }

            return RedirectToAction("Details", new { name });
        }
        // GET: /Tables/EditRow?name=Products&index=0
        [HttpGet]
        public IActionResult EditRow(string name, int index)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);

            if (index < 0 || index >= table.Rows.Count)
                return RedirectToAction("Details", new { name });

            var row = table.Rows[index];

            // Ми передамо таблицю як модель, а індекс — через ViewBag
            ViewBag.RowIndex = index;
            ViewBag.Row = row;

            return View(table);
        }
        // POST: /Tables/EditRow
        [HttpPost]
        public IActionResult EditRow(string name, int index, string[] fieldNames, string[] fieldValues)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);

            if (index < 0 || index >= table.Rows.Count)
                return RedirectToAction("Details", new { name });

            var values = new Dictionary<string, object?>();

            for (int i = 0; i < fieldNames.Length; i++)
            {
                var fname = fieldNames[i];
                var fval = i < fieldValues.Length ? fieldValues[i] : null;

                if (string.IsNullOrEmpty(fval))
                    values[fname] = null;
                else
                    values[fname] = fval;
            }

            try
            {
                table.UpdateRow(index, values);
                _dbService.Save();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to edit row: {ex.Message}");

                // Потрібно заповнити ViewBag, як у GET
                ViewBag.RowIndex = index;
                ViewBag.Row = table.Rows[index];

                return View(table);
            }

            return RedirectToAction("Details", new { name });
        }
        [HttpPost]
        public IActionResult Delete(string name)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            try
            {
                Db.DropTable(name);
                _dbService.Save();
            }
            catch (Exception ex)
            {
                // Можна колись додати показ помилки, але поки просто повернемося
                // або можна передати tempdata/ModelState, якщо хочеш.
            }

            return RedirectToAction("Index", "Database");
        }

        // POST: /Tables/DeleteRow
        [HttpPost]
        public IActionResult DeleteRow(string name, int index)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);

            if (index < 0 || index >= table.Rows.Count)
                return RedirectToAction("Details", new { name });

            table.Rows.RemoveAt(index);
            _dbService.Save();

            return RedirectToAction("Details", new { name });
        }
        // GET: /Tables/Projection?name=Products
        [HttpGet]
        public IActionResult Projection(string name)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);
            return View(table);
        }
        // POST: /Tables/Projection
        [HttpPost]
        public IActionResult Projection(string name, string newTableName, string[] selectedFields)
        {
            if (Db == null)
                return RedirectToAction("Index", "Database");

            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index", "Database");

            var table = Db.GetTable(name);

            if (string.IsNullOrWhiteSpace(newTableName))
            {
                ModelState.AddModelError("", "New table name cannot be empty.");
                return View(table);
            }

            if (selectedFields == null || selectedFields.Length == 0)
            {
                ModelState.AddModelError("", "Select at least one field.");
                return View(table);
            }

            try
            {
                var projected = table.Project(newTableName, selectedFields);
                Db.AddTable(projected);
                _dbService.Save();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to create projection: {ex.Message}");
                return View(table);
            }

            return RedirectToAction("Details", new { name = newTableName });
        }

    }
}
