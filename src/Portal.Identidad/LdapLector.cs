using System.DirectoryServices.Protocols;

namespace Portal.Identidad;

/// <summary>
/// CLS-017 LdapLector (mecanismo COMP-005). Implementa INT-002: lectura de
/// solo lectura de los seis atributos del directorio desde AD (CON-001, CON-012).
/// Los huecos de AD (R001) se devuelven tal cual — la conducta ante el hueco
/// (guión, sin valor inventado, CON-011/CON-013) la impone quien compone la
/// tarjeta. Credenciales de enlace SOLO en configuración (CON-027).
/// </summary>
public sealed class LdapLector : ILecturaLdapDirectorio, IDisposable
{
    /// <summary>Atributos LDAP que portan los seis campos del directorio (CON-012):
    /// nombre, puesto, departamento, oficina, email y teléfono de extensión.
    /// sAMAccountName completa la tarjeta y carga el EmployeeId (CON-004).</summary>
    internal static readonly string[] AtributosDirectorio =
    [
        "sAMAccountName", "displayName", "title", "department",
        "physicalDeliveryOfficeName", "mail", "telephoneNumber"
    ];

    private readonly OpcionesLdap _opciones;
    private readonly Lazy<LdapConnection> _conexion;
    private bool _disposed;

    public LdapLector(OpcionesLdap opciones)
    {
        _opciones = opciones;
        _conexion = new Lazy<LdapConnection>(CrearConexion);
    }

    public IReadOnlyList<TarjetaDirectorio> BuscarEmpleados(FiltrosDirectorio filtros)
    {
        var peticion = new SearchRequest(
            _opciones.BaseDn,
            ComponeFiltroLdap(filtros),
            SearchScope.Subtree,
            AtributosDirectorio)
        { SizeLimit = 200 }; // plantel declarado: 200 empleados (STK-004)

        var respuesta = (SearchResponse)Conexion().SendRequest(peticion);

        var tarjetas = new List<TarjetaDirectorio>(respuesta.Entries.Count);
        foreach (SearchResultEntry entrada in respuesta.Entries)
        {
            tarjetas.Add(new TarjetaDirectorio(
                SamAccountName: Valor(entrada, "sAMAccountName") ?? string.Empty,
                Nombre: Valor(entrada, "displayName"),
                Puesto: Valor(entrada, "title"),
                Departamento: Valor(entrada, "department"),
                Oficina: Valor(entrada, "physicalDeliveryOfficeName"),
                Email: Valor(entrada, "mail"),
                TelefonoExtension: Valor(entrada, "telephoneNumber")));
        }

        return tarjetas;
    }

    public string GetFullName(string sAMAccountName)
    {
        var peticion = new SearchRequest(
            _opciones.BaseDn,
            ComponeAnd([EsPersona(), Igual("sAMAccountName", sAMAccountName)]),
            SearchScope.Subtree,
            "displayName")
        { SizeLimit = 1 };

        var respuesta = (SearchResponse)Conexion().SendRequest(peticion);
        return respuesta.Entries.Count == 0
            ? string.Empty // atributo no relleno (CON-011): sin valor inventado
            : Valor(respuesta.Entries[0], "displayName") ?? string.Empty;
    }

    /// <summary>Traduce los filtros declarados de FR-011 a un filtro LDAP de
    /// solo lectura. Nombre = coincidencia parcial sobre displayName;
    /// departamento/oficina = igualdad; extensión = igualdad EXACTA (V3 UC-011).</summary>
    internal static string ComponeFiltroLdap(FiltrosDirectorio filtros)
    {
        var clausulas = new List<string> { EsPersona() };

        if (!string.IsNullOrWhiteSpace(filtros.NombreContiene))
            clausulas.Add($"(displayName={Escapa(filtros.NombreContiene)}*)");
        if (!string.IsNullOrWhiteSpace(filtros.Departamento))
            clausulas.Add(Igual("department", filtros.Departamento));
        if (!string.IsNullOrWhiteSpace(filtros.Oficina))
            clausulas.Add(Igual("physicalDeliveryOfficeName", filtros.Oficina));
        if (!string.IsNullOrWhiteSpace(filtros.ExtensionExacta))
            clausulas.Add(Igual("telephoneNumber", filtros.ExtensionExacta));

        return ComponeAnd(clausulas);
    }

    private static string EsPersona() => "(objectCategory=person)";
    private static string Igual(string atributo, string valor) => $"({atributo}={Escapa(valor)})";

    /// <summary>Una sola cláusula no se envuelve: (&...) sin contenido extra
    /// es igual de válida pero menos legible; dos o más se conjuntan.</summary>
    private static string ComponeAnd(IReadOnlyList<string> clausulas) =>
        clausulas.Count == 1 ? clausulas[0] : $"(&{string.Concat(clausulas)})";

    private static string Escapa(string valor) =>
        valor.Replace("\\", "\\5c").Replace("*", "\\2a")
             .Replace("(", "\\28").Replace(")", "\\29");

    private static string? Valor(SearchResultEntry entrada, string atributo)
    {
        if (!entrada.Attributes.Contains(atributo)) return null; // hueco tal cual (R001)
        var valor = (string)entrada.Attributes[atributo][0]!;
        return string.IsNullOrWhiteSpace(valor) ? null : valor; // relleno con blancos = hueco (CON-027)
    }

    private LdapConnection Conexion() => _conexion.Value;

    private LdapConnection CrearConexion()
    {
        var conexion = new LdapConnection(_opciones.Host)
        {
            AuthType = AuthType.Basic
        };
        conexion.SessionOptions.ProtocolVersion = 3;
        conexion.Timeout = TimeSpan.FromSeconds(5); // objetivo AC-003: < 10 s vivido
        conexion.Bind(new System.Net.NetworkCredential(_opciones.CuentaEnlace, _opciones.PasswordEnlace));
        return conexion;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_conexion.IsValueCreated) _conexion.Value.Dispose();
    }
}
