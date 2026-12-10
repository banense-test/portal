namespace Portal.Identidad;

/// <summary>
/// INT-002 «Lectura LDAP del directorio» — forma de mecanismo (ADR-007).
/// Superficie de solo lectura sobre AD (CON-001): el portal nunca escribe en AD.
/// Los seis atributos del directorio (CON-012) se leen aquí; los huecos
/// (R001) se devuelven tal cual, sin valor inventado (CON-011).
/// Los sustitutos OIDC y LDAP de CON-027 se sitúan TRAS estas interfaces.
/// </summary>
public interface ILecturaLdapDirectorio
{
    /// <summary>Busca entradas de persona con los filtros declarados de FR-011.
    /// Solo lectura: devuelve entradas con huecos tal cual (R001).
    /// Un bind fallido no inventa valores: propaga el fallo.</summary>
    IReadOnlyList<TarjetaDirectorio> BuscarEmpleados(FiltrosDirectorio filtros);

    /// <summary>FullName del empleado o cadena vacía si el atributo no está
    /// relleno (CON-011: sin valor inventado).</summary>
    string GetFullName(string sAMAccountName);
}
