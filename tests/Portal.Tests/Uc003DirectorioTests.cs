using Portal.Contracts;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// UC-003 Buscar Companeros en el Directorio — FR-009, FR-010, CON-012, AC-003
// ===========================================================================

public sealed class Uc003Tests
{
    private static IReadOnlyList<AtributosDeAd> PlantillaConHuecos() =>
    [
        new(IdDeAd.Desde("emp-001"), "Ana Ruiz", "Analista", "Informatica", "Madrid", "ana@cubacorp.local", "2101"),

        // Puesto y extension vacios desde la primera ejecucion: es como R001
        // aparece del lado del equipo antes de aparecer con datos reales.
        new(IdDeAd.Desde("emp-002"), "Luis Prado", null, "RRHH", "La Habana", "luis@cubacorp.local", null),
        new(IdDeAd.Desde("emp-003"), "Marta Sena", "", "Informatica", "Santiago", null, "   "),
    ];

    [Fact]
    public async Task Un_campo_vacio_llega_vacio_y_la_persona_no_desaparece()
    {
        // SS-U-08: ni valor por defecto ni entrada oculta. R001 se manifiesta
        // como una raya en pantalla, no como un companero que falta.
        var a = new Arnés(directorio: new DirectorioSustituto(PlantillaConHuecos()));

        var r = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);

        Assert.Equal(EstadoDelDirectorio.Disponible, r.Estado);
        Assert.Equal(3, r.Fichas.Count);

        var luis = r.Fichas.Single(f => f.Identificador == IdDeAd.Desde("emp-002"));
        Assert.Null(luis.Puesto);
        Assert.Null(luis.Extension);
        Assert.Equal("RRHH", luis.Departamento);

        var marta = r.Fichas.Single(f => f.Identificador == IdDeAd.Desde("emp-003"));
        Assert.Null(marta.Puesto);
        Assert.Null(marta.Extension);
        Assert.Null(marta.Email);
    }

    [Fact]
    public async Task Un_directorio_que_no_responde_no_es_un_directorio_sin_companeros()
    {
        // SS-R-03, AC-003: una lista vacia por AD caida se leeria como «no hay
        // companeros». Es la lectura falsa que el requisito prohibe.
        var a = new Arnés(directorio: new DirectorioSustituto(PlantillaConHuecos(), cae: true));

        var r = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);

        Assert.Equal(EstadoDelDirectorio.Indisponible, r.Estado);
        Assert.Empty(r.Fichas);
    }

    [Fact]
    public async Task La_categoria_del_trabajador_se_une_a_la_proyeccion()
    {
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", directorio: new DirectorioSustituto(PlantillaConHuecos()));

        await a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), CategoriaDeTrabajador.TiempoCompleto);

        var r = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);
        var ana = r.Fichas.Single(f => f.Identificador == IdDeAd.Desde("emp-001"));

        Assert.Equal(CategoriaDeTrabajador.TiempoCompleto, ana.Categoria);
    }

    [Fact]
    public async Task El_criterio_por_categoria_filtra_sobre_un_dato_que_el_portal_posee()
    {
        // El cuarto control del diseno obligatorio filtra sobre la categoria, que
        // el portal posee por FR-010, y no sobre un atributo mas de AD (CON-019).
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", directorio: new DirectorioSustituto(PlantillaConHuecos()));

        await a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), CategoriaDeTrabajador.Becario);

        var r = await a.Directorio.BuscarAsync(new CriterioDeBusqueda(Categoria: CategoriaDeTrabajador.Becario));

        var ficha = Assert.Single(r.Fichas);
        Assert.Equal(IdDeAd.Desde("emp-001"), ficha.Identificador);
    }

    [Fact]
    public async Task El_criterio_por_nombre_no_distingue_mayusculas()
    {
        var a = new Arnés(directorio: new DirectorioSustituto(PlantillaConHuecos()));

        var r = await a.Directorio.BuscarAsync(new CriterioDeBusqueda(Nombre: "ANA"));

        var ficha = Assert.Single(r.Fichas);
        Assert.Equal(IdDeAd.Desde("emp-001"), ficha.Identificador);
    }

    [Fact]
    public async Task Dejar_la_categoria_vacia_es_un_valor_y_no_un_error()
    {
        // FR-010 permite dejarla vacia: vacia es ausencia, no cadena vacia.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", directorio: new DirectorioSustituto(PlantillaConHuecos()));

        await a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), CategoriaDeTrabajador.TiempoParcial);
        await a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), null);

        var r = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);
        var ana = r.Fichas.Single(f => f.Identificador == IdDeAd.Desde("emp-001"));

        Assert.Null(ana.Categoria);
    }

    [Fact]
    public async Task La_asignacion_de_categoria_produce_su_registro_de_accion_y_no_lleva_motivo()
    {
        // NFR-003: cambiar la categoria lleva autor y hora y NO lleva valor
        // anterior ni motivo. Es RegistroDeAccion y no RegistroDeCorreccion.
        var a = new Arnés(nivel: NivelDePermiso.Rrhh, sujeto: "rrhh-01", directorio: new DirectorioSustituto(PlantillaConHuecos()));

        await a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), CategoriaDeTrabajador.Contratista);

        var acciones = await a.Almacen.AccionesAsync("emp-001");
        var accion = Assert.Single(acciones);
        Assert.Equal(TipoDeAccionAuditada.CambiarCategoria, accion.Accion);
        Assert.Equal(IdDeAd.Desde("rrhh-01"), accion.Actor);

        Assert.Empty(await a.Almacen.CorreccionesAsync());
    }

    [Fact]
    public async Task Un_empleado_no_puede_asignar_categorias()
    {
        var a = new Arnés(nivel: NivelDePermiso.Empleado, directorio: new DirectorioSustituto(PlantillaConHuecos()));

        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            a.Directorio.AsignarCategoriaAsync(IdDeAd.Desde("emp-001"), CategoriaDeTrabajador.Becario));
    }
}
