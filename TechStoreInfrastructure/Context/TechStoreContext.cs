using Microsoft.EntityFrameworkCore;
using TechStoreModel.Models;

namespace TechStoreController.Context;

public class TechStoreContext : DbContext
{
    public DbSet<User>  Users { get; set; }
    
    public TechStoreContext(DbContextOptions<TechStoreContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TechStoreContext).Assembly);
    }
}