using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;
using OnlineBookStore.Models.Entities;
using OnlineBookStore.Models.ViewModels;

namespace OnlineBookStore.Web.Controllers;

[Authorize(Roles = "Customer")]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var cart = await GetCartAsync();
        var items = await _context.CartItems.Include(i => i.Book).Where(i => i.CartId == cart.CartId).ToListAsync();
        return View(new CartViewModel { Items = items });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId, int quantity = 1)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null) return Json(new { success = false, message = "Book not found." });
        if (book.StockQuantity < quantity) return Json(new { success = false, message = "Not enough stock." });

        var cart = await GetCartAsync();
        var item = await _context.CartItems.FirstOrDefaultAsync(i => i.CartId == cart.CartId && i.BookId == bookId);
        if (item == null)
        {
            _context.CartItems.Add(new CartItem { CartId = cart.CartId, BookId = bookId, Quantity = quantity });
        }
        else
        {
            item.Quantity = Math.Min(item.Quantity + quantity, book.StockQuantity);
        }
        await _context.SaveChangesAsync();
        return Json(await CartJson("Added to cart."));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity)
    {
        var item = await _context.CartItems.Include(i => i.Book).FirstOrDefaultAsync(i => i.CartItemId == cartItemId);
        if (item == null) return Json(new { success = false, message = "Cart item not found." });
        item.Quantity = Math.Clamp(quantity, 1, item.Book?.StockQuantity ?? 1);
        await _context.SaveChangesAsync();
        return Json(await CartJson("Cart updated."));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var item = await _context.CartItems.FindAsync(cartItemId);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
        return Json(await CartJson("Item removed."));
    }

    private async Task<Cart> GetCartAsync()
    {
        var userId = _userManager.GetUserId(User)!;
        var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CustomerId == userId);
        if (cart != null) return cart;
        cart = new Cart { CustomerId = userId };
        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
        return cart;
    }

    private async Task<object> CartJson(string message)
    {
        var cart = await GetCartAsync();
        var items = await _context.CartItems.Include(i => i.Book).Where(i => i.CartId == cart.CartId).ToListAsync();
        return new
        {
            success = true,
            message,
            count = items.Sum(i => i.Quantity),
            total = items.Sum(i => (i.Book?.Price ?? 0) * i.Quantity).ToString("C")
        };
    }
}
