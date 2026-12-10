using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Portal.Identidad;

/// <summary>Registro del mecanismo COMP-005 en el host único (ADR-001).
/// Los sustitutos de CON-027 se registran en su lugar por los tests.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddIdentidad(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddHttpContextAccessor();

        servicios.AddOptions<OpcionesOidc>()
            .Bind(configuracion.GetSection(OpcionesOidc.Seccion))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Emisor), "Emisor OIDC en configuración (CON-027)")
            .Validate(o => !string.IsNullOrWhiteSpace(o.ClientId), "ClientId en configuración (CON-027)");

        servicios.AddOptions<OpcionesLdap>()
            .Bind(configuracion.GetSection(OpcionesLdap.Seccion))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Host), "Host LDAP en configuración (CON-027)")
            .Validate(o => !string.IsNullOrWhiteSpace(o.BaseDn), "Base DN en configuración (CON-027)")
            .ValidateOnStart();

        servicios.AddSingleton<IContextoIdentidad, ContextoIdentidad>();
        servicios.AddSingleton<ILecturaLdapDirectorio>(sp =>
        {
            var opciones = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<OpcionesLdap>>().Value;
            return new LdapLector(opciones);
        });

        return servicios;
    }
}
