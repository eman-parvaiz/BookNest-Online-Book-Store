using OnlineBookStore.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Models.ViewModels;

public class BookCatalogViewModel
{
    public IEnumerable<Book> Books { get; set; } = new List<Book>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
}

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public IEnumerable<ChartPointViewModel> OrderAmountByStatus { get; set; } = new List<ChartPointViewModel>();
    public IEnumerable<ChartPointViewModel> BooksByCategory { get; set; } = new List<ChartPointViewModel>();
    public IEnumerable<ChartPointViewModel> TopSellingBooks { get; set; } = new List<ChartPointViewModel>();
}

public class ChartPointViewModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class BookFormViewModel
{
    public int BookId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [Required, StringLength(1500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [StringLength(600)]
    public string? CoverImageUrl { get; set; }

    [DataType(DataType.Date)]
    public DateTime PublishedDate { get; set; } = DateTime.Today;

    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
}

public class CartViewModel
{
    public IEnumerable<CartItem> Items { get; set; } = new List<CartItem>();
    public decimal Total => Items.Sum(i => (i.Book?.Price ?? 0) * i.Quantity);
}
