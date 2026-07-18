using Microsoft.EntityFrameworkCore;
using ProductoService.Data;
using ProductoService.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Configurar el puerto 5001 ----
builder.WebHost.UseUrls("http://localhost:5001");

// ---- Configurar EF Core con SQLite ----
builder.Services.AddDbContext<ProductoDbContext>(options =>
    options.UseSqlite("Data Source=productos.db"));

// ---- Registrar servicios ----
// Cambiamos Repository a Scoped porque DbContext es Scoped
builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<ProductoBusinessService>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Asegurar que se apliquen las migraciones al iniciar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductoDbContext>();
    context.Database.Migrate();
}

app.UseCors();
app.MapControllers();

Console.WriteLine("===========================================");
Console.WriteLine("  MICROSERVICIO DE PRODUCTOS (EF CORE)");
Console.WriteLine("  Ejecutándose en: http://localhost:5001");
Console.WriteLine("===========================================");
app.Run();
