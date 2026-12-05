namespace Portal.Identity;

/// <summary>
/// Los cuatro valores de Oidc:* de la vista de despliegue, leidos de
/// configuracion y nunca de codigo (CON-014).
///
/// Ninguno tiene valor por defecto: un valor ausente sustituido en silencio
/// produce un portal que arranca contra el sistema equivocado, que es exactamente
/// el estado del que sale CR #4. El arranque falla de forma explicita.
/// </summary>
public sealed class ConfiguracionDeOidc
{
    public string Authority { get; init; } = string.Empty;

    public string ClientId { get; init; } = string.Empty;

    public string ClientSecret { get; init; } = string.Empty;

    public string RedirectUri { get; init; } = string.Empty;

    public string ReclamacionDeGrupos { get; init; } = string.Empty;

    public string GrupoDeRrhh { get; init; } = string.Empty;

    /// <summary>
    /// Falla si falta cualquiera de los valores obligatorios. No hay autoridad
    /// por defecto ni cadena vacia sustituida en silencio: un portal que arranca
    /// sin emisor arranca sin mecanismo de identidad (ADR-007).
    /// </summary>
    public void Validar()
    {
        var faltan = new List<string>();

        if (string.IsNullOrWhiteSpace(Authority)) faltan.Add("Oidc:Authority");
        if (string.IsNullOrWhiteSpace(ClientId)) faltan.Add("Oidc:ClientId");
        if (string.IsNullOrWhiteSpace(ClientSecret)) faltan.Add("Oidc:ClientSecret");
        if (string.IsNullOrWhiteSpace(RedirectUri)) faltan.Add("Oidc:RedirectUri");
        if (string.IsNullOrWhiteSpace(ReclamacionDeGrupos)) faltan.Add("Oidc:ReclamacionDeGrupos");
        if (string.IsNullOrWhiteSpace(GrupoDeRrhh)) faltan.Add("Oidc:GrupoDeRrhh");

        if (faltan.Count > 0)
        {
            throw new InvalidOperationException(
                $"Falta configuracion obligatoria de identidad: {string.Join(", ", faltan)}.");
        }

        if (!Uri.TryCreate(Authority, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException("Oidc:Authority no es una URL absoluta.");
        }
    }
}
