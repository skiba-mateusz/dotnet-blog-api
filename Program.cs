using Blog.AppConfig;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBlogControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer<EnableODataQueryFilter>();
});

builder.Services.AddOpenApi();
builder.Services.AddServices();
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();

app.AddExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => {
        options.SwaggerEndpoint("/openapi/v1.json", "API v1");
        options.EnableTryItOutByDefault();
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
