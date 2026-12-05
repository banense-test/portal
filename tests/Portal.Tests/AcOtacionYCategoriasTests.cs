using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// CR #6 — la acotacion por dueno se comprueba en el dominio (SS-F-02).
// CR #7 — asignar categoria a quien no esta en AD se rechaza (TC-052).
//
// El dia cruza como DiaPresentable (ADR-008): el estado y el boton que estas
// pruebas observan son los rendidos, que es lo que la capa visual recibe.
// ===========================================================================

/// <summary>
/// SS-F-02: la acotacion se comprueba en la pagina Y en el dominio. Lo que el
/// requisito prohibe expresamente es que el control exista solo en la capa de
/// presentacion, de modo que una peticion construida a mano sobre el contrato de
/// subsistema no devuelve marcas ajenas.
/// </summary>
public sealed class AcotacionPorDuenoTests
{
    private static readonly DateTimeOffset Pulsado = new(2026, 6, 18, 6, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Un_empleado_que_pide_las_marcas_de_otro_por_el_contrato_no_las_obtiene()
    {
        // RRHH ficha por el empleado para que haya algo que intentar leer. La
        // sesion del intento es la del propio empleado pidiendo lo ajeno.
        var rrhh = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh");
        await rrhh.Fichajes.FicharAsync(IdDeAd.Desde("emp-002"), TipoDeMarca.Entrada, Pulsado, Guid.NewGuid());

        var propio = new Arnés(sujeto: "emp-001");

        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            propio.Fichajes.MesEnCursoAsync(IdDeAd.Desde("emp-002")));
    }

    [Fact]
    public async Task Un_empleado_no_puede_leer_el_estado_del_dia_de_otro()
    {
        var a = new Arnés(sujeto: "emp-001");

        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            a.Fichajes.EstadoDelDiaAsync(IdDeAd.Desde("emp-002")));
    }

    [Fact]
    public async Task Un_empleado_si_lee_su_propio_estado_del_dia()
    {
        // La rama positiva: la acotacion no puede bloquear al propio interesado,
        // que es a quien AC-001 y AC-004 miden.
        var a = new Arnés(sujeto: "emp-001");

        var dia = await a.Fichajes.EstadoDelDiaAsync(IdDeAd.Desde("emp-001"));

        Assert.Equal("Sin fichajes", dia.Estado);
        Assert.Equal("Entrada", dia.TipoDeBoton);
    }

    [Fact]
    public async Task RRHH_si_lee_el_historico_de_cualquier_empleado()
    {
        // FR-001: RRHH puede ver los fichajes de todos los empleados. La
        // acotacion por dueno no puede convertirse en una prohibicion para RRHH.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh");

        var mes = await a.Fichajes.MesEnCursoAsync(IdDeAd.Desde("emp-002"));

        Assert.Empty(mes);
    }
}

/// <summary>
/// FR-010 asigna la categoria «desde la propia pantalla del directorio», es decir
/// sobre una persona que el directorio ha resuelto. Un identificador sin resolver
/// no puede dejar ni la fila de categoria ni un rastro de un acto sobre nadie.
/// </summary>
public sealed class CategoriaSobreEmpleadoNoResueltoTests
{
    [Fact]
    public async Task Asignar_categoria_a_quien_no_esta_en_AD_se_rechaza_sin_escribir_nada()
    {
        var directorio = new DirectorioSustituto(
            [new AtributosDeAd(IdDeAd.Desde("emp-001"), "Ana", null, "IT", "Havana", null, null)]);

        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh", directorio: directorio);
        var fantasma = IdDeAd.Desde("no-existe");

        await Assert.ThrowsAsync<EmpleadoNoResueltoException>(() =>
            a.Directorio.AsignarCategoriaAsync(fantasma, CategoriaDeTrabajador.Becario));

        // Ni categoria ni rastro: el rechazo no deja el registro que NFR-003
        // existe para impedir.
        var categorias = await a.Almacen.PorEmpleadosAsync([fantasma]);
        Assert.Empty(categorias);

        var acciones = await a.Almacen.AccionesAsync(fantasma.Valor);
        Assert.Empty(acciones);
    }

    [Fact]
    public async Task Asignar_categoria_a_quien_si_esta_en_AD_escribe_categoria_y_rastro()
    {
        // La rama positiva: la comprobacion no puede impedir el caso de uso.
        var existente = IdDeAd.Desde("emp-001");

        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "emp-rrhh");

        var resultado = await a.Directorio.AsignarCategoriaAsync(existente, CategoriaDeTrabajador.Contratista);

        Assert.True(resultado.Guardada);

        var acciones = await a.Almacen.AccionesAsync(existente.Valor);
        Assert.Single(acciones);
        Assert.Equal(TipoDeAccionAuditada.CambiarCategoria, acciones[0].Accion);
    }
}
