namespace Portal.Directory;

/// <summary>
/// CLS-020 — la conexion con AD, leida de configuracion y nunca de codigo.
///
/// Estos cinco valores no se versionan con valor real: son los marcadores de
/// CON-014 y los pone Infraestructura en el despliegue. Un literal en codigo es
/// el defecto que hace fallar CON-014 en el despliegue, cuando ya nadie lo busca.
/// </summary>
public sealed class ConfiguracionDeLdap
{
    public string Host { get; init; } = string.Empty;

    public int Port { get; init; } = 389;

    public string BaseDn { get; init; } = string.Empty;

    public string BindUser { get; init; } = string.Empty;

    public string BindPassword { get; init; } = string.Empty;

    public MapaDeAtributosDeAd MapaDeAtributos { get; init; } = new();

    /// <summary>
    /// El arranque falla de forma explicita si falta un valor obligatorio. Un
    /// valor ausente sustituido por un valor por defecto produce un portal que
    /// arranca contra el sistema equivocado (CONTRIBUTING 4.9).
    /// </summary>
    public void Validar()
    {
        var faltan = new List<string>();

        if (string.IsNullOrWhiteSpace(Host)) faltan.Add("Ldap:Host");
        if (string.IsNullOrWhiteSpace(BaseDn)) faltan.Add("Ldap:BaseDn");
        if (string.IsNullOrWhiteSpace(BindUser)) faltan.Add("Ldap:BindUser");

        MapaDeAtributos.Validar();

        if (faltan.Count > 0)
        {
            throw new InvalidOperationException(
                $"Falta configuracion obligatoria del directorio: {string.Join(", ", faltan)}.");
        }
    }
}
