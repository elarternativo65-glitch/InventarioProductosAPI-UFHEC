
using InventarioProductosAPI.Data;
using InventarioProductosAPI.Modules.Products;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar los servicios y la base de datos.
builder.Services.AddProductsModule(builder.Configuration);

var app = builder.Build();

// Aplicar las migraciones pendientes.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Página inicial.
app.MapGet("/", () =>
    "API de Inventario de Productos funcionando correctamente");

// Activar los controladores.
app.MapControllers();

app.Run();
