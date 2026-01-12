using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStoreModel.Models;
using TechStoreModel.Models.Products;
using TechStoreModel.Models.Purchases;

namespace TechStoreController.Context.EntityConfiguration.Store;

public class PurchaseEntityConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        
        builder.ToTable("Purchases");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PurchaseDate)
            .IsRequired();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict); 

        builder.HasOne<User>() 
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
            
        builder.Property(p => p.Quantity)
            .IsRequired();
    }
}
