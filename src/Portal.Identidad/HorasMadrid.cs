namespace Portal.Identidad;

/// <summary>
/// Conversión Europe/Madrid → UTC — forma común en la frontera REST de cada
/// biblioteca de subsistema (ADR-008, CON-015). Ni la presentación ni la base
/// de datos convierten; la marca del cliente del fichaje (FR-013) cruza el
/// límite ya formada y se guarda en UTC. Cono horario único (CON-014): no hay
/// normalización multizona. Compila en Portal.Identidad y la reimplementación
/// de subsistema (si la hubiera) debe citar esta clase, no duplicarla.
/// </summary>
public static class HorasMadrid
{
    public static readonly TimeZoneInfo Zona = CargaZona();

    public static DateTimeOffset MadridAUtc(DateTimeOffset marcaMadrid)
    {
        var desplazamiento = Zona.GetUtcOffset(marcaMadrid);
        return marcaMadrid.ToUniversalTime() - desplazamiento - marcaMadrid.Offset != TimeSpan.Zero
            ? throw new ArgumentException("La marca debe llevar el offset Europe/Madrid de esa fecha.", nameof(marcaMadrid))
            : new DateTimeOffset(marcaMadrid.DateTime, desplazamiento).ToUniversalTime();
    }

    public static DateTimeOffset UtcAMadrid(DateTimeOffset marcaUtc) =>
        TimeZoneInfo.ConvertTime(marcaUtc, Zona);

    private static TimeZoneInfo CargaZona()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid"); }
        catch (TimeZoneNotFoundException)
        {
            // Windows: id alternativo del mismo cono (CON-014, CON-003 — despliegue en Windows Server).
            return TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        }
    }
}
