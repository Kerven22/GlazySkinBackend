using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GlazySkinBackend.Stroage.Entities.Configurations;

public class CartProductConfiguration:IEntityTypeConfiguration<CartProduct>
{
    public void Configure(EntityTypeBuilder<CartProduct> builder)
    {
        builder.Property(p => p.Price).HasColumnType("money");
        builder.HasIndex(cp => new { cp.CartId, cp.ProductId }).IsUnique(); 
    }
    
}