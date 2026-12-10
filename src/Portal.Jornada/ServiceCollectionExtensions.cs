using Microsoft.Extensions.DependencyInjection;
using Portal.Auditoria;
using Portal.Identidad;

namespace Portal.Jornada;

/// <summary>Registro del núcleo COMP-002 en el host único (ADR-001). Todas las
/// dependencias cruzadas llegan por interfaz (INT-001/INT-002, INT-003): el
/// componente anfitrión decide la implementación, la librería no conoce clases
/// de otro subsistema (Implementation View del SAD).</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddJornada(this IServiceCollection servicios)
    {
        servicios.AddSingleton<IRepositorioFichajes, RepositorioFichajes>();
        servicios.AddSingleton<FichajeService>(sp => new FichajeService(
            sp.GetRequiredService<IRepositorioFichajes>(),
            sp.GetRequiredService<Portal.Auditoria.IEntradaRastro>(),
            sp.GetRequiredService<ILecturaLdapDirectorio>()));
        return servicios;
    }
}