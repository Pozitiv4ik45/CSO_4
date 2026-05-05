using Microsoft.EntityFrameworkCore;
using TeaWebApi.Data;
using TeaWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<ITeaService, TeaService>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(dbContext);
}


// GET /api/tea – основной endpoint (возвращает все чаи)
app.MapGet("/api/tea", async (ITeaService teaService) =>
{
    var teas = await teaService.GetAllTeasAsync();
    return Results.Ok(teas);
});

// GET /api/config – endpoint конфигурации
app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        AppName = config["AppSettings:AppName"],
        Version = config["AppSettings:Version"],
        MaxItems = config.GetValue<int>("AppSettings:MaxItems")
    });
});
// GET / – корневой
app.MapGet("/", () => "Tea API is running! Use /api/tea to get tea list");
app.Run();