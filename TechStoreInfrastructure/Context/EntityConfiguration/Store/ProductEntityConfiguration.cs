using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStoreModel.Models.Categories.cs;
using TechStoreModel.Models.Products;

namespace TechStoreController.Context.EntityConfiguration.Store;

public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Description)
            .HasMaxLength(500); 

        builder.Property(p => p.Brand)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Picture); 

        builder.Property(p => p.Stock)
            .HasField("_stock")
            .UsePropertyAccessMode(PropertyAccessMode.PreferFieldDuringConstruction); 

        builder.Property(p => p.Price)
            .HasField("_price")
            .HasPrecision(18, 2);

        builder.HasOne<Category>(c => c.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .IsRequired();
    }
}
