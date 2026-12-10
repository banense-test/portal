using Portal.Identidad;
using Xunit;

namespace Portal.Tests;

/// <summary>Dual coverage de la conversión ADR-008 (CON-015): la marca del
/// cliente del fichaje cruza el límite REST y se guarda en UTC./// White-box: cada rama de offset (verano +2, invierno +1) y las inválidas.</summary>
public class HorasMadridTests
{
    [Theory]
    [InlineData("2026-07-15T15:30:00+02:00", "13:30Z")] // horario de verano: Madrid +2
    [InlineData("2026-01-15T15:30:00+01:00", "14:30Z")] // horario de invierno: Madrid +1
    public void La_conversion_aplica_el_offset_de_la_fecha(string madrid, string esperado)
    {
        var utc = HorasMadrid.MadridAUtc(DateTimeOffset.Parse(madrid));
        Assert.Equal(esperado, utc.ToString("HH:mm'Z'"));
    }

    [Theory]
    [InlineData("2026-07-15T13:30:00+00:00", "15:30")]
    [InlineData("2026-01-15T14:30:00+00:00", "15:30")]
    public void La_lectura_en_Madrid_devuelve_la_hora_local(string utc, string esperado)
    {
        var madrid = HorasMadrid.UtcAMadrid(DateTimeOffset.Parse(utc));
        Assert.Equal(esperado, madrid.ToString("HH:mm"));
    }

    [Fact]
    public void La_pared_de_medianoche_conserva_su_fecha_natural_madrilena()
    {
        // CON-007: un par nunca cruza medianoche — la fecha natural vive en Madrid.
        var midnightMadrid = new DateTimeOffset(2026, 6, 22, 0, 0, 0, TimeSpan.FromHours(2)); // verano
        var utc = HorasMadrid.MadridAUtc(midnightMadrid);
        Assert.Equal(new DateTimeOffset(2026, 6, 21, 22, 0, 0, TimeSpan.Zero), utc);
    }

    [Fact]
    public void Una_marca_con_offset_ajeno_se_rechaza()
    {
        // El servidor no adivina la zona: la marca llega ya formada como Europe/Madrid (FR-013, ADR-008).
        Assert.Throws<ArgumentException>(
            () => HorasMadrid.MadridAUtc(new DateTimeOffset(2026, 6, 22, 8, 2, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void La_zona_carga_con_offset_base_CET()
    {
        // Rama de carga: IANA en CI/Linux, alternativa "W. Europe Standard Time" en el despliegue Windows (CON-003).
        Assert.Equal(TimeSpan.FromHours(1), HorasMadrid.Zona.BaseUtcOffset);
    }
}
