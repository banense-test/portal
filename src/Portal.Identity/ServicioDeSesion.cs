using Portal.Contracts;

namespace Portal.Identity;

/// <summary>
/// CLS-009 — COMP-002, implementa INT-001.
///
/// Es el UNICO modulo que lee un claim del token (regla 2). SujetoActualAsync
/// devuelve el identificador de AD y nada mas: nombre, puesto y departamento son
/// de COMP-003 y no de aqui.
///
/// La sesion se lee de la identidad que el manejador OIDC dejo en el contexto. El
/// repositorio de artefactos no aloja el flujo de login (eso es configuracion del
/// proveedor y del despliegue, CON-005), pero esta clase es donde cualquier forma
/// de claim se traduce a un identificador y a un nivel, y por eso es la unica que
/// hay que mirar cuando el proveedor real difiere del sustituto.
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
/// Lo que el manejador OIDC deja accesible y que este modulo traduce. Existe para
/// que la frontera de identidad se pueda probar sin arrancar el manejador: el
/// equipo prueba contra un emisor OIDC de prueba (CON-014) y la prueba le pasa la
/// identidad que ese emisor habria emitido.
/// </summary>
public interface IProveedorDeIdentidad
{
    Task<string?> SujetoAsync(CancellationToken ct = default);

    Task<IReadOnlyCollection<string>> GruposAsync(string reclamacion, CancellationToken ct = default);
}
