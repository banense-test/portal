// Portal del Empleado — punto de entrada de la aplicacion web.
//
// Una sola aplicacion renderizada en servidor (ADR-001): Razor Pages para todas las
// pantallas, sin framework de cliente y sin router de cliente (CON-002). El unico
// script de pagina que el alcance exige —la cola de reintento del fichaje, FR-011—
// vive en la pantalla de fichaje y no cambia la forma de esta aplicacion.
//
// Este arranque es un esqueleto: los subsistemas COMP-001 a COMP-006 entran en
// Elaboration, en el orden que fija la vista de implementacion de la SAD.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

// Sin UseHttpsRedirection: el TLS de la red interna lo termina el parque de
// Windows Server que opera Infraestructura (CON-007, CON-017).
app.MapRazorPages();

app.Run();
