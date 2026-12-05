using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-019 — la construccion del filtro LDAP, separada del viaje por la red.
///
/// Vive aparte porque es la mitad del adaptador que SI se puede ejercer contra un
/// directorio sustituto (CON-014, Implementation Model#F5): el escapado de
/// RFC 4515 y la lista de atributos pedidos se comprueban sin abrir una conexion.
///
/// El filtro LLEVA el criterio y no trae el directorio para filtrarlo en memoria:
/// con 200 empleados el resultado seria el mismo y el defecto quedaria oculto
/// hasta una oficina mas grande (CONTRIBUTING 4.7).
/// </summary>
public static class FiltroLdap
{
    /// <summary>RFC 4515: un valor con caracteres especiales se escapa antes de entrar en el filtro.</summary>
    public static string Escapar(string valor) => valor
        .Replace("\\", "\\5c", StringComparison.Ordinal)
        .Replace("*", "\\2a", StringComparison.Ordinal)
        .Replace("(", "\\28", StringComparison.Ordinal)
        .Replace(")", "\\29", StringComparison.Ordinal)
        .Replace("\0", "\\00", StringComparison.Ordinal);

    /// <summary>El filtro que resuelve un conjunto de identificadores de AD.</summary>
    public static string PorIdentificadores(IReadOnlyCollection<IdDeAd> empleados, string atributoIdentificador)
    {
        var partes = empleados.Select(e => $"({atributoIdentificador}={Escapar(e.Valor)})").ToArray();

        return partes.Length == 1
            ? partes[0]
            : $"(|{string.Join(string.Empty, partes)})";
    }

    /// <summary>El filtro de la busqueda del directorio. La categoria no entra: es un dato del portal.</summary>
    public static string DeBusqueda(CriterioDeBusqueda criterio, MapaDeAtributosDeAd mapa)
    {
        var partes = new List<string>();

        if (!string.IsNullOrWhiteSpace(criterio.Nombre))
        {
            partes.Add($"({mapa.Nombre}=*{Escapar(criterio.Nombre.Trim())}*)");
        }

        if (!string.IsNullOrWhiteSpace(criterio.Departamento))
        {
            partes.Add($"({mapa.Departamento}={Escapar(criterio.Departamento.Trim())})");
        }

        if (!string.IsNullOrWhiteSpace(criterio.Oficina))
        {
            partes.Add($"({mapa.Oficina}={Escapar(criterio.Oficina.Trim())})");
        }

        return partes.Count switch
        {
            0 => "(objectClass=user)",
            1 => partes[0],
            _ => $"(&{string.Join(string.Empty, partes)})"
        };
    }

    /// <summary>
    /// Los SIETE atributos que la peticion pide, y no cinco ni seis: puesto y
    /// extension son los dos que R001 describe como huecos, y omitirlos de la
    /// peticion los devuelve ausentes por una razon que no esta en AD.
    /// </summary>
    public static string[] AtributosSolicitados(MapaDeAtributosDeAd mapa) =>
    [
        mapa.Identificador,
        mapa.Nombre,
        mapa.Puesto,
        mapa.Departamento,
        mapa.Oficina,
        mapa.Email,
        mapa.Extension
    ];
}
