using Microsoft.EntityFrameworkCore;
using PedidoService.Data;
using PedidoService.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Puerto 5003 ----
builder.WebHost.UseUrls("http://localhost:5003");

// ---- Configurar EF Core con SQLite ----
builder.Services.AddDbContext<PedidoDbContext>(options =>
    options.UseSqlite("Data Source=pedidos.db"));

// ---- Registrar servicios ----
builder.Services.AddScoped<PedidoRepository>();
builder.Services.AddHttpClient<PedidoBusinessService>();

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
    var context = scope.ServiceProvider.GetRequiredService<PedidoDbContext>();
    context.Database.Migrate();
}

app.UseCors();
app.MapControllers();

Console.WriteLine("===========================================");
Console.WriteLine("  MICROSERVICIO DE PEDIDOS (EF CORE)");
Console.WriteLine("  Ejecutándose en: http://localhost:5003");
Console.WriteLine("===========================================");
app.Run();
