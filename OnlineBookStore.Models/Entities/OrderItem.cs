using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBookStore.Models.Entities;

public class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
    public Book? Book { get; set; }
}
