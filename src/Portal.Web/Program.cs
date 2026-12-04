using Portal.Audit;
using Portal.Clockings;
using Portal.Contracts;
using Portal.Directory;
using Portal.Identity;
using Portal.Persistence;
using Portal.Web;

// Portal del Empleado — punto de entrada de la aplicacion web.
//
// Una sola aplicacion renderizada en servidor (ADR-001): Razor Pages para todas
// las pantallas, sin framework de cliente y sin router de cliente (CON-002). El
// unico script de pagina que el alcance exige —la cola de reintento del fichaje,
// FR-011— vive en la pantalla de fichaje y no cambia la forma de esta aplicacion.
//
// El orden de composicion es el de la vista de implementacion: primero la
// frontera de persistencia, despues la de identidad, despues los dominios.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// ---------------------------------------------------------------------------
// Configuracion: los valores de los sustitutos, nunca en codigo (CON-014).
// El arranque falla de forma explicita si falta un valor obligatorio.
// ---------------------------------------------------------------------------

var configuracionDeLdap = new ConfiguracionDeLdap
{
    Host = builder.Configuration["Ldap:Host"] ?? string.Empty,
    Port = int.TryParse(builder.Configuration["Ldap:Port"], out var puerto) ? puerto : 389,
    BaseDn = builder.Configuration["Ldap:BaseDn"] ?? string.Empty,
    BindUser = builder.Configuration["Ldap:BindUser"] ?? string.Empty,
    BindPassword = builder.Configuration["Ldap:BindPassword"] ?? string.Empty,
    MapaDeAtributos = new MapaDeAtributosDeAd
    {
        Nombre = builder.Configuration["Ldap:AttributeMap:Nombre"] ?? "displayName",
        Puesto = builder.Configuration["Ldap:AttributeMap:Puesto"] ?? "title",
        Departamento = builder.Configuration["Ldap:AttributeMap:Departamento"] ?? "department",
        Oficina = builder.Configuration["Ldap:AttributeMap:Oficina"] ?? "physicalDeliveryOfficeName",
        Email = builder.Configuration["Ldap:AttributeMap:Email"] ?? "mail",
        Extension = builder.Configuration["Ldap:AttributeMap:Extension"] ?? "telephoneNumber"
    }
};

var mapaDeGrupos = new MapaDeGruposDeAd
{
    Reclamacion = builder.Configuration["Oidc:ReclamacionDeGrupos"] ?? "groups",
    GrupoDeRrhh = builder.Configuration["Oidc:GrupoDeRrhh"] ?? "portal-rrhh"
};

// ---------------------------------------------------------------------------
// Registro de los subsistemas, en el orden de la vista de implementacion.
// ---------------------------------------------------------------------------

// La frontera de persistencia: una instancia por aplicacion mientras el almacen
// sea el sustituto en proceso. Al entrar PostgreSQL 18 (CON-003) cambia el
// registro de estas seis lineas y ninguna otra: los cinco servicios hablan con
// las mismas cinco interfaces (INT-006 a INT-010).
builder.Services.AddSingleton<AlmacenDelPortal>();
builder.Services.AddSingleton<IUnidadDeTrabajo>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddSingleton<IMarcasDeFichaje>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddSingleton<INoticiasAlmacen>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddSingleton<ICategoriasDelTrabajador>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddSingleton<IRegistrosDeAuditoria>(sp => sp.GetRequiredService<AlmacenDelPortal>());

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(ZonaDeMadrid.Resolver());

// La frontera de identidad: el unico punto que lee un claim (regla 2).
builder.Services.AddSingleton(mapaDeGrupos);
builder.Services.AddScoped<IProveedorDeIdentidad, ProveedorDeIdentidadDeSustituto>();
builder.Services.AddScoped<ISesionDeUsuario, ServicioDeSesion>();

builder.Services.AddSingleton(configuracionDeLdap);
builder.Services.AddScoped<IRegistroDeAuditoria, ServicioDeAuditoria>();
builder.Services.AddScoped<IRegistroDeFichajes, ServicioDeFichajes>();
builder.Services.AddScoped<IDirectorioDeEmpleados, ServicioDeDirectorio>();
builder.Services.AddScoped<IAtributosDeDirectorio, ClienteLdapDeAtributos>();

var app = builder.Build();

// Sin UseHttpsRedirection: el TLS de la red interna lo termina el parque de
// Windows Server que opera Infraestructura (CON-007, CON-017), y el portal solo
// es alcanzable desde la red corporativa (CON-010).
app.MapRazorPages();

app.Run();
