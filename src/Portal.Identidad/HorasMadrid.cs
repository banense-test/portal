namespace Portal.Identidad;

/// <summary>
/// Conversión Europe/Madrid → UTC — forma común en la frontera REST de cada
/// biblioteca de subsistema (ADR-008, CON-015). Ni la presentación ni la base
/// de datos convierten; la marca del cliente del fichaje (FR-013) cruza el
/// límite ya formada y se guarda en UTC. Cono horario único (CON-014): no hay
/// normalización multizona.
/// </summary>
public static class HorasMadrid
{
    public static readonly TimeZoneInfo Zona = CargaZona();

    /// <summary>Convierte una marca Europe/Madrid a UTC. La marca debe llevar
    /// el offset Europe/Madrid de su propia fecha — el servidor no adivina la
    /// zona (FR-013, ADR-008): un offset ajeno se rechaza, nunca se tolera.</summary>
    public static DateTimeOffset MadridAUtc(DateTimeOffset marcaMadrid)
    {
        var desplazamiento = Zona.GetUtcOffset(marcaMadrid); // la pared del reloj manda, no el offset del valor
        if (marcaMadrid.Offset != desplazamiento)
            throw new ArgumentException(
                "La marca debe llevar el offset Europe/Madrid de su fecha (FR-013, ADR-008).", nameof(marcaMadrid));
        return new DateTimeOffset(marcaMadrid.DateTime, desplazamiento).ToUniversalTime();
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
