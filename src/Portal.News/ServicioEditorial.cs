using Portal.Contracts;
using Portal.Persistence;

namespace Portal.News;

/// <summary>
/// CLS-022 — COMP-005, implementa INT-003.
///
/// El ciclo editorial completo, con dos propiedades que la firma ya impide
/// romper: no hay operacion de borrado (FR-007) y no hay promocion automatica
/// del destacado (FR-008, SS-F-12).
///
/// Las tres acciones auditadas de NFR-003 en este subsistema —publicar, editar y
/// despublicar— escriben su RegistroDeAccion dentro de la transaccion que abre
/// esta clase, y ese registro no lleva valor anterior ni motivo porque NFR-003 no
/// los pide para ellas (ADR-004, R006).
///
/// El destacado es una bandera manual con unicidad parcial: marcar retira la
/// anterior en la MISMA transaccion, de modo que el resultado es una sola
/// bandera y no dos que la pantalla tenga que arbitrar (ADR-006, SS-U-09).
/// </summary>
public sealed class ServicioEditorial : IGestionEditorial
{
    private readonly IUnidadDeTrabajo _unidad;
    private readonly INoticiasAlmacen _noticias;
    private readonly IRegistroDeAuditoria _auditoria;
    private readonly ISesionDeUsuario _sesion;

    public ServicioEditorial(
        IUnidadDeTrabajo unidad,
        INoticiasAlmacen noticias,
        IRegistroDeAuditoria auditoria,
        ISesionDeUsuario sesion)
    {
        _unidad = unidad;
        _noticias = noticias;
        _auditoria = auditoria;
        _sesion = sesion;
    }

    /// <summary>UC-002. Solo lectura para el empleado, y ordenada por fecha descendente.</summary>
    public async Task<IReadOnlyList<Noticia>> PublicadasAsync(CategoriaDeNoticia? categoria = null, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);
        return await _noticias.PublicadasAsync(categoria, ct);
    }

    /// <summary>
    /// UC-002. La noticia con bandera, o ninguna. «Ninguna» es un resultado
    /// valido y no un error: si RRHH quita el destacado, el banner no aparece.
    /// </summary>
    public async Task<Noticia?> DestacadaAsync(CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);
        return await _noticias.DestacadaAsync(ct);
    }

    /// <summary>UC-005. Publicar, con la bandera de destacado si RRHH la marco.</summary>
    public async Task<ResultadoEditorial> PublicarAsync(BorradorDeNoticia borrador, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        var invalidos = Validar(borrador);
        if (invalidos.Count > 0)
        {
            return new ResultadoEditorial(false, null, invalidos);
        }

        return await _unidad.EjecutarAsync(
            async c =>
            {
                var noticia = new Noticia(
                    Guid.NewGuid(),
                    borrador.Titulo.Trim(),
                    borrador.Cuerpo.Trim(),
                    borrador.Fecha,
                    borrador.Categoria,
                    borrador.Destacar,
                    Publicada: true);

                if (noticia.Destacada)
                {
                    await _noticias.RetirarDestacadoAsync(noticia.Id, c);
                }

                await _noticias.AgregarAsync(noticia, c);

                await _auditoria.RegistrarAccionAsync(
                    new AccionAuditada(TipoDeAccionAuditada.Publicar, noticia.Id.ToString()),
                    c);

                return new ResultadoEditorial(true, noticia, []);
            },
            ct);
    }

    /// <summary>
    /// UC-006. Editar despues de publicar. La edicion se audita igual que la
    /// publicacion: si no, el rastro registraria solo la version final de algo
    /// que decia otra cosa cuando la gente lo leyo (FR-006, NFR-003).
    /// </summary>
    public async Task<ResultadoEditorial> EditarAsync(Guid id, BorradorDeNoticia borrador, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        var invalidos = Validar(borrador);
        if (invalidos.Count > 0)
        {
            return new ResultadoEditorial(false, null, invalidos);
        }

        return await _unidad.EjecutarAsync(
            async c =>
            {
                var vigente = await _noticias.PorIdAsync(id, c);
                if (vigente is null)
                {
                    return new ResultadoEditorial(false, null, [new CampoInvalido("id", "No existe esa noticia.")]);
                }

                var editada = vigente with
                {
                    Titulo = borrador.Titulo.Trim(),
                    Cuerpo = borrador.Cuerpo.Trim(),
                    Fecha = borrador.Fecha,
                    Categoria = borrador.Categoria,
                    Destacada = borrador.Destacar
                };

                if (editada.Destacada)
                {
                    await _noticias.RetirarDestacadoAsync(editada.Id, c);
                }

                await _noticias.GuardarAsync(editada, c);

                await _auditoria.RegistrarAccionAsync(
                    new AccionAuditada(TipoDeAccionAuditada.Editar, editada.Id.ToString()),
                    c);

                return new ResultadoEditorial(true, editada, []);
            },
            ct);
    }

    /// <summary>
    /// UC-007. Despublicar OCULTA y nunca borra: el registro se queda para el
    /// rastro de auditoria (FR-007, SS-F-10). Una noticia despublicada no puede
    /// seguir siendo el banner.
    /// </summary>
    public async Task<ResultadoEditorial> DespublicarAsync(Guid id, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        return await _unidad.EjecutarAsync(
            async c =>
            {
                var vigente = await _noticias.PorIdAsync(id, c);
                if (vigente is null)
                {
                    return new ResultadoEditorial(false, null, [new CampoInvalido("id", "No existe esa noticia.")]);
                }

                var oculta = vigente with { Publicada = false, Destacada = false };
                await _noticias.GuardarAsync(oculta, c);

                await _auditoria.RegistrarAccionAsync(
                    new AccionAuditada(TipoDeAccionAuditada.Despublicar, oculta.Id.ToString()),
                    c);

                return new ResultadoEditorial(true, oculta, []);
            },
            ct);
    }

    private static IReadOnlyList<CampoInvalido> Validar(BorradorDeNoticia borrador)
    {
        var invalidos = new List<CampoInvalido>();

        if (string.IsNullOrWhiteSpace(borrador.Titulo))
        {
            invalidos.Add(new CampoInvalido(nameof(borrador.Titulo), "El titulo es obligatorio."));
        }

        if (string.IsNullOrWhiteSpace(borrador.Cuerpo))
        {
            invalidos.Add(new CampoInvalido(nameof(borrador.Cuerpo), "El cuerpo es obligatorio."));
        }

        return invalidos;
    }
}
