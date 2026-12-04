using Portal.Contracts;
using Portal.Persistence;

namespace Portal.Directory;

/// <summary>
/// CLS-016 — COMP-003, implementa INT-004.
///
/// El portal NO guarda nombre, puesto, departamento, oficina, email ni
/// extension: se proyectan de AD en tiempo de lectura y nunca se copian
/// (CON-012, ADR-002). No hay proceso de sincronizacion ni reconciliacion que
/// escribir, y ninguna operacion escribe en AD (CON-013).
/// </summary>
public sealed class ServicioDeDirectorio : IDirectorioDeEmpleados
{
    private readonly IUnidadDeTrabajo _unidad;
    private readonly ICategoriasDelTrabajador _categorias;
    private readonly IAtributosDeDirectorio _atributos;
    private readonly IRegistroDeAuditoria _auditoria;
    private readonly ISesionDeUsuario _sesion;

    public ServicioDeDirectorio(
        IUnidadDeTrabajo unidad,
        ICategoriasDelTrabajador categorias,
        IAtributosDeDirectorio atributos,
        IRegistroDeAuditoria auditoria,
        ISesionDeUsuario sesion)
    {
        _unidad = unidad;
        _categorias = categorias;
        _atributos = atributos;
        _auditoria = auditoria;
        _sesion = sesion;
    }

    /// <summary>
    /// UC-003. Nunca devuelve Disponible con una lista vacia por una caida de AD:
    /// una lista vacia por AD caida se leeria como «no hay companeros», que es la
    /// lectura falsa que SS-R-03 prohibe y que hace fallar AC-003 por una razon
    /// que no esta en la pantalla.
    /// </summary>
    public async Task<ResultadoDeDirectorio> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);

        IReadOnlyList<AtributosDeAd> atributos;
        try
        {
            atributos = await _atributos.BuscarAsync(criterio, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return ResultadoDeDirectorio.NoDisponible();
        }

        var identificadores = atributos.Select(a => a.Identificador).ToArray();
        var categorias = await _categorias.PorEmpleadosAsync(identificadores, ct);

        var fichas = ProyectorDeFichas.Proyectar(atributos, categorias);
        var filtradas = ProyectorDeFichas.AplicarCriterio(fichas, criterio);

        return ResultadoDeDirectorio.Disponible(filtradas);
    }

    /// <summary>
    /// UC-010. La unica escritura del portal sobre una persona, y va a la base
    /// del portal, nunca a AD (CON-012, CON-013, SS-F-11). La categoria y su
    /// RegistroDeAccion se escriben dentro de la misma unidad de trabajo.
    /// </summary>
    public async Task<ResultadoDeCategoria> AsignarCategoriaAsync(
        IdDeAd empleado,
        CategoriaDeTrabajador? categoria,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        return await _unidad.EjecutarAsync(
            async c =>
            {
                await _categorias.GuardarAsync(new CategoriaDelTrabajador(empleado, categoria), c);

                await _auditoria.RegistrarAccionAsync(
                    new AccionAuditada(TipoDeAccionAuditada.CambiarCategoria, empleado.Valor),
                    c);

                return new ResultadoDeCategoria(Guardada: true, categoria);
            },
            ct);
    }
}
