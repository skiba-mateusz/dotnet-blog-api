using Blog.DataAccess;
using Blog.DataAccess.Dao;
using Blog.Services.Posts;
using Blog.Services.Threads;
using Microsoft.EntityFrameworkCore;

namespace Blog.AppConfig;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IThreadService, ThreadService>();
        services.AddScoped<IPostService, PostService>();

        return services;
    }

    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BlogDbContext>(options =>
        {
            var connectionString = configuration["DbOptions:ConnectionString"];
            options.UseSqlServer(connectionString);
        });
        services.AddScoped<IThreadDao, ThreadDao>();
        services.AddScoped<IPostDao, PostDao>();


        return services;
    }
}
