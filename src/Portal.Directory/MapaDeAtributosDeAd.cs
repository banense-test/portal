namespace Portal.Directory;

/// <summary>
/// CLS-018 — los seis nombres de atributo de AD, en un solo sitio.
///
/// Los seis vienen de Ldap:AttributeMap y nunca son literales en codigo: es el
/// unico lugar donde una divergencia entre el directorio sustituto y el AD real
/// se corrige, y por eso R004 se retira sin tocar una linea de codigo (CON-014,
/// ADR-002).
/// </summary>
public sealed class MapaDeAtributosDeAd
{
    public string Nombre { get; init; } = "displayName";

    public string Puesto { get; init; } = "title";

    public string Departamento { get; init; } = "department";

    public string Oficina { get; init; } = "physicalDeliveryOfficeName";

    public string Email { get; init; } = "mail";

    public string Extension { get; init; } = "telephoneNumber";

    public void Validar()
    {
        var faltan = new List<string>();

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
