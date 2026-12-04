using Portal.Contracts;
using Portal.Persistence;

namespace Portal.Audit;

/// <summary>
/// CLS-027 — COMP-006. Las dos formas de auditoria, con dos operaciones.
///
/// Esta clase NO abre su propia transaccion: escribe sobre la unidad de trabajo
/// que le pasa el subsistema de dominio que la invoca, y esa precondicion es el
/// contrato entero de INT-005 y la que hace atomica la accion con su rastro
/// (SS-R-08, ADR-004). Un servicio que se abriera su transaccion compilaria,
/// pasaria la prueba de camino feliz y romperia la propiedad que ADR-004 fijo en
/// cuanto la segunda escritura fallara.
/// </summary>
public sealed class ServicioDeAuditoria : IRegistroDeAuditoria
{
    private readonly IRegistrosDeAuditoria _registros;
    private readonly ISesionDeUsuario _sesion;
    private readonly TimeProvider _reloj;

    public ServicioDeAuditoria(
        IRegistrosDeAuditoria registros,
        ISesionDeUsuario sesion,
        TimeProvider reloj)
    {
        _registros = registros;
        _sesion = sesion;
        _reloj = reloj;
    }

    /// <summary>Las cuatro acciones comunes: publicar, editar, despublicar y cambiar la categoria.</summary>
    public async Task RegistrarAccionAsync(AccionAuditada accion, CancellationToken ct = default)
    {
        var actor = await _sesion.SujetoActualAsync(ct);
        var registro = new RegistroDeAccion(
            Guid.NewGuid(),
            actor,
            _reloj.GetUtcNow(),
            accion.Accion,
            accion.ElementoAfectado);
        await _registros.AgregarAccionAsync(registro, ct);
    }

    /// <summary>
    /// La unica ruta que lleva valor anterior y motivo. Solo la invoca
    /// CorregirAsync de COMP-004, y solo dentro de su transaccion (UC-009).
    /// </summary>
    public async Task RegistrarCorreccionDeFichajeAsync(DatosDeCorreccionAuditada correccion, CancellationToken ct = default)
    {
        var actor = await _sesion.SujetoActualAsync(ct);
        var registro = new RegistroDeCorreccionDeFichaje(
            Guid.NewGuid(),
            actor,
            _reloj.GetUtcNow(),
            correccion.MarcaAfectada,
            correccion.ValorAnterior,
            correccion.Motivo);
        await _registros.AgregarCorreccionDeFichajeAsync(registro, ct);
    }
}
