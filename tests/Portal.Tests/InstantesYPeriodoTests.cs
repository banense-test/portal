using Portal.Clockings;
using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// CLS-013 y CLS-014 — el instante sin ambiguedad, la ventana del mes y la
// rendicion del dia al tipo del contrato.
// R007: la noche del cambio de hora de octubre tiene su propio caso.
// ===========================================================================

public sealed class InstantesYPeriodoTests
{
    private static readonly TimeZoneInfo Madrid = ZonaDeMadrid.Resolver();

    [Fact]
    public void El_dia_local_se_calcula_en_Europe_Madrid_y_no_en_UTC()
    {
        // Las 23:30 UTC del 17 son la 01:30 del 18 en Madrid en verano: el dia
        // local no coincide con el dia UTC.
        var instante = new DateTimeOffset(2026, 6, 17, 23, 30, 0, TimeSpan.Zero);

        var dia = CalculadoraDePeriodo.DiaLocal(instante, Madrid);

        Assert.Equal(new DateOnly(2026, 6, 18), dia);
    }

    [Fact]
    public void La_ventana_del_mes_va_de_las_cero_a_las_veintitres_cincuenta_y_nueve_en_Madrid()
    {
        // FR-002: un borde calculado en UTC pierde o duplica marcas en la ultima
        // hora del mes.
        var periodo = PeriodoMensual.De(2026, 6);

        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, Madrid);

        var desdeLocal = TimeZoneInfo.ConvertTime(ventana.Desde, Madrid);
        var hastaLocal = TimeZoneInfo.ConvertTime(ventana.Hasta, Madrid);

        Assert.Equal(new DateTime(2026, 6, 1, 0, 0, 0), desdeLocal.DateTime);
        Assert.Equal(new DateTime(2026, 6, 30, 23, 59, 59), hastaLocal.DateTime.AddTicks(-(hastaLocal.Ticks % TimeSpan.TicksPerSecond)));
    }

    [Fact]
    public void Las_dos_marcas_de_la_hora_repetida_de_octubre_son_instantes_distintos()
    {
        // R007: la hora repetida solo es ambigua si se guardara hora local. El
        // instante es absoluto, de modo que las dos marcas de las 02:30 del 25 de
        // octubre se rinden distinguibles.
        var primera = new DateTimeOffset(2026, 10, 25, 0, 30, 0, TimeSpan.Zero);
        var segunda = new DateTimeOffset(2026, 10, 25, 1, 30, 0, TimeSpan.Zero);

        Assert.NotEqual(primera, segunda);
        Assert.Equal(CalculadoraDePeriodo.DiaLocal(primera, Madrid), CalculadoraDePeriodo.DiaLocal(segunda, Madrid));
    }

    [Fact]
    public void Componer_reconstruye_el_instante_desde_la_hora_local_de_RRHH()
    {
        // UC-009: RRHH escribe «las 16:52 del 18 de junio», no un punto absoluto.
        var instante = CalculadoraDePeriodo.Componer(new DateOnly(2026, 6, 18), new TimeOnly(16, 52), Madrid);

        var enMadrid = CalculadoraDePeriodo.AHoraLocal(instante, Madrid);

        Assert.Equal(new TimeOnly(16, 52), TimeOnly.FromDateTime(enMadrid.DateTime));
    }

    [Fact]
    public void Componer_un_dia_sin_marcas_devuelve_el_dia_que_se_le_pasa_y_no_la_hora_del_proceso()
    {
        // Implementation Model#F6: el dia de hoy entra por parametro. Una clase
        // de dominio estatica no consulta el reloj ambiente.
        var hoy = new DateOnly(2026, 12, 24);

        var dia = CompositorDeDias.DelDia([], Madrid, hoy);

        Assert.Equal(hoy, dia.FechaLocal);
        Assert.Equal(EstadoDelDia.SinMarcas, dia.Estado);
    }

    [Fact]
    public void Un_dia_sin_marcas_se_rinde_sin_horas_y_con_el_boton_de_entrada()
    {
        // ADR-008: la rendicion decide el boton y el texto, y ese es el unico
        // sitio donde el tipo de boton se calcula.
        var hoy = new DateOnly(2026, 12, 24);

        var dia = CompositorDeDias.APresentable(CompositorDeDias.DelDia([], Madrid, hoy), Madrid);

        Assert.Equal("\u2014", dia.Entrada);
        Assert.Equal("\u2014", dia.Salida);
        Assert.Equal("Sin fichajes", dia.Estado);
        Assert.Equal("Entrada", dia.TipoDeBoton);
        Assert.Equal("Fichar Entrada", dia.TextoDelBoton);
        Assert.Equal("btn btn-in", dia.ClaseDelBoton);
    }
}
