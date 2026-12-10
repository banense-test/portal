namespace Portal.Jornada;

/// <summary>CLS-019 ClockingRecord — TBL-001. La clave de idempotencia es única
/// (FR-013) y es NULL solo en filas escritas por UC-005 (régimen de correcciones);
/// las marcas se guardan en UTC (CON-015); el par pertenece a una única fecha
/// natural Europe/Madrid (CON-007).</summary>
public sealed record ClockingRecord(
    long IdFichaje,
    string SamAccountName,
    string Extremo,
    DateTimeOffset MarcaUtc,
    DateOnly FechaNatural,
    string? ClaveIdempotencia);

/// <summary>CLS-005 ParJornada — value object del régimen CON-007: como máximo
/// un par por empleado y día natural; el par nunca cruza la medianoche.</summary>
public sealed record ParJornada(
    string SamAccountName,
    DateOnly FechaNatural,
    DateTimeOffset? EntradaUtc,
    DateTimeOffset? SalidaUtc)
{
    public bool ParCompleto => EntradaUtc is not null && SalidaUtc is not null;
    public bool ParAbierto => EntradaUtc is not null && SalidaUtc is null;
}

/// <summary>Confirmación de UC-001 (FR-001, FR-013): el empleado ve LA HORA
/// PULSADA, nunca la de recepción (CON-030, AC-005). El POST repetido devuelva
/// LA MISMA confirmación — deduplicación como éxito con resultado conocido.</summary>
public sealed record ConfirmacionFichaje(
    string SamAccountName,
    string Extremo,
    DateTimeOffset HoraPulsadaMadrid,
    DateTimeOffset MarcaUtcGuardada,
    long IdFichaje);

/// <summary>Comando de corrección/inserto de UC-005 (FR-005, CON-008): extremos
/// en hora Europe/Madrid ya formada, motivo exigido en texto libre; el par se
/// mantiene en una única fecha natural (CON-007).</summary>
public sealed record CorreccionCommand(
    string SamEmpleado,
    DateOnly FechaNatural,
    DateTimeOffset? EntradaMadrid,
    DateTimeOffset? SalidaMadrid,
    string Motivo);

/// <summary>Resultado de UC-005 para RRHH: el original solo vive en el rastro
/// (CON-008); el nombre viene de AD por LDAP (CON-012), sin copia local.</summary>
public sealed record ResultadoCorreccion(
    string SamEmpleado,
    DateOnly FechaNatural,
    string NombreCompleto,
    IReadOnlyList<long> IdsFichajes);

/// <summary>Rechazo por regla de negocio impuesta en el servidor — nunca
/// convención de pantalla (Logical View del SAD).</summary>
public sealed class FichajeReglaException(string mensaje) : InvalidOperationException(mensaje);
