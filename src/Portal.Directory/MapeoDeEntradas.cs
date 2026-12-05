using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-019 — de los valores que AD devuelve a la entrada del puerto.
///
/// Es la mitad del adaptador que decide que significa un atributo ausente, y por
/// eso esta separada del protocolo: la propiedad que SS-U-08 fija —un hueco de AD
/// llega como hueco y no como valor por defecto ni como entrada omitida— se
/// ejerce contra un diccionario, sin red y sin directorio (Implementation
/// Model#F5, R001).
/// </summary>
public static class MapeoDeEntradas
{
    /// <summary>Devuelve null cuando la entrada no trae identificador: sin identificador no hay persona.</summary>
    public static AtributosDeAd? Proyectar(IReadOnlyDictionary<string, string?> valores, MapaDeAtributosDeAd mapa)
    {
        var identificador = Texto(valores, mapa.Identificador);
        if (string.IsNullOrWhiteSpace(identificador))
        {
            return null;
        }

        return new AtributosDeAd(
            IdDeAd.Desde(identificador),
            Texto(valores, mapa.Nombre) ?? identificador,
            Texto(valores, mapa.Puesto),
            Texto(valores, mapa.Departamento),
            Texto(valores, mapa.Oficina),
            Texto(valores, mapa.Email),
            Texto(valores, mapa.Extension));
    }

    /// <summary>Un atributo que AD no devuelve se devuelve ausente, nunca vacio rellenado.</summary>
    private static string? Texto(IReadOnlyDictionary<string, string?> valores, string atributo) =>
        valores.TryGetValue(atributo, out var valor) && !string.IsNullOrWhiteSpace(valor)
            ? valor
            : null;
}
