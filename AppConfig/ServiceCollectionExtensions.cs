using Blog.AppConfig.Identity;
using Blog.DataAccess;
using Blog.DataAccess.Dao;
using Blog.Services.Comments;
using Blog.Services.Identity;
using Blog.Services.Posts;
using Blog.Services.Threads;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
        services.AddHttpContextAccessor();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IThreadService, ThreadService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IHashService, HashService>();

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
        services.AddScoped<IUserDao, UserDao>();

        return services;
    }

    public static IServiceCollection AddAuthentication(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false; //only for dev
            options.SaveToken = true;
            var config = configuration.GetSection("JwtOptions");
            var keyFromConfig = config.GetValue<string>("Key") ?? throw new InvalidDataException("No token key found");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyFromConfig));
            var tokenValidParam = new TokenValidationParameters
            {
                ValidIssuer = config.GetValue<string>("Issuer"),
                ValidAudience = config.GetValue<string>("Audience"),
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true
            };
            options.TokenValidationParameters = tokenValidParam;

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var db = context.HttpContext.RequestServices.GetRequiredService<BlogDbContext>();
                    var userId = context.Principal!.GetUserId();
                    var now = DateTime.UtcNow;

                    var isActive = await db.Users.AnyAsync(u =>
                        u.Id == userId &&
                        u.DeletedAt == null &&
                        (u.BlockedUntil == null || u.BlockedUntil <= now));

                    if (!isActive)
                    {
                        context.Fail("Account deleted or blocked");
                    }
                }
            };
        });

        services.AddAuthorization();
        return services;
    }
}
