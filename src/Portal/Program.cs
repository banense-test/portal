using Portal.Identidad;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddIdentidad(builder.Configuration);

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

// Punto de salud para la operación posterior al lanzamiento (CON-028: Infraestructura monitoriza el portal).
app.MapGet("/health", () => "ok");

app.Run();
