using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// INT-011 — el puerto hacia el sistema de registro externo.
///
/// Devuelve AtributosDeAd y no una ficha: el puerto entrega lo que AD tiene, con
/// sus huecos, y COMP-003 proyecta. Si devolviera fichas tendria que leer la base
/// del portal y dejaria de ser un adaptador para convertirse en un segundo
/// servicio de directorio.
///
/// Solo lectura, jamas escritura: el portal no edita ningun campo del empleado y
/// no escribe en AD (CON-013, SS-F-11).
/// </summary>
public interface IAtributosDeDirectorio
{
    Task<IReadOnlyList<AtributosDeAd>> LeerAsync(
        IReadOnlyCollection<IdDeAd> empleados,
        CancellationToken ct = default);

    Task<IReadOnlyList<AtributosDeAd>> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default);
}
