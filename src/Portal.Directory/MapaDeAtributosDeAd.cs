namespace Portal.Directory;

/// <summary>
/// CLS-018 — los nombres de atributo de AD, en un solo sitio.
///
/// Todos vienen de Ldap:AttributeMap y NINGUNO es un valor por defecto en la
/// propiedad: un nombre inventado en codigo es el defecto que hace fallar
/// CON-014 en el despliegue, cuando ya nadie lo busca (CONTRIBUTING 4.9). Es el
/// unico lugar donde una divergencia entre el directorio sustituto y el AD real
/// se corrige, y por eso R004 se retira sin tocar una linea de logica (ADR-002).
///
/// El identificador entra en el mapa por la misma razon que los otros seis: era
/// el ultimo nombre de atributo literal en codigo (Implementation Model#F4).
/// </summary>
public sealed class MapaDeAtributosDeAd
{
    public string Identificador { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Puesto { get; init; } = string.Empty;

    public string Departamento { get; init; } = string.Empty;

    public string Oficina { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Extension { get; init; } = string.Empty;

    public void Validar()
    {
        var faltan = new List<string>();

        if (string.IsNullOrWhiteSpace(Identificador)) faltan.Add(nameof(Identificador));
        if (string.IsNullOrWhiteSpace(Nombre)) faltan.Add(nameof(Nombre));
        if (string.IsNullOrWhiteSpace(Puesto)) faltan.Add(nameof(Puesto));
        if (string.IsNullOrWhiteSpace(Departamento)) faltan.Add(nameof(Departamento));
        if (string.IsNullOrWhiteSpace(Oficina)) faltan.Add(nameof(Oficina));
        if (string.IsNullOrWhiteSpace(Email)) faltan.Add(nameof(Email));
        if (string.IsNullOrWhiteSpace(Extension)) faltan.Add(nameof(Extension));

        if (faltan.Count > 0)
        {
            throw new InvalidOperationException(
                $"Ldap:AttributeMap tiene atributos sin nombre: {string.Join(", ", faltan)}.");
        }
    }
}
