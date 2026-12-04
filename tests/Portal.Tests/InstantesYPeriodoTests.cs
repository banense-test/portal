using Portal.Clockings;
using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// El instante sin ambiguedad y el mes natural — R007, SS-R-07, SS-R-09
// ===========================================================================

public sealed class InstantesYPeriodoTests
{
    private static readonly TimeZoneInfo Zona = ZonaDeMadrid.Resolver();

    [Fact]
    public void La_ventana_del_mes_va_de_medianoche_a_la_ultima_fraccion_en_Madrid()
    {
        // El borde superior es el ultimo tick del ultimo dia en Madrid, no el
        // segundo exacto: una marca a las 23:59:59.5 del ultimo dia del mes
        // pertenece al mes y no puede quedar fuera.
        var v = CalculadoraDePeriodo.VentanaEnMadrid(PeriodoMensual.De(2026, 6), Zona);

        var desdeLocal = TimeZoneInfo.ConvertTime(v.Desde, Zona);
        var hastaLocal = TimeZoneInfo.ConvertTime(v.Hasta, Zona);

        Assert.Equal(new DateOnly(2026, 6, 1), DateOnly.FromDateTime(desdeLocal.DateTime));
        Assert.Equal(0, desdeLocal.Hour);
        Assert.Equal(0, desdeLocal.Minute);
        Assert.Equal(0, desdeLocal.Second);

        Assert.Equal(new DateOnly(2026, 6, 30), DateOnly.FromDateTime(hastaLocal.DateTime));
        Assert.Equal(23, hastaLocal.Hour);
        Assert.Equal(59, hastaLocal.Minute);
        Assert.Equal(59, hastaLocal.Second);
        Assert.Equal(TimeSpan.FromDays(1).Ticks - 1, hastaLocal.TimeOfDay.Ticks);
    }

    [Fact]
    public void Un_borde_calculado_en_UTC_perderia_la_ultima_hora_del_mes_y_este_no()
    {
        // 30 de junio a las 23:30 en Madrid es 21:30 UTC. Con la ventana del mes
        // en UTC esa marca quedaria FUERA del mes que le corresponde.
        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(PeriodoMensual.De(2026, 6), Zona);
        var marca = new DateTimeOffset(2026, 6, 30, 21, 30, 0, TimeSpan.Zero);

        Assert.InRange(marca, ventana.Desde, ventana.Hasta);
    }

    [Fact]
    public void La_primera_hora_del_mes_siguiente_no_entra_en_el_mes_anterior()
    {
        // 1 de julio a las 00:30 en Madrid es 30 de junio a las 22:30 UTC: en UTC
        // caeria en junio y en Madrid no. El borde se calcula en Madrid.
        var junio = CalculadoraDePeriodo.VentanaEnMadrid(PeriodoMensual.De(2026, 6), Zona);
        var primeraDeJulio = new DateTimeOffset(2026, 6, 30, 22, 30, 0, TimeSpan.Zero);

        Assert.True(primeraDeJulio > junio.Hasta);
    }

    [Fact]
    public void Las_dos_marcas_de_la_hora_repetida_de_octubre_son_instantes_distintos()
    {
        // R007: la hora 02:30 del 25 de octubre de 2026 ocurre dos veces en
        // Madrid. Como el instante se guarda absoluto, las dos son
        // distinguibles; si se guardara hora local, serian la misma.
        var primera = new DateTimeOffset(2026, 10, 25, 0, 30, 0, TimeSpan.Zero); // 02:30 CEST (UTC+2)
        var segunda = new DateTimeOffset(2026, 10, 25, 1, 30, 0, TimeSpan.Zero); // 02:30 CET (UTC+1)

        Assert.NotEqual(primera, segunda);

        var localPrimera = TimeZoneInfo.ConvertTime(primera, Zona);
        var localSegunda = TimeZoneInfo.ConvertTime(segunda, Zona);

        Assert.Equal(2, localPrimera.Hour);
        Assert.Equal(30, localPrimera.Minute);
        Assert.Equal(2, localSegunda.Hour);
        Assert.Equal(30, localSegunda.Minute);

        // Y las dos son del mismo dia local: la distincion no la da la fecha,
        // la da el instante absoluto.
        Assert.Equal(CalculadoraDePeriodo.DiaLocal(primera, Zona), CalculadoraDePeriodo.DiaLocal(segunda, Zona));
    }

