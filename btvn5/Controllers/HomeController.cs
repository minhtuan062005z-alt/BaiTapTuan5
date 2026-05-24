using btvn5.Data;
using btvn5.Models;
using btvn5.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace btvn5.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookDbContext _db;

        public HomeController(BookDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            var counts = await _db.Books
                .AsNoTracking()
                .GroupBy(b => b.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

            var booksQuery = _db.Books.AsNoTracking().OrderBy(b => b.Id).AsQueryable();
            if (categoryId is not null) booksQuery = booksQuery.Where(b => b.CategoryId == categoryId.Value);
            var books = await booksQuery.ToListAsync();

            var vm = new HomeIndexVm
            {
                Categories = categories,
                CategoryCounts = counts,
                SelectedCategoryId = categoryId,
                Books = books
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            if (book is null) return NotFound();

            ViewData["Title"] = "Chi tiết cuốn sách";
            ViewData["Categories"] = await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync();
            return View(book);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
