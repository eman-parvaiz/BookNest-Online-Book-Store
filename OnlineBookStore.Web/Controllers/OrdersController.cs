using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;
using OnlineBookStore.Models.Entities;

namespace OnlineBookStore.Web.Controllers;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var orders = await _context.Orders.Where(o => o.CustomerId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(o => o.OrderId == id && o.CustomerId == userId);
        return order == null ? NotFound() : View(order);
    }

    public async Task<IActionResult> Checkout()
    {
        var userId = _userManager.GetUserId(User);
        var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.CustomerId == userId);
        if (cart == null || !cart.CartItems.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }
        return View(cart);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Place()
    {
        var userId = _userManager.GetUserId(User)!;
        var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.CustomerId == userId);
        if (cart == null || !cart.CartItems.Any()) return RedirectToAction("Index", "Cart");

        foreach (var item in cart.CartItems)
        {
            if (item.Book == null || item.Quantity > item.Book.StockQuantity)
            {
                TempData["Error"] = $"{item.Book?.Title ?? "A book"} is out of stock.";
                return RedirectToAction("Index", "Cart");
            }
        }

        var order = new Order
        {
            CustomerId = userId,
            Status = OrderStatus.Pending,
            TotalAmount = cart.CartItems.Sum(i => i.Quantity * (i.Book?.Price ?? 0))
        };
        foreach (var item in cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem { BookId = item.BookId, Quantity = item.Quantity, UnitPrice = item.Book!.Price });
            item.Book.StockQuantity -= item.Quantity;
        }
        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = order.OrderId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);
        var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(o => o.OrderId == id && o.CustomerId == userId);
        if (order == null) return NotFound();
        if (order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Cancelled;
            foreach (var item in order.OrderItems)
            {
                if (item.Book != null) item.Book.StockQuantity += item.Quantity;
            }
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}
