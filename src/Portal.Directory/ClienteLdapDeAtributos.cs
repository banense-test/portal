using System.DirectoryServices.Protocols;
using System.Net;
using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-019 — el adaptador LDAP, implementa INT-011.
///
/// Es el unico modulo que referencia el paquete LDAP y el unico que nombra un
/// atributo de AD (regla 3 del SAD). Una divergencia de R004 se corrige en la
/// configuracion, en ningun otro sitio: ningun nombre de atributo es literal en
/// este fichero, ni siquiera el del identificador (CONTRIBUTING 4.9).
///
/// Del adaptador quedan aqui solo las dos cosas que exigen red: abrir la conexion
/// y recorrer la respuesta. La construccion del filtro vive en <see cref="FiltroLdap"/>
/// y la lectura de una entrada en <see cref="MapeoDeEntradas"/>: son las dos
/// mitades que se ejercen contra un directorio sustituto, sin red y sin AD real
/// (CON-014, Implementation Model#F5).
///
/// Solo lectura: no hay ninguna operacion que modifique AD (CON-013).
/// </summary>
public sealed class ClienteLdapDeAtributos : IAtributosDeDirectorio
{
    private readonly ConfiguracionDeLdap _configuracion;

    public ClienteLdapDeAtributos(ConfiguracionDeLdap configuracion)
    {
        configuracion.Validar();
        _configuracion = configuracion;
    }

    public Task<IReadOnlyList<AtributosDeAd>> LeerAsync(
        IReadOnlyCollection<IdDeAd> empleados,
        CancellationToken ct = default)
    {
        if (empleados.Count == 0)
        {
            return Task.FromResult<IReadOnlyList<AtributosDeAd>>([]);
        }

        var filtro = FiltroLdap.PorIdentificadores(empleados, _configuracion.MapaDeAtributos.Identificador);

        return EjecutarAsync(filtro, ct);
    }

    public Task<IReadOnlyList<AtributosDeAd>> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default)
    {
        // La categoria del trabajador NO entra en el filtro LDAP: es un dato que
        // el portal posee en su propia base y se aplica sobre la proyeccion.
        var filtro = FiltroLdap.DeBusqueda(criterio, _configuracion.MapaDeAtributos);

        return EjecutarAsync(filtro, ct);
    }

    private Task<IReadOnlyList<AtributosDeAd>> EjecutarAsync(string filtro, CancellationToken ct) =>
        Task.Run(
            () =>
            {
                ct.ThrowIfCancellationRequested();

                using var conexion = new LdapConnection(
                    new LdapDirectoryIdentifier(_configuracion.Host, _configuracion.Port));

                conexion.AuthType = AuthType.Basic;
                conexion.Credential = new NetworkCredential(_configuracion.BindUser, _configuracion.BindPassword);

                var mapa = _configuracion.MapaDeAtributos;
                var peticion = new SearchRequest(
                    _configuracion.BaseDn,
                    filtro,
                    SearchScope.Subtree,
                    FiltroLdap.AtributosSolicitados(mapa));

                var respuesta = (SearchResponse)conexion.SendRequest(peticion);
                var lista = new List<AtributosDeAd>(respuesta.Entries.Count);

                foreach (SearchResultEntry entrada in respuesta.Entries)
                {
                    var valores = ValoresDeLaEntrada(entrada, mapa);
                    var proyectada = MapeoDeEntradas.Proyectar(valores, mapa);
                    if (proyectada is not null)
                    {
                        lista.Add(proyectada);
                    }
                }

                return (IReadOnlyList<AtributosDeAd>)lista;
            },
            ct);

    private static IReadOnlyDictionary<string, string?> ValoresDeLaEntrada(
        SearchResultEntry entrada,
        MapaDeAtributosDeAd mapa)
    {
        var valores = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (var atributo in FiltroLdap.AtributosSolicitados(mapa))
        {
            if (!entrada.Attributes.Contains(atributo))
            {
                continue;
            }

            var leidos = entrada.Attributes[atributo].GetValues(typeof(string));
            valores[atributo] = leidos.Length > 0 ? leidos[0] as string : null;
        }

        return valores;
    }
}
