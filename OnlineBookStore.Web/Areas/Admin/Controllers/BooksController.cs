using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;
using OnlineBookStore.Models.Entities;
using OnlineBookStore.Models.ViewModels;

namespace OnlineBookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Books.Include(b => b.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search) || b.ISBN.Contains(search));
        }
        ViewBag.Search = search;
        return View(await query.OrderBy(b => b.Title).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        return View("Form", new BookFormViewModel { Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync() });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookFormViewModel model)
    {
        if (await _context.Books.AnyAsync(b => b.ISBN == model.ISBN)) ModelState.AddModelError(nameof(model.ISBN), "ISBN already exists.");
        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("Form", model);
        }
        _context.Books.Add(ToBook(model));
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();
        return View("Form", new BookFormViewModel
        {
            BookId = book.BookId,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            CategoryId = book.CategoryId,
            Description = book.Description,
            Price = book.Price,
            StockQuantity = book.StockQuantity,
            CoverImageUrl = book.CoverImageUrl,
            PublishedDate = book.PublishedDate,
            Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookFormViewModel model)
    {
        if (await _context.Books.AnyAsync(b => b.ISBN == model.ISBN && b.BookId != model.BookId)) ModelState.AddModelError(nameof(model.ISBN), "ISBN already exists.");
        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("Form", model);
        }
        var book = await _context.Books.FindAsync(model.BookId);
        if (book == null) return NotFound();
        book.Title = model.Title;
        book.Author = model.Author;
        book.ISBN = model.ISBN;
        book.CategoryId = model.CategoryId;
        book.Description = model.Description;
        book.Price = model.Price;
        book.StockQuantity = model.StockQuantity;
        book.CoverImageUrl = model.CoverImageUrl;
        book.PublishedDate = model.PublishedDate;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private static Book ToBook(BookFormViewModel model) => new()
    {
        Title = model.Title,
        Author = model.Author,
        ISBN = model.ISBN,
        CategoryId = model.CategoryId,
        Description = model.Description,
        Price = model.Price,
        StockQuantity = model.StockQuantity,
        CoverImageUrl = model.CoverImageUrl,
        PublishedDate = model.PublishedDate
    };
}
