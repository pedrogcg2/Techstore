using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace TechStoreController.Context;

public class TechStoreContextFactory : IDesignTimeDbContextFactory<TechStoreContext>
{
    public TechStoreContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TechStoreContext>();
        optionsBuilder.UseNpgsql("Host=localhost:5432;Username=postgres;Password=techstoredb;Database=sqldb-techstore");
        return new TechStoreContext(optionsBuilder.Options);
    }   
}