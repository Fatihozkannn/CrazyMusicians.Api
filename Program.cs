using CrazyMusicians.Api.Data;
using CrazyMusicians.Api.Seed;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers().AddNewtonsoftJson();

// Api Versioning convenience (simple)
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
});

// EF Core In-Memory for demo. Replace with Sqlite/SqlServer in production.
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("CrazyMusiciansDb"));

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(ctx);
}

app.UseRouting();
app.MapControllers();

app.Run();