    [Fact]
    public async Task El_CSV_rinde_la_marca_de_la_hora_repetida_en_hora_local()
    {
        // SS-R-09: la noche del cambio de hora tiene su propio caso, con la marca
        // en la hora repetida y el CSV comprobado.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, ahora: new DateTimeOffset(2026, 11, 2, 10, 0, 0, TimeSpan.Zero));

        await a.Fichajes.FicharAsync(
            Arnés.Empleado(),
            TipoDeMarca.Entrada,
            new DateTimeOffset(2026, 10, 25, 0, 30, 0, TimeSpan.Zero),
            Guid.NewGuid());

        await using var csv = await a.Fichajes.ExportarMesAsync(PeriodoMensual.De(2026, 10));
        using var lector = new StreamReader(csv);
        var texto = await lector.ReadToEndAsync();

        Assert.Contains("2026-10-25,02:30:00", texto);
    }

    [Fact]
    public void La_composicion_de_una_hora_local_usa_el_desplazamiento_de_Madrid()
    {
        // Junio es verano en Madrid (UTC+2): las 14:00 locales son las 12:00 UTC.
        var instante = CalculadoraDePeriodo.Componer(new DateOnly(2026, 6, 18), new TimeOnly(14, 0), Zona);

        Assert.Equal(new DateTimeOffset(2026, 6, 18, 12, 0, 0, TimeSpan.Zero), instante);
    }

    [Fact]
    public void El_estado_de_un_dia_se_deriva_y_no_se_guarda()
    {
        // Un dia con una marca de RRHH es Corregido: el estado sale de las
        // marcas, no de una columna que pueda desviarse.
        var marca = new MarcaDeFichaje(
            Guid.NewGuid(),
            Arnés.Empleado(),
            TipoDeMarca.Entrada,
            new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero),
            new DateOnly(2026, 6, 18),
            Guid.NewGuid(),
            OrigenDeMarca.CorreccionRrhh);

        var dia = CompositorDeDias.DelDia([marca], Zona);

        Assert.Equal(EstadoDelDia.Corregido, dia.Estado);
    }

    [Fact]
    public void El_tipo_esperado_alterna_entrada_y_salida_y_luego_no_admite_mas()
    {
        var vacio = new DiaDeFichaje(new DateOnly(2026, 6, 18), null, null, EstadoDelDia.SinMarcas, null);
        Assert.Equal(TipoDeMarca.Entrada, ValidadorDeSecuencia.TipoEsperado(vacio));
        Assert.True(ValidadorDeSecuencia.Admite(vacio, TipoDeMarca.Entrada));
        Assert.False(ValidadorDeSecuencia.Admite(vacio, TipoDeMarca.Salida));

        var entrada = new MarcaDeFichaje(
            Guid.NewGuid(), Arnés.Empleado(), TipoDeMarca.Entrada,
            DateTimeOffset.UtcNow, new DateOnly(2026, 6, 18), Guid.NewGuid(), OrigenDeMarca.Empleado);
        var enProgreso = new DiaDeFichaje(new DateOnly(2026, 6, 18), entrada, null, EstadoDelDia.EnProgreso, null);

        Assert.Equal(TipoDeMarca.Salida, ValidadorDeSecuencia.TipoEsperado(enProgreso));

        var salida = entrada with { Id = Guid.NewGuid(), Tipo = TipoDeMarca.Salida };
        var completo = new DiaDeFichaje(new DateOnly(2026, 6, 18), entrada, salida, EstadoDelDia.Completo, TimeSpan.FromHours(8));

        Assert.Null(ValidadorDeSecuencia.TipoEsperado(completo));
        Assert.False(ValidadorDeSecuencia.Admite(completo, TipoDeMarca.Entrada));
    }

    [Fact]
    public void El_CSV_entrecomilla_un_campo_con_coma_o_comilla()
    {
        Assert.Equal("\"Prado, Luis\"", EscritorDeInformeCsv.Escapar("Prado, Luis"));
        Assert.Equal("\"dice \"\"hola\"\"\"", EscritorDeInformeCsv.Escapar("dice \"hola\""));
        Assert.Equal("Ana", EscritorDeInformeCsv.Escapar("Ana"));
    }
}
