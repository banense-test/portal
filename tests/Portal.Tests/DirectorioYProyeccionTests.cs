using Portal.Contracts;
using Portal.Directory;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// R001, SS-U-08 — un hueco de AD llega a la pantalla como hueco.
// SS-R-03, SS-U-13 — AD caida y plantilla vacia no son lo mismo.
// ===========================================================================

public sealed class ProyeccionDeFichasTests
{
    [Fact]
    public void Un_puesto_y_una_extension_vacios_llegan_vacios_y_la_ficha_no_se_omite()
    {
        // R001: es el escenario que el directorio sustituto trae desde la primera
        // ejecucion. El portal no inventa el dato corporativo que no posee, y
        // tampoco oculta a la persona por no tenerlo (CON-012, SS-U-08).
        var atributos = new AtributosDeAd(
            IdDeAd.Desde("emp-001"),
            "Miguel Torres",
            Puesto: null,
            Departamento: "Engineering",
            Oficina: "Havana",
            Email: "m.torres@cubacorp.cu",
            Extension: null);

        var ficha = ProyectorDeFichas.ProyectarUna(atributos, categoria: null);

        Assert.Equal("Miguel Torres", ficha.Nombre);
        Assert.Null(ficha.Puesto);
        Assert.Null(ficha.Extension);
        Assert.Null(ficha.Categoria);
    }

    [Fact]
    public void Una_cadena_en_blanco_se_proyecta_como_ausencia_y_no_como_texto_vacio()
    {
        // La diferencia importa en pantalla: una cadena vacia se renderiza como
        // celda en blanco y una ausencia como raya. Son dos lecturas distintas del
        // mismo hueco y el diseno pinta la segunda (SS-U-08).
        var atributos = new AtributosDeAd(
            IdDeAd.Desde("emp-001"), "Ana", "   ", "IT", "Havana", null, "");

        var ficha = ProyectorDeFichas.ProyectarUna(atributos, categoria: null);

        Assert.Null(ficha.Puesto);
        Assert.Null(ficha.Extension);
    }

    [Fact]
    public void La_categoria_del_portal_se_une_a_la_proyeccion()
    {
        // Lo unico que el portal posee de una persona (CON-012). La proyeccion la
        // une en COMP-003 y no en la pagina (4.7).
        var empleado = IdDeAd.Desde("emp-001");
        var atributos = new[]
        {
            new AtributosDeAd(empleado, "Ana", "Analista", "IT", "Havana", "a@cubacorp.cu", "2310")
        };

        var fichas = ProyectorDeFichas.Proyectar(
            atributos,
            new Dictionary<IdDeAd, CategoriaDeTrabajador> { [empleado] = CategoriaDeTrabajador.Contratista });

        Assert.Equal(CategoriaDeTrabajador.Contratista, Assert.Single(fichas).Categoria);
    }

    [Fact]
    public void El_cuarto_control_filtra_sobre_la_categoria_que_el_portal_posee()
    {
        // CON-019: el cuarto criterio de busqueda del diseno obligatorio filtra
        // sobre un campo que el portal posee por FR-010, y no sobre un atributo mas
        // de AD. No es alcance anadido: es implementacion de una restriccion
        // declarada.
        var fichas = new[]
        {
            new FichaDeEmpleado(IdDeAd.Desde("e1"), "Ana", null, "IT", "Havana", null, null, CategoriaDeTrabajador.Contratista),
            new FichaDeEmpleado(IdDeAd.Desde("e2"), "Luis", null, "RRHH", "Havana", null, null, CategoriaDeTrabajador.TiempoCompleto)
        };

        var filtradas = ProyectorDeFichas.AplicarCriterio(
            fichas,
            new CriterioDeBusqueda(Categoria: CategoriaDeTrabajador.Contratista));

        Assert.Equal("Ana", Assert.Single(filtradas).Nombre);
    }

    [Fact]
    public void Una_ficha_sin_categoria_no_casa_con_el_filtro_por_categoria()
    {
        // La ausencia de categoria es un estado y no un valor: no puede colarse en
        // el filtro de ninguna categoria concreta (FR-010).
        var fichas = new[]
        {
            new FichaDeEmpleado(IdDeAd.Desde("e1"), "Ana", null, "IT", "Havana", null, null, null)
        };

        var filtradas = ProyectorDeFichas.AplicarCriterio(
            fichas,
            new CriterioDeBusqueda(Categoria: CategoriaDeTrabajador.Contratista));

        Assert.Empty(filtradas);
    }
}

/// <summary>
/// SS-R-03 y SS-U-13: un directorio que no responde NO es un directorio sin
/// resultados. Las dos cosas se leen igual en pantalla y significan lo contrario,
/// de modo que si comparten representacion AC-003 falla por una razon que no esta
/// en la pantalla.
/// </summary>
public sealed class DirectorioNoDisponibleTests
{
    [Fact]
    public async Task Un_AD_que_no_responde_produce_Indisponible_y_no_una_lista_vacia()
    {
        var a = new Arnés(directorio: new DirectorioSustituto([], cae: true));

        var resultado = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);

        Assert.Equal(EstadoDelDirectorio.Indisponible, resultado.Estado);
        Assert.Empty(resultado.Fichas);
    }

    [Fact]
    public async Task Un_AD_que_responde_sin_resultados_produce_Disponible_y_no_Indisponible()
    {
        // La rama opuesta: sin ella, «no responde» y «no hay coincidencias» no se
        // distinguen en la prueba.
        var a = new Arnés(directorio: new DirectorioSustituto([]));

        var resultado = await a.Directorio.BuscarAsync(CriterioDeBusqueda.Vacio);

        Assert.Equal(EstadoDelDirectorio.Disponible, resultado.Estado);
        Assert.Empty(resultado.Fichas);
    }
}

/// <summary>
/// CONTRIBUTING 4.9: sin los valores obligatorios el adaptador no se construye.
/// Es la mitad del defecto de configuracion que un despliegue descubre tarde.
/// </summary>
public sealed class ConfiguracionDeLdapTests
{
    private static MapaDeAtributosDeAd MapaCompleto() => new()
    {
        Identificador = "sAMAccountName",
        Nombre = "displayName",
        Puesto = "title",
        Departamento = "department",
        Oficina = "physicalDeliveryOfficeName",
        Email = "mail",
        Extension = "telephoneNumber"
    };

    [Fact]
    public void Sin_host_el_adaptador_no_se_construye()
    {
        var configuracion = new ConfiguracionDeLdap
        {
            Host = string.Empty,
            BaseDn = "dc=ejemplo,dc=local",
            BindUser = "cn=cuenta,dc=ejemplo,dc=local",
            MapaDeAtributos = MapaCompleto()
        };

        var excepcion = Assert.Throws<InvalidOperationException>(configuracion.Validar);

        Assert.Contains("Ldap:Host", excepcion.Message);
    }

    [Fact]
    public void La_configuracion_completa_no_lanza()
    {
        new ConfiguracionDeLdap
        {
            Host = "directorio-de-prueba.local",
            BaseDn = "dc=ejemplo,dc=local",
            BindUser = "cn=cuenta,dc=ejemplo,dc=local",
            MapaDeAtributos = MapaCompleto()
        }.Validar();
    }
}
