using Blog.AppConfig;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(builder.Configuration);
builder.Services.AddBlogControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer<EnableODataQueryFilter>();
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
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
