using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreController.Repositories;
using TechStoreInfrastructure.Repositories;
using TechStoreModel.Models;
using TechStoreModel.Models.Categories.cs;
using TechStoreModel.Models.Products;
using TechStoreModel.Models.Purchases;

namespace TechStore.Extensions;

public static class ServiceCollectionExtensions 
{
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
    }

    public static void AddDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextFactory<TechStoreContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

    }
}