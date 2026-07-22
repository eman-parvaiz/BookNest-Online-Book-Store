using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data.Context;
using OnlineBookStore.Models.Entities;
using OnlineBookStore.Models.ViewModels;

namespace OnlineBookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        var orderAmountRows = await _context.Orders
            .GroupBy(o => o.Status)
            .Select(g => new
            {
                Status = g.Key,
                Amount = g.Sum(o => o.TotalAmount)
            })
            .ToListAsync();
        var orderAmountByStatus = orderAmountRows.Select(row => new ChartPointViewModel
        {
            Label = row.Status.ToString(),
            Value = row.Amount
        }).ToList();

        var booksByCategory = await _context.Books
            .Include(b => b.Category)
            .GroupBy(b => b.Category!.Name)
            .Select(g => new ChartPointViewModel
            {
                Label = g.Key,
                Value = g.Count()
            })
            .ToListAsync();

        var topSellingBooks = await _context.OrderItems
            .Include(i => i.Book)
            .GroupBy(i => i.Book!.Title)
            .Select(g => new ChartPointViewModel
            {
                Label = g.Key,
                Value = g.Sum(i => i.Quantity)
            })
            .OrderByDescending(x => x.Value)
            .Take(5)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            TotalBooks = await _context.Books.CountAsync(),
            TotalCustomers = customers.Count,
            TotalOrders = await _context.Orders.CountAsync(),
            TotalRevenue = await _context.Orders.Where(o => o.Status == OrderStatus.Completed).SumAsync(o => o.TotalAmount),
            OrderAmountByStatus = orderAmountByStatus,
            BooksByCategory = booksByCategory,
            TopSellingBooks = topSellingBooks
        };
        return View(model);
    }
}
