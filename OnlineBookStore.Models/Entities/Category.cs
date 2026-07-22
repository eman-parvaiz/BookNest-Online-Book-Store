using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Models.Entities;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
