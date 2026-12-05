using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// UC-009 Corregir o Insertar un Fichaje — FR-003, NFR-003, SS-R-08
// ===========================================================================

public sealed class Uc009Tests
{
    [Fact]
    public async Task Rrhh_inserta_la_salida_que_faltaba_con_su_motivo_y_queda_rastro()
    {
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01");
        var yo = Arnés.Empleado();

        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var resultado = await a.Fichajes.CorregirAsync(
            yo,
            new CorreccionDeFichaje(TipoDeMarca.Salida, new DateOnly(2026, 6, 18), new TimeOnly(14, 0), "Olvido fichar la salida"));

        Assert.True(resultado.Registrada);

        var dia = await a.Fichajes.EstadoDelDiaAsync(yo);
        Assert.Equal("Corregido por RRHH", dia.Estado);
        Assert.NotEqual("\u2014", dia.Salida);

        var rastro = await a.Almacen.CorreccionesAsync(resultado.MarcaId);
        var registro = Assert.Single(rastro);
        Assert.Equal(IdDeAd.Desde("rrhh-01"), registro.Actor);
        Assert.Equal("Olvido fichar la salida", registro.Motivo);
        Assert.NotEqual(string.Empty, registro.ValorAnterior);
        Assert.NotEqual(default, registro.InstanteActo);
    }

    [Fact]
    public async Task Una_correccion_sin_motivo_no_es_representable()
    {
        // El motivo es no anulable en el tipo: una correccion sin el no compila,
        // asi que el rechazo empieza en la firma y no en una comprobacion que
        // alguien puede olvidar (NFR-003, R006).
        Assert.Throws<MotivoRequeridoException>(() =>
            new CorreccionDeFichaje(TipoDeMarca.Salida, new DateOnly(2026, 6, 18), new TimeOnly(14, 0), "   "));
    }

    [Fact]
    public async Task Un_empleado_no_puede_corregir_un_fichaje()
    {
        var a = new Arnés(nivel: NivelDePermiso.Empleado);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            a.Fichajes.CorregirAsync(
                Arnés.Empleado(),
                new CorreccionDeFichaje(TipoDeMarca.Salida, new DateOnly(2026, 6, 18), new TimeOnly(14, 0), "motivo")));
    }

    [Fact]
    public async Task Corregir_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_ni_marca_ni_rastro()
    {
        // CR #11: el identificador se resuelve contra el directorio ANTES de abrir
        // la transaccion. Un rastro de un acto sobre nadie es lo que NFR-003
        // existe para impedir.
        var directorio = new DirectorioSustituto(
            [new AtributosDeAd(IdDeAd.Desde("emp-001"), "Ana", null, "IT", "Havana", null, null)]);

        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", directorio: directorio);
        var fantasma = IdDeAd.Desde("no-existe");

        await Assert.ThrowsAsync<EmpleadoNoResueltoException>(() =>
            a.Fichajes.CorregirAsync(
                fantasma,
                new CorreccionDeFichaje(TipoDeMarca.Entrada, new DateOnly(2026, 6, 18), new TimeOnly(8, 0), "motivo")));

        Assert.Empty(await a.Almacen.CorreccionesAsync());
        Assert.Empty(await a.Almacen.AccionesAsync());

        var marcas = await a.Almacen.DelPeriodoAsync(
            fantasma,
            new DateTimeOffset(2026, 6, 17, 22, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 6, 18, 21, 59, 59, TimeSpan.Zero));
        Assert.Empty(marcas);
    }

    [Fact]
    public async Task El_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria()
    {
        // SS-F-08 y ADR-004: NFR-003 audita la correccion de RRHH, no la
        // pulsacion. Una quinta ruta aqui cargaria el unico camino con umbral de
        // un segundo (SS-P-02).
        var a = new Arnés();
        var yo = Arnés.Empleado();

        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.Empty(await a.Almacen.CorreccionesAsync());
        Assert.Empty(await a.Almacen.AccionesAsync());
    }

    [Fact]
    public async Task Si_el_rastro_falla_la_marca_no_se_confirma()
    {
        // SS-R-08: accion sin rastro es el estado que el requisito prohibe. Se
        // ejerce la rama de rollback de la unidad de trabajo, que es el unico
        // modo de verificarla sin leer el codigo.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", auditoria: new AuditoriaQueFalla());
        var yo = Arnés.Empleado();

        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            a.Fichajes.CorregirAsync(
                yo,
                new CorreccionDeFichaje(TipoDeMarca.Salida, new DateOnly(2026, 6, 18), new TimeOnly(14, 0), "motivo")));

        var dia = await a.Fichajes.EstadoDelDiaAsync(yo);
        Assert.Equal("\u2014", dia.Salida);
        Assert.Equal("En progreso", dia.Estado);
    }

    [Fact]
    public async Task El_informe_mensual_trae_una_fila_por_marca_en_hora_local()
    {
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, ahora: new DateTimeOffset(2026, 7, 2, 10, 0, 0, TimeSpan.Zero));
        var yo = Arnés.Empleado();

        // 18 de junio a las 08:14 en Madrid = 06:14 UTC (verano, UTC+2).
        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 14, 0, TimeSpan.Zero), Guid.NewGuid());

        await using var csv = await a.Fichajes.ExportarMesAsync(PeriodoMensual.De(2026, 6));
        using var lector = new StreamReader(csv);
        var texto = await lector.ReadToEndAsync();

        var lineas = texto.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lineas.Length);
        Assert.Contains("2026-06-18,08:14:00", lineas[1]);
    }

    [Fact]
    public async Task Un_mes_sin_marcas_devuelve_el_csv_con_cabecera_y_sin_filas()
    {
        // CON-018: el portal arranca vacio. Un mes sin fichajes es un resultado
        // valido y no un error.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh);

        await using var csv = await a.Fichajes.ExportarMesAsync(PeriodoMensual.De(2026, 1));
        using var lector = new StreamReader(csv);
        var texto = await lector.ReadToEndAsync();

        var lineas = texto.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Single(lineas);
    }
}
