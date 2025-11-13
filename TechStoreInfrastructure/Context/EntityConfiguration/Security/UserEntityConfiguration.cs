using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStoreModel.Models;

namespace TechStoreController.Context.EntityConfiguration.Security;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "security");
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(p => p.Password)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.Login)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.HasIndex(p => p.Email).IsUnique();  
        builder.HasIndex(p => p.Login).IsUnique();
        
        builder.Property(p => p.Address)
            .HasMaxLength(100);

        builder.Property(p => p.ProfilePicture);

        builder.Property(p => p.IsAdmin);
    }
    
}