using Microsoft.EntityFrameworkCore;
using ClienteService.Data;
using ClienteService.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Puerto 5002 ----
builder.WebHost.UseUrls("http://localhost:5002");

// ---- Configurar EF Core con SQLite ----
builder.Services.AddDbContext<ClienteDbContext>(options =>
    options.UseSqlite("Data Source=clientes.db"));

// ---- Registrar servicios ----
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteBusinessService>();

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
    var context = scope.ServiceProvider.GetRequiredService<ClienteDbContext>();
    context.Database.Migrate();
}

app.UseCors();
app.MapControllers();

Console.WriteLine("===========================================");
Console.WriteLine("  MICROSERVICIO DE CLIENTES (EF CORE)");
Console.WriteLine("  Ejecutándose en: http://localhost:5002");
Console.WriteLine("===========================================");
app.Run();
