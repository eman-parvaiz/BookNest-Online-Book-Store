using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;

namespace OnlineBookStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books.Include(b => b.Category)
            .OrderByDescending(b => b.CreatedAt)
            .Take(8)
            .ToListAsync();
        return View(books);
    }

    public IActionResult Privacy() => View();

    public IActionResult AccessDenied() => View();

    public IActionResult Error()
    {
        _logger.LogError("Error page displayed for {Path}", HttpContext.Request.Path);
        return View();
    }

    public IActionResult StatusCode(int code)
    {
        ViewBag.Code = code;
        return code == 404 ? View("NotFound") : View();
    }
}
