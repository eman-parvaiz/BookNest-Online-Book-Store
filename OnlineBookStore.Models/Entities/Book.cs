using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities;

public class Book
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
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [StringLength(600)]
    public string? CoverImageUrl { get; set; }

    [DataType(DataType.Date)]
    public DateTime PublishedDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
