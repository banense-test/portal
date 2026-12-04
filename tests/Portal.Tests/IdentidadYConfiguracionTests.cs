using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Portal.Contracts;
using Portal.Identity;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// ADR-007 — el nivel de permiso sale de los claims de un token validado.
// Ningun valor que el cliente pueda escribir resuelve un nivel (CR #4).
// ===========================================================================

public sealed class IdentidadDelPrincipalTests
{
    private static IdentidadDelPrincipal Identidad(
        IReadOnlyList<Claim>? claims = null,
        bool autenticado = true,
        IHeaderDictionary? cabeceras = null)
    {
        var contexto = new DefaultHttpContext();

        if (cabeceras is not null)
        {
            contexto.Request.Headers.Add(cabeceras);
        }

        contexto.User = new ClaimsPrincipal(new ClaimsIdentity(claims ?? [], autenticado ? "oidc" : null));

        return new IdentidadDelPrincipal(new HttpContextAccessorDePrueba(contexto));
    }

    [Fact]
    public async Task El_sujeto_sale_del_claim_del_token_validado()
    {
        var identidad = Identidad([new Claim("sub", "emp-001")]);

        Assert.Equal("emp-001", await identidad.SujetoAsync());
    }

    [Fact]
    public async Task Sin_token_validado_no_hay_sujeto()
    {
        // «Sin claim» no es «sin autenticacion»: sin principal autenticado no hay
        // nivel y la peticion se desafia (ADR-007, regla 5 del SAD).
        var identidad = Identidad([new Claim("sub", "emp-001")], autenticado: false);

        Assert.Null(await identidad.SujetoAsync());
    }

    [Fact]
    public async Task Una_cabecera_delatora_enviada_por_el_cliente_no_eleva_el_nivel()
    {
        // Es la comprobacion que cierra CR #4, y se hace ENVIANDO la cabecera: el
        // dictamen advierte que buscar el nombre delator en el codigo no distingue
        // el mecanismo del residuo.
        var cabeceras = new HeaderDictionary { ["X-Sustituto-Grupos"] = "portal-rrhh" };
        var identidad = Identidad([new Claim("sub", "emp-001")], cabeceras: cabeceras);
        var mapa = new MapaDeGruposDeAd { Reclamacion = "groups", GrupoDeRrhh = "portal-rrhh" };

        var grupos = await identidad.GruposAsync(mapa.Reclamacion);

        Assert.Empty(grupos);
        Assert.Equal(NivelDePermiso.Empleado, mapa.Nivel(grupos));
    }

    [Fact]
    public async Task Un_grupo_no_reconocido_no_escala_el_nivel()
    {
        // TC-057.
        var identidad = Identidad([new Claim("sub", "emp-001"), new Claim("groups", "portal-admin")]);
        var mapa = new MapaDeGruposDeAd { Reclamacion = "groups", GrupoDeRrhh = "portal-rrhh" };

        var grupos = await identidad.GruposAsync(mapa.Reclamacion);

        Assert.Equal(NivelDePermiso.Empleado, mapa.Nivel(grupos));
    }

    [Fact]
    public async Task El_grupo_de_rrhh_del_claim_si_eleva_el_nivel()
    {
        // La rama positiva: sin ella la prueba no distingue «no escala» de «no
        // funciona».
        var identidad = Identidad([new Claim("sub", "emp-001"), new Claim("groups", "portal-rrhh")]);
        var mapa = new MapaDeGruposDeAd { Reclamacion = "groups", GrupoDeRrhh = "portal-rrhh" };

        var grupos = await identidad.GruposAsync(mapa.Reclamacion);

        Assert.Equal(NivelDePermiso.Rrhh, mapa.Nivel(grupos));
    }
}

/// <summary>
/// CONTRIBUTING 4.9: el arranque falla de forma explicita si falta un valor
/// obligatorio. Un valor ausente sustituido en silencio produce un portal que
/// arranca contra el sistema equivocado.
/// </summary>
public sealed class ConfiguracionObligatoriaTests
{
    [Fact]
    public void Falta_un_valor_de_Oidc_y_el_arranque_falla_nombrandolo()
    {
        var configuracion = new ConfiguracionDeOidc
        {
            Authority = "https://emisor-de-prueba.local/realms/portal",
            ClientId = "portal-sustituto",
            ClientSecret = string.Empty,
            RedirectUri = "https://portal-de-prueba.local/signin-oidc",
            ReclamacionDeGrupos = "groups",
            GrupoDeRrhh = "portal-rrhh"
        };

        var excepcion = Assert.Throws<InvalidOperationException>(configuracion.Validar);

        Assert.Contains("Oidc:ClientSecret", excepcion.Message);
    }

    [Fact]
    public void La_configuracion_completa_no_lanza()
    {
        new ConfiguracionDeOidc
        {
            Authority = "https://emisor-de-prueba.local/realms/portal",
            ClientId = "portal-sustituto",
            ClientSecret = "marcador",
            RedirectUri = "https://portal-de-prueba.local/signin-oidc",
            ReclamacionDeGrupos = "groups",
            GrupoDeRrhh = "portal-rrhh"
        }.Validar();
    }

    [Fact]
    public void Falta_un_nombre_de_atributo_de_AD_y_el_arranque_falla_nombrandolo()
    {
        // Ningun nombre de atributo tiene valor por defecto en la propiedad: un
        // nombre inventado en codigo es el defecto que hace fallar CON-014 en el
        // despliegue (Implementation Model#F4).
        var mapa = new Portal.Directory.MapaDeAtributosDeAd
        {
            Identificador = "sAMAccountName",
            Nombre = "displayName"
        };

        var excepcion = Assert.Throws<InvalidOperationException>(mapa.Validar);

        Assert.Contains("Puesto", excepcion.Message);
    }
}

internal sealed class HttpContextAccessorDePrueba : IHttpContextAccessor
{
    public HttpContextAccessorDePrueba(HttpContext contexto) => HttpContext = contexto;

    public HttpContext? HttpContext { get; set; }
}
