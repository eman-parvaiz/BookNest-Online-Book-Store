using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Models.Entities;

namespace OnlineBookStore.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasIndex(i => new { i.CartId, i.BookId }).IsUnique();
        builder.HasOne(i => i.Cart).WithMany(c => c.CartItems).HasForeignKey(i => i.CartId);
        builder.HasOne(i => i.Book).WithMany(b => b.CartItems).HasForeignKey(i => i.BookId);
    }
}
