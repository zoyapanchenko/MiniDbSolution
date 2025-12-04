using Microsoft.AspNetCore.Mvc;
using MiniDb.Web.Services;

namespace MiniDb.Web.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly DatabaseService _dbService;

        public DatabaseController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        // GET: /Database
        public IActionResult Index()
        {
            return View(_dbService);
        }
        [HttpPost]
        public IActionResult Delete(string dbName)
        {
            if (string.IsNullOrWhiteSpace(dbName))
                return RedirectToAction("Index");

            try
            {
                _dbService.DeleteDatabase(dbName);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to delete database: {ex.Message}");
            }

            return RedirectToAction("Index");
        }

        // GET: /Database/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Open(string dbName)
        {
            if (string.IsNullOrWhiteSpace(dbName))
                return RedirectToAction("Index");

            try
            {
                _dbService.LoadByName(dbName);
            }
            catch (Exception ex)
            {
                // Можна якось показати помилку, але поки просто вернемось на Index
                ModelState.AddModelError("", $"Failed to open database: {ex.Message}");
            }

            return RedirectToAction("Index");
        }

        // POST: /Database/Create
        [HttpPost]
        public IActionResult Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Database name cannot be empty.");
                return View();
            }

            _dbService.CreateNew(name);
            return RedirectToAction("Index");
        }
    }
}
