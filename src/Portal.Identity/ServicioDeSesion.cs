using Portal.Contracts;

namespace Portal.Identity;

/// <summary>
/// CLS-009 — COMP-002, implementa INT-001.
///
/// Es el UNICO modulo que lee un claim del token (regla 2). SujetoActualAsync
/// devuelve el identificador de AD y nada mas: nombre, puesto y departamento son
/// de COMP-003 y no de aqui.
///
/// La sesion se lee de la identidad que el manejador OIDC dejo en el contexto,
/// ya validada. Sin sujeto validado no hay sesion: «sin claim» no es «sin
/// autenticacion» (ADR-007).
/// </summary>
public sealed class ServicioDeSesion : ISesionDeUsuario
{
    private readonly IProveedorDeIdentidad _identidad;
    private readonly MapaDeGruposDeAd _mapa;

    public ServicioDeSesion(IProveedorDeIdentidad identidad, MapaDeGruposDeAd mapa)
    {
        _identidad = identidad;
        _mapa = mapa;
    }

    public async Task<IdDeAd> SujetoActualAsync(CancellationToken ct = default)
    {
        var sujeto = await _identidad.SujetoAsync(ct);
        if (string.IsNullOrWhiteSpace(sujeto))
        {
            throw new NoAutenticadoException();
        }

        return IdDeAd.Desde(sujeto);
    }

    public async Task<NivelDePermiso> NivelDePermisoAsync(CancellationToken ct = default)
    {
        var grupos = await _identidad.GruposAsync(_mapa.Reclamacion, ct);
        return _mapa.Nivel(grupos);
    }

    public async Task ExigirNivelAsync(NivelDePermiso nivel, CancellationToken ct = default)
    {
        var actual = await NivelDePermisoAsync(ct);
        if (actual < nivel)
        {
            throw new AccesoDenegadoException(nivel);
        }
    }
}

/// <summary>
/// Costura INTERNA de COMP-002: lo que el manejador OIDC deja accesible y que
/// este modulo traduce. Existe para que la frontera de identidad se pueda probar
/// sin arrancar el manejador (CON-014).
///
/// No lleva identificador de la familia INT a proposito: INT-001 es la unica
/// frontera que cruza modulos, y esta interfaz no cruza ninguna —vive y se
/// implementa dentro de Portal.Identity, y ningun otro modulo la nombra. Un
/// INT-NNN aqui haria pasar por frontera de subsistema lo que es un punto de
/// inyeccion de la prueba.
/// </summary>
public interface IProveedorDeIdentidad
{
    Task<string?> SujetoAsync(CancellationToken ct = default);

    Task<IReadOnlyCollection<string>> GruposAsync(string reclamacion, CancellationToken ct = default);
}
