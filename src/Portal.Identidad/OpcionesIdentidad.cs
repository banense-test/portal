namespace Portal.Identidad;

/// <summary>Valores OIDC de marcador (CON-020, CON-027): issuer, client id y
/// client secret viven SOLO en configuración — nunca en código; los valores
/// reales los pone Infraestructura en el despliegue. Keycloak es externo al
/// proyecto: el portal solo registra cliente, redirige al login, valida el
/// token y lee los roles de sus claims.</summary>
public sealed class OpcionesOidc
{
    public const string Seccion = "Identidad:Oidc";
    public string Emisor { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}

/// <summary>Valores LDAP de marcador (CON-001, CON-027): host, cuenta de
/// enlace y base DN en configuración; el bind es de solo lectura.</summary>
public sealed class OpcionesLdap
{
    public const string Seccion = "Identidad:Ldap";
    public string Host { get; set; } = string.Empty;
    public string CuentaEnlace { get; set; } = string.Empty;
    public string PasswordEnlace { get; set; } = string.Empty;
    public string BaseDn { get; set; } = string.Empty;
}
