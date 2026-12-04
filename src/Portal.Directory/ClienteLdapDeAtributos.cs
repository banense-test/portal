using System.DirectoryServices.Protocols;
using System.Net;
using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-019 — el adaptador LDAP, implementa INT-011.
///
/// Es el unico modulo que referencia el paquete LDAP y el unico que nombra un
/// atributo de AD (regla 3 del SAD). Una divergencia de R004 se corrige aqui y en
/// la configuracion, en ningun otro sitio.
///
/// La consulta LLEVA el filtro y no trae el directorio para filtrarlo en memoria:
/// con 200 empleados el resultado seria el mismo y el defecto quedaria oculto
/// hasta una oficina mas grande (CONTRIBUTING 4.7).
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

        var condiciones = empleados
            .Select(e => $"({Escape(e.Valor)})")
            .ToArray();

        var filtro = empleados.Count == 1
            ? $"(sAMAccountName={Escape(empleados.First().Valor)})"
            : $"(|(sAMAccountName={string.Join(string.Empty, condiciones.Select(c => c.Trim('(', ')')).Select(c => $"({c})"))}))";

        return EjecutarAsync(filtro, ct);
    }

    public Task<IReadOnlyList<AtributosDeAd>> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default)
    {
        var partes = new List<string>();

        if (!string.IsNullOrWhiteSpace(criterio.Nombre))
        {
            partes.Add($"({_configuracion.MapaDeAtributos.Nombre}=*{Escape(criterio.Nombre!.Trim())}*)");
        }

        if (!string.IsNullOrWhiteSpace(criterio.Departamento))
        {
            partes.Add($"({_configuracion.MapaDeAtributos.Departamento}={Escape(criterio.Departamento!.Trim())})");
        }

        if (!string.IsNullOrWhiteSpace(criterio.Oficina))
        {
            partes.Add($"({_configuracion.MapaDeAtributos.Oficina}={Escape(criterio.Oficina!.Trim())})");
        }

        // La categoria del trabajador NO entra en el filtro LDAP: es un dato que
        // el portal posee en su propia base y se aplica sobre la proyeccion.
        var filtro = partes.Count switch
        {
            0 => "(objectClass=user)",
            1 => partes[0],
            _ => $"(&{string.Join(string.Empty, partes)})"
        };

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
                    mapa.Nombre,
                    mapa.Puesto,
                    mapa.Departamento,
                    mapa.Oficina,
                    mapa.Email,
                    mapa.Extension,
                    "sAMAccountName");

                var respuesta = (SearchResponse)conexion.SendRequest(peticion);
                var lista = new List<AtributosDeAd>(respuesta.Entries.Count);

                foreach (SearchResultEntry entrada in respuesta.Entries)
                {
                    var identificador = Texto(entrada, "sAMAccountName") ?? Texto(entrada, mapa.Email);
                    if (string.IsNullOrWhiteSpace(identificador))
                    {
                        continue;
                    }

                    // Un atributo ausente se devuelve ausente: ni valor por
                    // defecto, ni cadena vacia con un guion, ni la omision de la
                    // entrada (SS-U-08, CONTRIBUTING 4.7).
                    lista.Add(new AtributosDeAd(
                        IdDeAd.Desde(identificador),
                        Texto(entrada, mapa.Nombre) ?? identificador,
                        Texto(entrada, mapa.Puesto),
                        Texto(entrada, mapa.Departamento),
                        Texto(entrada, mapa.Oficina),
                        Texto(entrada, mapa.Email),
                        Texto(entrada, mapa.Extension)));
                }

                return (IReadOnlyList<AtributosDeAd>)lista;
            },
            ct);

    private static string? Texto(SearchResultEntry entrada, string atributo)
    {
        if (!entrada.Attributes.Contains(atributo))
        {
            return null;
        }

        var valores = entrada.Attributes[atributo].GetValues(typeof(string));
        if (valores.Length == 0)
        {
            return null;
        }

        return valores[0] as string;
    }

    /// <summary>RFC 4515: un valor con caracteres especiales se escapa antes de entrar en el filtro.</summary>
    private static string Escape(string valor) => valor
        .Replace("\\", "\\5c", StringComparison.Ordinal)
        .Replace("*", "\\2a", StringComparison.Ordinal)
        .Replace("(", "\\28", StringComparison.Ordinal)
        .Replace(")", "\\29", StringComparison.Ordinal)
        .Replace("\0", "\\00", StringComparison.Ordinal);
}
