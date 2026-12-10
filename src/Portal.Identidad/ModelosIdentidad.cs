namespace Portal.Identidad;

/// <summary>Identidad autenticada que entrega INT-001 (CON-020): el portal
/// lee la identidad y el rol de claims; ninguna copia local de persona (CON-012).</summary>
public sealed record SesionAutenticada(
    string SamAccountName,
    string NombreCompleto,
    bool MiembroGrupoHr);

/// <summary>Filtros de búsqueda declarados por FR-011: nombre, departamento u
/// oficina — más la búsqueda por valor exacto de extensión impuesta por la
/// especificación V3 de UC-011 del Design Model.</summary>
public sealed record FiltrosDirectorio(
    string? NombreContiene = null,
    string? Departamento = null,
    string? Oficina = null,
    string? ExtensionExacta = null);

/// <summary>Tarjeta del directorio: siete campos, seis de AD (CON-012) y la
/// columna de categoría la compone COMP-004 desde COMP-007 (fuera de este mecanismo).
/// Un hueco de AD es null — «—» lo pinta la presentación, nunca un valor inventado
/// (CON-011, CON-013).</summary>
public sealed record TarjetaDirectorio(
    string SamAccountName,
    string? Nombre,
    string? Puesto,
    string? Departamento,
    string? Oficina,
    string? Email,
    string? TelefonoExtension);
