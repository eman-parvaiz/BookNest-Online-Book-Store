using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;
using OnlineBookStore.Models.ViewModels;

namespace OnlineBookStore.Web.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var model = new BookCatalogViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            Books = await QueryBooks(search, categoryId).ToListAsync()
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.BookId == id);
        return book == null ? NotFound() : View(book);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? term, int? categoryId)
    {
        var books = await QueryBooks(term, categoryId).ToListAsync();
        return PartialView("_BookCards", books);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> IsbnAvailable(string isbn, int? bookId)
    {
        var exists = await _context.Books.AnyAsync(b => b.ISBN == isbn && (!bookId.HasValue || b.BookId != bookId));
        return Json(new { available = !exists, message = exists ? "ISBN already exists." : "ISBN is available." });
    }

    private IQueryable<OnlineBookStore.Models.Entities.Book> QueryBooks(string? term, int? categoryId)
    {
        var query = _context.Books.Include(b => b.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(b => b.Title.Contains(term) || b.Author.Contains(term) || b.ISBN.Contains(term));
        }
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }
        return query.OrderBy(b => b.Title);
    }
}
