using Portal.Audit;
using Portal.Clockings;
using Portal.Contracts;
using Portal.Directory;
using Portal.Identity;
using Portal.News;
using Portal.Persistence;

// Portal del Empleado — punto de entrada de la aplicacion web.
//
// Una sola aplicacion renderizada en servidor (ADR-001): Razor Pages para todas
// las pantallas, sin framework de cliente y sin router de cliente (CON-002).
//
// Este fichero es la RAIZ DE COMPOSICION y la unica linea de Portal.Web que
// nombra un tipo de un modulo de dominio (regla 1 del SAD): registra, no usa.
//
// El orden de composicion es el de la vista de implementacion: primero la
// configuracion obligatoria, despues la frontera de persistencia, despues la de
// identidad, despues los dominios.

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Configuracion obligatoria. Se valida ANTES de construir el contenedor: un
// portal que arranca sin emisor arranca sin mecanismo de identidad, y el fallo
// tiene que ocurrir aqui y no en la primera busqueda del directorio (4.9).
//
// Ninguno de estos valores se versiona con valor real (CON-014): los marcadores
// viven en appsettings y el secreto llega por variable de entorno.
// ---------------------------------------------------------------------------

var configuracionDeOidc = new ConfiguracionDeOidc
{
    Authority = builder.Configuration["Oidc:Authority"] ?? string.Empty,
    ClientId = builder.Configuration["Oidc:ClientId"] ?? string.Empty,
    ClientSecret = builder.Configuration["Oidc:ClientSecret"] ?? string.Empty,
    RedirectUri = builder.Configuration["Oidc:RedirectUri"] ?? string.Empty,
    ReclamacionDeGrupos = builder.Configuration["Oidc:ReclamacionDeGrupos"] ?? string.Empty,
    GrupoDeRrhh = builder.Configuration["Oidc:GrupoDeRrhh"] ?? string.Empty
};
configuracionDeOidc.Validar();

var mapaDeAtributos = new MapaDeAtributosDeAd
{
    Identificador = builder.Configuration["Ldap:AttributeMap:Identificador"] ?? string.Empty,
    Nombre = builder.Configuration["Ldap:AttributeMap:Nombre"] ?? string.Empty,
    Puesto = builder.Configuration["Ldap:AttributeMap:Puesto"] ?? string.Empty,
    Departamento = builder.Configuration["Ldap:AttributeMap:Departamento"] ?? string.Empty,
    Oficina = builder.Configuration["Ldap:AttributeMap:Oficina"] ?? string.Empty,
    Email = builder.Configuration["Ldap:AttributeMap:Email"] ?? string.Empty,
    Extension = builder.Configuration["Ldap:AttributeMap:Extension"] ?? string.Empty
};

var configuracionDeLdap = new ConfiguracionDeLdap
{
    Host = builder.Configuration["Ldap:Host"] ?? string.Empty,
    Port = int.TryParse(builder.Configuration["Ldap:Port"], out var puerto) ? puerto : 389,
    BaseDn = builder.Configuration["Ldap:BaseDn"] ?? string.Empty,
    BindUser = builder.Configuration["Ldap:BindUser"] ?? string.Empty,
    BindPassword = builder.Configuration["Ldap:BindPassword"] ?? string.Empty,
    MapaDeAtributos = mapaDeAtributos
};
configuracionDeLdap.Validar();

var mapaDeGrupos = new MapaDeGruposDeAd
{
    Reclamacion = configuracionDeOidc.ReclamacionDeGrupos,
    GrupoDeRrhh = configuracionDeOidc.GrupoDeRrhh
};

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// ---------------------------------------------------------------------------
// Frontera de identidad. El manejador OIDC lo registra Portal.Identity, que es
// el unico modulo que referencia el paquete y el unico que lee un claim
// (regla 2 del SAD, ADR-007). Ningun valor que el cliente escriba resuelve un
// nivel de permiso.
// ---------------------------------------------------------------------------

builder.Services.AgregarIdentidadDelPortal(configuracionDeOidc);
builder.Services.AddScoped<IProveedorDeIdentidad, IdentidadDelPrincipal>();
builder.Services.AddScoped<ISesionDeUsuario, ServicioDeSesion>();
builder.Services.AddSingleton(mapaDeGrupos);

// ---------------------------------------------------------------------------
// Frontera de persistencia: una instancia por peticion y ninguna compartida
// entre peticiones (CONTRIBUTING 4.6, NFR-002). Cuando entre PostgreSQL 18
// (CON-003) cambia este bloque y ninguna otra linea: los servicios hablan con
// las mismas cinco interfaces (INT-006 a INT-010).
// ---------------------------------------------------------------------------

builder.Services.AddScoped<AlmacenDelPortal>();
builder.Services.AddScoped<IUnidadDeTrabajo>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddScoped<IMarcasDeFichaje>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddScoped<INoticiasAlmacen>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddScoped<ICategoriasDelTrabajador>(sp => sp.GetRequiredService<AlmacenDelPortal>());
builder.Services.AddScoped<IRegistrosDeAuditoria>(sp => sp.GetRequiredService<AlmacenDelPortal>());

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(ZonaDeMadrid.Resolver());

// ---------------------------------------------------------------------------
// Dominios. Solo se registran: ninguna otra linea de esta capa los usa.
//
// La pregunta de existencia de una persona se resuelve contra el MISMO servicio
// de directorio y no contra una segunda implementacion: la comprobacion previa a
// una escritura y la proyeccion de la ficha leen el mismo puerto LDAP y no pueden
// discrepar (CR #7, CR #11).
// ---------------------------------------------------------------------------

builder.Services.AddSingleton(configuracionDeLdap);
builder.Services.AddScoped<IRegistroDeAuditoria, ServicioDeAuditoria>();
builder.Services.AddScoped<IAtributosDeDirectorio, ClienteLdapDeAtributos>();
builder.Services.AddScoped<ServicioDeDirectorio>();
builder.Services.AddScoped<IDirectorioDeEmpleados>(sp => sp.GetRequiredService<ServicioDeDirectorio>());
builder.Services.AddScoped<IExistenciaDeEmpleado>(sp => sp.GetRequiredService<ServicioDeDirectorio>());
builder.Services.AddScoped<IRegistroDeFichajes, ServicioDeFichajes>();
builder.Services.AddScoped<IGestionEditorial, ServicioEditorial>();

var app = builder.Build();

// Sin UseHttpsRedirection: el TLS de la red interna lo termina el parque de
// Windows Server que opera Infraestructura (CON-007, CON-017), y el portal solo
// es alcanzable desde la red corporativa (CON-010).
app.UseAuthentication();
app.UseAuthorization();

// Toda pagina exige un token validado. El desafio lo hace el manejador OIDC:
// sin token no hay nivel de permiso y la peticion se desafia (ADR-007).
app.MapRazorPages().RequireAuthorization();

app.Run();
