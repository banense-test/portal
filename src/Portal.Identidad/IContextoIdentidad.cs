namespace Portal.Identidad;

/// <summary>
/// INT-001 «Contexto de identidad autenticada» — forma de mecanismo (ADR-007).
///COMP-005: el portal solo valida el token y lee roles de claims (CON-020);
/// la pertenencia al grupo HR de AD viaja federada en claims (CON-026).
/// Precondición de toda operación: el middleware OIDC validó el token.
/// </summary>
public interface IContextoIdentidad
{
    /// <summary>Identidad de la sesión autenticada. Nunca consulta AD
    /// sincrónicamente en el camino del fichaje (camino corto, NFR-001).</summary>
    SesionAutenticada ObtenerSesion();

    /// <summary>true solo si la pertenencia al grupo HR de AD viaja en
    /// claims (CON-026). La guarda la evalúa el ApiController en cada escritura.</summary>
    bool IsGrupoHR();

    /// <summary>sAMAccountName de la sesión — el EmployeeId de la exportación
    /// CSV (CON-004).</summary>
    string GetSAMAccountName();
}
