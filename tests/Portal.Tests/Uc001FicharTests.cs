using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// UC-001 Fichar Entrada/Salida — FR-001, FR-011, CON-021, CON-022, AC-005
// ===========================================================================

/// <summary>
/// Caja negra: el caso de uso se verifica contra su especificacion, sin mirar
/// como esta escrito. Un empleado ficha entrada, luego salida, y el dia queda
/// completo.
/// </summary>
public sealed class Uc001CajaNegraTests
{
    [Fact]
    public async Task Un_empleado_ficha_entrada_y_salida_y_el_dia_queda_completo()
    {
        var a = new Arnés();
        var yo = Arnés.Empleado();

        var entrada = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 14, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.False(entrada.EsReintento);
        Assert.Equal(TipoDeMarca.Entrada, entrada.Marca.Tipo);

        var salida = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 2, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.Equal(TipoDeMarca.Salida, salida.Marca.Tipo);

        var dia = await a.Fichajes.EstadoDelDiaAsync(yo);
        Assert.NotNull(dia.Entrada);
        Assert.NotNull(dia.Salida);
        Assert.Equal(EstadoDelDia.Completo, dia.Estado);
        Assert.NotNull(dia.HorasComputadas);
    }

    [Fact]
    public async Task La_hora_registrada_es_la_que_envio_el_cliente_y_no_la_de_recepcion()
    {
        // CON-021: si el servidor sellara la recepcion, el rastro registraria
        // algo que no ocurrio. El reloj del servidor esta a otra hora a
        // proposito; la marca tiene que conservar la del cliente.
        var a = new Arnés(ahora: new DateTimeOffset(2026, 6, 18, 9, 30, 0, TimeSpan.Zero));
        var pulsado = new DateTimeOffset(2026, 6, 18, 6, 14, 7, TimeSpan.Zero);

        var resultado = await a.Fichajes.FicharAsync(Arnés.Empleado(), TipoDeMarca.Entrada, pulsado, Guid.NewGuid());

        Assert.Equal(pulsado, resultado.Marca.InstantePulsacion);
    }

    [Fact]
    public async Task Un_reintento_de_la_misma_pulsacion_no_crea_una_segunda_marca_y_conserva_la_hora_original()
    {
        // AC-005: cinco reintentos de la misma pulsacion dejan exactamente una
        // fila, y su hora es la del clic y no la del ultimo intento.
        var a = new Arnés();
        var yo = Arnés.Empleado();
        var clave = Guid.NewGuid();
        var pulsado = new DateTimeOffset(2026, 6, 18, 6, 14, 0, TimeSpan.Zero);

        await a.Fichajes.FicharAsync(yo, TipoDeMarca.Entrada, pulsado, clave);

        for (var intento = 1; intento <= 4; intento++)
        {
            var reintento = await a.Fichajes.FicharAsync(
                yo,
                TipoDeMarca.Entrada,
                pulsado.AddSeconds(intento * 30),
                clave);

            Assert.True(reintento.EsReintento);
            Assert.Equal(pulsado, reintento.Marca.InstantePulsacion);
        }

        var dia = await a.Fichajes.EstadoDelDiaAsync(yo);
        Assert.Equal(pulsado, dia.Entrada!.InstantePulsacion);
        Assert.Null(dia.Salida);
    }

    [Fact]
    public async Task Dos_pulsaciones_del_mismo_empleado_son_dos_actos_y_no_se_pisan()
    {
        // FR-011: la clave es por PULSACION, no por empleado. Dos pulsaciones
        // del mismo empleado llevan claves distintas y producen dos marcas,
        // porque son dos actos —entrada y salida—.
        var a = new Arnés();
        var yo = Arnés.Empleado();

        var entrada = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        var salida = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.False(entrada.EsReintento);
        Assert.False(salida.EsReintento);
        Assert.NotEqual(entrada.Marca.Id, salida.Marca.Id);
    }

    [Fact]
    public async Task El_historico_del_mes_en_curso_trae_los_dias_del_empleado()
    {
        var a = new Arnés(ahora: new DateTimeOffset(2026, 6, 18, 10, 0, 0, TimeSpan.Zero));
        var yo = Arnés.Empleado();

        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 17, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 17, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var mes = await a.Fichajes.MesEnCursoAsync(yo);

        Assert.Single(mes);
        Assert.Equal(new DateOnly(2026, 6, 17), mes[0].FechaLocal);
        Assert.Equal(EstadoDelDia.Completo, mes[0].Estado);
    }
}

/// <summary>
/// Caja blanca: cada rama de decision se ejerce por separado. La rama del
/// reintento se distingue de la de insercion, no solo el resultado final.
/// </summary>
public sealed class Uc001CajaBlancaTests
{
    [Fact]
    public async Task Rama_de_insercion_la_clave_es_nueva_y_EsReintento_es_falso()
    {
        var a = new Arnés();

        var r = await a.Fichajes.FicharAsync(
            Arnés.Empleado(), TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.False(r.EsReintento);
        Assert.Equal(OrigenDeMarca.Empleado, r.Marca.Origen);
    }

    [Fact]
    public async Task Rama_de_reintento_la_clave_ya_existe_y_devuelve_la_marca_guardada()
    {
        // Esta rama es la que AC-005 mide y la que una prueba de camino feliz no
        // toca. Se ejerce la SEGUNDA llamada, no la primera.
        var a = new Arnés();
        var yo = Arnés.Empleado();
        var clave = Guid.NewGuid();

        var primera = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), clave);
        var segunda = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 4, 0, TimeSpan.Zero), clave);

        Assert.True(segunda.EsReintento);
        Assert.Equal(primera.Marca.Id, segunda.Marca.Id);
    }

    [Fact]
    public async Task Rama_de_validacion_el_tipo_no_es_el_esperado_y_se_rechaza()
    {
        var a = new Arnés();
        var yo = Arnés.Empleado();

        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        await Assert.ThrowsAsync<SecuenciaInvalidaException>(() =>
            a.Fichajes.FicharAsync(
                yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 5, 0, TimeSpan.Zero), Guid.NewGuid()));
    }

    [Fact]
    public async Task La_validacion_ocurre_despues_del_arbitraje_de_la_clave()
    {
        // Es el orden que hace funcionar el reintento: una pulsacion ya
        // registrada devuelve su marca aunque el dia ya tenga ese tipo cubierto.
        // Si se validara primero, AC-005 se rompe sin que el camino feliz lo vea.
        var a = new Arnés();
        var yo = Arnés.Empleado();
        var clave = Guid.NewGuid();
        var pulsado = new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero);

        await a.Fichajes.FicharAsync(yo, TipoDeMarca.Entrada, pulsado, clave);

        // La salida ya esta puesta: la entrada repetida solo puede resolverse
        // como reintento.
        await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var reintento = await a.Fichajes.FicharAsync(yo, TipoDeMarca.Entrada, pulsado, clave);

        Assert.True(reintento.EsReintento);
        Assert.Equal(pulsado, reintento.Marca.InstantePulsacion);
    }

    [Fact]
    public async Task Un_doble_clic_con_dos_claves_deja_una_sola_marca_del_mismo_tipo()
    {
        // La unicidad por dia y tipo es la que absorbe el segundo clic cuando el
        // navegador genero dos claves: la clave no lo cubre y el esquema si.
        var a = new Arnés();
        var yo = Arnés.Empleado();

        var uno = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        var dos = await a.Fichajes.FicharAsync(
            yo, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 1, TimeSpan.Zero), Guid.NewGuid());

        Assert.Equal(uno.Marca.Id, dos.Marca.Id);
        Assert.True(dos.EsReintento);
    }
}
