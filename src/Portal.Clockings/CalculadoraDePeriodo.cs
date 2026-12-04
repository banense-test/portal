using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-014 — el borde del mes natural, calculado donde puede verse bien.
///
/// Un borde calculado en UTC pierde o duplica marcas en la ultima hora del mes
/// (SS-R-07). Aqui el borde es 00:00:00.000000 del primer dia y
/// 23:59:59.999999 del ultimo, ambos en Europe/Madrid.
///
/// Sin estado: la prueba de esta clase es una llamada con dos fechas y no
/// necesita base, ni reloj, ni sesion.
/// </summary>
public static class CalculadoraDePeriodo
{
    public static PeriodoMensual MesDeHoy(DateTimeOffset ahora, TimeZoneInfo zona)
    {
        var local = TimeZoneInfo.ConvertTime(ahora, zona);
        return PeriodoMensual.De(local.Year, local.Month);
    }

    public static VentanaDelPeriodo VentanaEnMadrid(PeriodoMensual periodo, TimeZoneInfo zona)
    {
        var primerDia = new DateTime(periodo.Anio, periodo.Mes, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var ultimoDia = new DateTime(
            periodo.Anio,
            periodo.Mes,
            DateTime.DaysInMonth(periodo.Anio, periodo.Mes),
            23,
            59,
            59,
            DateTimeKind.Unspecified).AddTicks(9_999_999);

        return new VentanaDelPeriodo(AEnOffset(primerDia, zona), AEnOffset(ultimoDia, zona));
    }

    /// <summary>La ventana de un dia local completo. Es la que acota el estado del dia y la unicidad por dia y tipo.</summary>
    public static VentanaDelPeriodo VentanaDelDia(DateOnly dia, TimeZoneInfo zona)
    {
        var desde = new DateTime(dia.Year, dia.Month, dia.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var hasta = desde.AddDays(1).AddTicks(-1);
        return new VentanaDelPeriodo(AEnOffset(desde, zona), AEnOffset(hasta, zona));
    }

    /// <summary>El dia local al que pertenece un instante. Es lo que se persiste en fecha_local y no se recalcula despues.</summary>
    public static DateOnly DiaLocal(DateTimeOffset instante, TimeZoneInfo zona)
    {
        var local = TimeZoneInfo.ConvertTime(instante, zona);
        return DateOnly.FromDateTime(local.DateTime);
    }

    /// <summary>El unico punto de conversion para mostrar: ninguna pagina convierte por su cuenta.</summary>
    public static DateTimeOffset AHoraLocal(DateTimeOffset instante, TimeZoneInfo zona) =>
        TimeZoneInfo.ConvertTime(instante, zona);

    /// <summary>
    /// Compone un instante a partir de fecha y hora locales. Lo usa la correccion:
    /// RRHH escribe «las 16:52 del 18 de junio», no un punto absoluto (UC-009).
    /// </summary>
    public static DateTimeOffset Componer(DateOnly fecha, TimeOnly hora, TimeZoneInfo zona)
    {
        var local = fecha.ToDateTime(hora, DateTimeKind.Unspecified);
        return AEnOffset(local, zona);
    }

    private static DateTimeOffset AEnOffset(DateTime localSinZona, TimeZoneInfo zona)
    {
        // La hora repetida de octubre es ambigua y la inexistente de marzo no
        // existe. GetUtcOffset resuelve la ambigua a la primera ocurrencia; para
        // la inexistente, se avanza hasta la primera hora valida en vez de
        // lanzar, porque rechazar una correccion por el reloj de la pared seria
        // culpar a RRHH de una propiedad del calendario.
        if (zona.IsInvalidTime(localSinZona))
        {
            localSinZona = localSinZona.AddHours(1);
        }

        var offset = zona.GetUtcOffset(localSinZona);
        return new DateTimeOffset(localSinZona, offset);
    }
}
