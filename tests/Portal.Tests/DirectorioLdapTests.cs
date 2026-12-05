using Portal.Contracts;
using Portal.Directory;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// INT-011 ClienteLdapDeAtributos — R001, SS-U-08, CON-014
//
// Implementation Model#F5: el adaptador no tenia prueba propia y es donde vive
// R001. Las dos mitades que no exigen red se ejercen aqui, contra un directorio
// sustituto y sin AD real.
// ===========================================================================

/// <summary>Caja negra: lo que el puerto promete sobre un atributo ausente.</summary>
public sealed class ClienteLdapCajaNegraTests
{
    private static MapaDeAtributosDeAd Mapa() => new()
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
    public void Un_atributo_ausente_llega_ausente_y_no_como_valor_por_defecto()
    {
        // SS-U-08 y R001: puesto y extension son los huecos que la organizacion
        // deja. El portal no inventa el dato que no posee (CON-012).
        var valores = new Dictionary<string, string?>
        {
            ["sAMAccountName"] = "emp-001",
            ["displayName"] = "Miguel Torres",
            ["department"] = "Engineering"
        };

        var proyectada = MapeoDeEntradas.Proyectar(valores, Mapa());

        Assert.NotNull(proyectada);
        Assert.Null(proyectada!.Puesto);
        Assert.Null(proyectada.Extension);
        Assert.Null(proyectada.Email);
        Assert.Equal("Engineering", proyectada.Departamento);
    }

    [Fact]
    public void Un_atributo_presente_pero_vacio_tambien_llega_ausente()
    {
        // AD devuelve el atributo sin valor: la pantalla pinta una raya y no una
        // cadena vacia, que se leeria como un dato (SS-U-08).
        var valores = new Dictionary<string, string?>
        {
            ["sAMAccountName"] = "emp-002",
            ["displayName"] = "Laura Gomez",
            ["title"] = "   "
        };

        var proyectada = MapeoDeEntradas.Proyectar(valores, Mapa());

        Assert.Null(proyectada!.Puesto);
    }

    [Fact]
    public void Una_entrada_sin_identificador_no_es_una_persona()
    {
        var valores = new Dictionary<string, string?>
        {
            ["displayName"] = "Sin identificador"
        };

        Assert.Null(MapeoDeEntradas.Proyectar(valores, Mapa()));
    }

    [Fact]
    public void La_peticion_pide_los_siete_atributos_declarados()
    {
        // F13 y F5: la guia de contribucion enumeraba cinco donde el codigo exige
        // siete, y quien la siguiera dejaba el portal sin arrancar.
        var atributos = FiltroLdap.AtributosSolicitados(Mapa());

        Assert.Equal(7, atributos.Length);
        Assert.Contains("sAMAccountName", atributos);
        Assert.Contains("displayName", atributos);
        Assert.Contains("title", atributos);
        Assert.Contains("department", atributos);
        Assert.Contains("physicalDeliveryOfficeName", atributos);
        Assert.Contains("mail", atributos);
        Assert.Contains("telephoneNumber", atributos);
    }
}

/// <summary>Caja blanca: cada rama del filtro, incluido el escapado de RFC 4515.</summary>
public sealed class ClienteLdapCajaBlancaTests
{
    [Fact]
    public void Un_solo_identificador_produce_un_filtro_simple()
    {
        var filtro = FiltroLdap.PorIdentificadores([IdDeAd.Desde("emp-001")], "sAMAccountName");

        Assert.Equal("(sAMAccountName=emp-001)", filtro);
    }

    [Fact]
    public void Varios_identificadores_producen_una_disjuncion()
    {
        var filtro = FiltroLdap.PorIdentificadores(
            [IdDeAd.Desde("emp-001"), IdDeAd.Desde("emp-002")],
            "sAMAccountName");

        Assert.Equal("(|(sAMAccountName=emp-001)(sAMAccountName=emp-002))", filtro);
    }

    [Fact]
    public void Un_valor_con_caracteres_especiales_se_escapa_y_no_amplia_el_filtro()
    {
        // Sin escapar, un asterisco en el valor convierte la igualdad en comodin y
        // una parentesis cierra el filtro antes de tiempo.
        Assert.Equal("\\5c", FiltroLdap.Escapar("\\"));
        Assert.Equal("\\2a", FiltroLdap.Escapar("*"));
        Assert.Equal("\\28", FiltroLdap.Escapar("("));
        Assert.Equal("\\29", FiltroLdap.Escapar(")"));

        var filtro = FiltroLdap.PorIdentificadores([IdDeAd.Desde("a*b(c)")], "sAMAccountName");

        Assert.DoesNotContain("*", filtro);
        Assert.Equal("(sAMAccountName=a\\2ab\\28c\\29)", filtro);
    }

    [Fact]
    public void Sin_criterio_la_busqueda_no_filtra_mas_alla_de_los_usuarios()
    {
        var mapa = new MapaDeAtributosDeAd
        {
            Identificador = "sAMAccountName",
            Nombre = "displayName",
            Puesto = "title",
            Departamento = "department",
            Oficina = "physicalDeliveryOfficeName",
            Email = "mail",
            Extension = "telephoneNumber"
        };

        Assert.Equal("(objectClass=user)", FiltroLdap.DeBusqueda(CriterioDeBusqueda.Vacio, mapa));
    }

    [Fact]
    public void Un_criterio_de_nombre_y_oficina_se_conjuga_como_interseccion()
    {
        var mapa = new MapaDeAtributosDeAd
        {
            Identificador = "sAMAccountName",
            Nombre = "displayName",
            Puesto = "title",
            Departamento = "department",
            Oficina = "physicalDeliveryOfficeName",
            Email = "mail",
            Extension = "telephoneNumber"
        };

        var filtro = FiltroLdap.DeBusqueda(new CriterioDeBusqueda("Ana", Oficina: "Havana"), mapa);

        Assert.StartsWith("(&", filtro);
        Assert.Contains("(displayName=*Ana*)", filtro);
        Assert.Contains("(physicalDeliveryOfficeName=Havana)", filtro);
    }
}
