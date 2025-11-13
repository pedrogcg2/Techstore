using Microsoft.EntityFrameworkCore;
using TechStoreController.Context;
using TechStoreController.Repositories;
using TechStoreModel.Models;

namespace TechStore.Extensions;

public static class ServiceCollectionExtensions 
{
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
    }

    public static void AddDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextFactory<TechStoreContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

    }
}