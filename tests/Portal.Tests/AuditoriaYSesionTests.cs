using Portal.Audit;
using Portal.Contracts;
using Portal.Identity;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// NFR-003, ADR-004 — las dos formas de auditoria, con casos separados.
// ===========================================================================

/// <summary>
/// NFR-003 nombra cinco rutas auditadas: publicar, editar, despublicar, cambiar
/// la categoria de un trabajador y corregir o insertar un fichaje. Las cuatro
/// primeras comparten forma y la quinta es la unica que lleva valor anterior y
/// motivo.
/// </summary>
public sealed class LasDosFormasDeAuditoriaTests
{
    [Fact]
    public async Task Cambiar_la_categoria_escribe_RegistroDeAccion_con_autor_y_marca_de_tiempo()
    {
        // Cuarta ruta auditada. La forma comun: autor, instante, accion y el
        // elemento afectado, que aqui es el identificador de AD.
        var ahora = new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero);
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh", ahora: ahora);
        var empleado = IdDeAd.Desde("emp-001");

        await a.Directorio.AsignarCategoriaAsync(empleado, CategoriaDeTrabajador.TiempoCompleto);

        var acciones = await a.Almacen.AccionesAsync(empleado.Valor);
        var registro = Assert.Single(acciones);

        Assert.Equal(TipoDeAccionAuditada.CambiarCategoria, registro.Accion);
        Assert.Equal(IdDeAd.Desde("emp-rrhh"), registro.Actor);
        Assert.Equal(ahora, registro.InstanteActo);
    }

    [Fact]
    public async Task Corregir_un_fichaje_escribe_la_unica_forma_que_lleva_valor_anterior_y_motivo()
    {
        // Quinta ruta auditada, y la unica con valor anterior y motivo. Se ejerce
        // sobre una marca que ya existia, para que el valor anterior no sea
        // «sin marca».
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh");
        var empleado = IdDeAd.Desde("emp-001");

        await a.Fichajes.FicharAsync(
            empleado, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var correccion = new CorreccionDeFichaje(
            TipoDeMarca.Entrada,
            new DateOnly(2026, 6, 18),
            new TimeOnly(8, 2),
            "El empleado olvido fichar; se corrige con su confirmacion.");

        var resultado = await a.Fichajes.CorregirAsync(empleado, correccion);

        var correcciones = await a.Almacen.CorreccionesAsync(resultado.MarcaId);
        var registro = Assert.Single(correcciones);

        Assert.Equal(IdDeAd.Desde("emp-rrhh"), registro.Actor);
        Assert.Contains("2026-06-18", registro.ValorAnterior);
        Assert.Equal(correccion.Motivo, registro.Motivo);

        // Y NO se escribe un RegistroDeAccion para la misma ruta: las dos formas
        // no se mezclan (ADR-004).
        Assert.Empty(await a.Almacen.AccionesAsync(empleado.Valor));
    }

    [Fact]
    public async Task Un_fichaje_normal_del_empleado_no_escribe_ningun_registro_de_auditoria()
    {
        // ADR-004 y NFR-003: la pulsacion del empleado no es una ruta auditada. La
        // marca es ya su propio registro, con autor y hora del clic. Una quinta
        // ruta anadida aqui cargaria el unico camino con umbral de un segundo
        // (SS-P-02), y esta prueba es la que impide que reaparezca.
        var a = new Arnés();
        var empleado = IdDeAd.Desde("emp-001");

        await a.Fichajes.FicharAsync(
            empleado, TipoDeMarca.Entrada, new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        await a.Fichajes.FicharAsync(
            empleado, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        Assert.Empty(await a.Almacen.AccionesAsync());
        Assert.Empty(await a.Almacen.CorreccionesAsync());
    }

    [Fact]
    public async Task Un_rechazo_no_deja_rastro()
    {
        // CONTRIBUTING 4.6: si la validacion falla, no ocurrio el acto que NFR-003
        // audita. Aqui la validacion que falla es la de secuencia.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh");
        var empleado = IdDeAd.Desde("emp-001");

        // Pedir la salida de un dia sin entrada: rechazo, no acto.
        await Assert.ThrowsAsync<SecuenciaInvalidaException>(() =>
            a.Fichajes.FicharAsync(
                empleado, TipoDeMarca.Salida, new DateTimeOffset(2026, 6, 18, 14, 0, 0, TimeSpan.Zero), Guid.NewGuid()));

        Assert.Empty(await a.Almacen.AccionesAsync());
        Assert.Empty(await a.Almacen.CorreccionesAsync());
    }

    [Fact]
    public async Task Si_el_rastro_falla_la_accion_no_se_confirma()
    {
        // SS-R-08: accion sin rastro es el estado que la regla prohibe. La marca
        // no puede quedar escrita cuando su correccion no dejo rastro.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh", auditoria: new AuditoriaQueFalla());
        var empleado = IdDeAd.Desde("emp-001");

        var correccion = new CorreccionDeFichaje(
            TipoDeMarca.Entrada,
            new DateOnly(2026, 6, 18),
            new TimeOnly(8, 2),
            "Correccion con rastro obligatorio.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            a.Fichajes.CorregirAsync(empleado, correccion));

        var dia = await a.Almacen.DelPeriodoAsync(
            empleado,
            new DateTimeOffset(2026, 6, 17, 22, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 6, 18, 21, 59, 59, TimeSpan.Zero));

        Assert.Empty(dia);
    }
}

// ===========================================================================
// CLS-009 — la sesion: sin sujeto validado no hay sesion, y el nivel no escala.
// ===========================================================================

public sealed class ServicioDeSesionTests
{
    private static ServicioDeSesion Sesion(
        IReadOnlyCollection<string>? grupos = null,
        string? sujeto = "emp-001")
    {
        var mapa = new MapaDeGruposDeAd { Reclamacion = "groups", GrupoDeRrhh = "portal-rrhh" };
        return new ServicioDeSesion(new ProveedorFalso(sujeto, grupos ?? []), mapa);
    }

    [Fact]
    public async Task Sin_sujeto_validado_la_sesion_no_existe()
    {
        // NoAutenticadoException y no un sujeto vacio: «sin claim» no es «sin
        // autenticacion», y un identificador vacio llegaria hasta la base.
        await Assert.ThrowsAsync<NoAutenticadoException>(() => Sesion(sujeto: null).SujetoActualAsync());
    }

    [Fact]
    public async Task Sin_claim_de_grupo_el_nivel_es_empleado_y_no_un_error()
    {
        // FR-001 exige que cualquier empleado fiche sin ayuda: todo sujeto
        // autenticado es al menos empleado (ADR-007, regla 2 del SAD).
        var nivel = await Sesion(grupos: []).NivelDePermisoAsync();

        Assert.Equal(NivelDePermiso.Empleado, nivel);
    }

    [Fact]
    public async Task Con_el_grupo_de_rrhh_el_nivel_es_RRHH()
    {
        var nivel = await Sesion(grupos: ["portal-rrhh"]).NivelDePermisoAsync();

        Assert.Equal(NivelDePermiso.Rrhh, nivel);
    }

    [Fact]
    public async Task Exigir_un_nivel_que_no_se_alcanza_se_rechaza()
    {
        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            Sesion(grupos: []).ExigirNivelAsync(NivelDePermiso.Rrhh));
    }
}

internal sealed class ProveedorFalso : IProveedorDeIdentidad
{
    private readonly string? _sujeto;
    private readonly IReadOnlyCollection<string> _grupos;

    public ProveedorFalso(string? sujeto, IReadOnlyCollection<string> grupos)
    {
        _sujeto = sujeto;
        _grupos = grupos;
    }

    public Task<string?> SujetoAsync(CancellationToken ct = default) => Task.FromResult(_sujeto);

    public Task<IReadOnlyCollection<string>> GruposAsync(string reclamacion, CancellationToken ct = default) =>
        Task.FromResult(_grupos);
}
