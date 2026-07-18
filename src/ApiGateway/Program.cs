// ============================================================
// API GATEWAY - Punto de entrada único
// Puerto 5000 - Redirige peticiones a los microservicios
// ============================================================

var builder = WebApplication.CreateBuilder(args);

// ---- Puerto 5000 ----
builder.WebHost.UseUrls("http://localhost:5000");

// ---- HttpClient para comunicación con microservicios ----
builder.Services.AddHttpClient();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.MapControllers();

Console.WriteLine("╔═══════════════════════════════════════════════════╗");
Console.WriteLine("║         🌐 API GATEWAY - E-COMMERCE              ║");
Console.WriteLine("║         Ejecutándose en: http://localhost:5000    ║");
Console.WriteLine("╚═══════════════════════════════════════════════════╝");
Console.WriteLine();
Console.WriteLine("Rutas del Gateway (punto de entrada único):");
Console.WriteLine("─────────────────────────────────────────────");
Console.WriteLine("  /api/gateway/productos      → ProductoService (5001)");
Console.WriteLine("  /api/gateway/clientes       → ClienteService  (5002)");
Console.WriteLine("  /api/gateway/pedidos        → PedidoService   (5003)");
Console.WriteLine("  /api/gateway/salud          → Estado de todos los servicios");
Console.WriteLine("─────────────────────────────────────────────");
Console.WriteLine();
Console.WriteLine("⚡ Asegúrate de ejecutar los 3 microservicios primero.");

app.Run();
