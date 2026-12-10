using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Portal.Auditoria;

/// <summary>Registro del mecanismo COMP-006 en el host único (ADR-001).
/// La cadena de conexión vive SOLO en configuración (CON-027): los valores
/// reales los pone Infraestructura en el despliegue.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAuditoria(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesAuditoria>()
            .Bind(configuracion.GetSection("Auditoria"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Conexion), "Cadena de conexión de la base en configuración (CON-027)")
            .ValidateOnStart();

        servicios.AddSingleton<NpgsqlDataSource>(sp =>
            NpgsqlDataSource.Create(sp.GetRequiredService<IOptions<OpcionesAuditoria>>().Value.Conexion));
        servicios.AddSingleton<IEntradaRastro, AuditoriaService>();

        return servicios;
    }
}

public sealed class OpcionesAuditoria
{
    public string Conexion { get; set; } = string.Empty;
}
