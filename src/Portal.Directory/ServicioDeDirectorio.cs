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
public sealed class ServicioDeDirectorio : IDirectorioDeEmpleados, IExistenciaDeEmpleado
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
    /// INT-012. Responde si el identificador nombra a alguien, sin proyectar ni
    /// escribir: es la pregunta que COMP-004 hace antes de corregir un fichaje y
    /// esta clase antes de asignar una categoria (CR #11, CR #7).
    /// </summary>
    public async Task<bool> ExisteAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        var resueltos = await _atributos.LeerAsync([empleado], ct);

        return resueltos.Any(a => a.Identificador == empleado);
    }

    /// <summary>
    /// UC-010. La unica escritura del portal sobre una persona, y va a la base
    /// del portal, nunca a AD (CON-012, CON-013, SS-F-11).
    ///
    /// <para>
    /// Por que esta operacion esta en el arbol del prototipo cuando el Iteration
    /// Plan situa UC-010 en Construction It-1: porque CR #7, aprobada por la CCB
    /// y asignada a esta disciplina, toca exactamente esta operacion —un
    /// identificador ausente de AD dejaba escrito un rastro de un acto sobre
    /// nadie—. Lo que esta iteracion hace es CORREGIR ese defecto; no adelanta
    /// UC-010, cuyo resto de pantalla y cuyo caso de uso siguen en Construction
    /// It-1. Retirar la operacion habria dejado sin corregir lo que la CR manda
    /// corregir en esta fase.
    /// </para>>
    ///
    /// <para>
    /// La operacion consulta el directorio ANTES de escribir: si el identificador
    /// no resuelve a una persona, se rechaza y no se escribe ni la fila de
    /// categoria ni el registro de auditoria. FR-010 asigna la categoria «desde la
    /// propia pantalla del directorio», es decir sobre una persona que el
    /// directorio ha resuelto; un rastro sobre un identificador sin resolver es el
    /// rastro de un acto sobre nadie (CR #7, TC-052).
    /// </para>
    /// </summary>
    public async Task<ResultadoDeCategoria> AsignarCategoriaAsync(
        IdDeAd empleado,
        CategoriaDeTrabajador? categoria,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        if (!await ExisteAsync(empleado, ct))
        {
            throw new EmpleadoNoResueltoException(empleado);
        }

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
