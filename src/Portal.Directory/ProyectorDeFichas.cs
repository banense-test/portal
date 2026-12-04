using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-017 — la proyeccion: lo que AD tiene mas la categoria que solo el portal
/// posee.
///
/// Un atributo que AD devuelve vacio se proyecta vacio y la ficha NO se omite
/// (SS-U-08, R001). Ni valor por defecto ni entrada oculta: el portal no inventa
/// un dato corporativo que no posee (CON-012).
/// </summary>
public static class ProyectorDeFichas
{
    public static IReadOnlyList<FichaDeEmpleado> Proyectar(
        IReadOnlyList<AtributosDeAd> atributos,
        IReadOnlyDictionary<IdDeAd, CategoriaDeTrabajador> categorias)
    {
        return atributos
            .Select(a => ProyectarUna(
                a,
                categorias.TryGetValue(a.Identificador, out var categoria) ? categoria : null))
            .ToList();
    }

    public static FichaDeEmpleado ProyectarUna(AtributosDeAd atributos, CategoriaDeTrabajador? categoria) =>
        new(
            atributos.Identificador,
            atributos.Nombre,
            VacioComoNulo(atributos.Puesto),
            VacioComoNulo(atributos.Departamento),
            VacioComoNulo(atributos.Oficina),
            VacioComoNulo(atributos.Email),
            VacioComoNulo(atributos.Extension),
            categoria);

    /// <summary>
    /// El criterio se aplica sobre la proyeccion y no dentro del filtro LDAP.
    /// El cuarto control filtra sobre la categoria, que el portal posee por
    /// FR-010; si se aplicara en AD, el puerto tendria que conocer la tabla de
    /// categorias y la frontera de AD dejaria de ser solo lectura de AD.
    /// </summary>
    public static IReadOnlyList<FichaDeEmpleado> AplicarCriterio(
        IReadOnlyList<FichaDeEmpleado> fichas,
        CriterioDeBusqueda criterio)
    {
        var consulta = fichas.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(criterio.Nombre))
        {
            var buscado = criterio.Nombre.Trim();
            consulta = consulta.Where(f => f.Nombre.Contains(buscado, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(criterio.Departamento))
        {
            var buscado = criterio.Departamento.Trim();
            consulta = consulta.Where(f => f.Departamento is not null
                && f.Departamento.Contains(buscado, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(criterio.Oficina))
        {
            var buscado = criterio.Oficina.Trim();
            consulta = consulta.Where(f => f.Oficina is not null
                && f.Oficina.Contains(buscado, StringComparison.OrdinalIgnoreCase));
        }

        if (criterio.Categoria is { } categoria)
        {
            consulta = consulta.Where(f => f.Categoria == categoria);
        }

        return consulta
            .OrderBy(f => f.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>Un hueco de AD llega como ausencia, no como cadena vacia: la pantalla pinta una raya (SS-U-08).</summary>
    private static string? VacioComoNulo(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
