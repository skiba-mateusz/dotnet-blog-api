using Blog.DataAccess;
using Blog.DataAccess.Dao;
using Blog.Services.Comments;
using Blog.Services.Posts;
using Blog.Services.Threads;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;

namespace Blog.AppConfig;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBlogControllers(this IServiceCollection services)
    {
        services.AddControllers().AddOData((options, provider) =>
        {
            int top = 10;
            options.EnableQueryFeatures(top);
        });
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IThreadService, ThreadService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<ICommentService, CommentService>();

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
        services.AddScoped<ICommentDao, CommentDao>();

        return services;
    }
}
