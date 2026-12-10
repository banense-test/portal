using Portal.Identidad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Portal.Tests;

/// <summary>Cobertura WHITE-BOX del mecanismo COMP-005: cada rama de decisión./// Filtro LDAP = la traducción FR-011 → (objectCategory=person)&….</summary>
public class IdentidadWhiteBoxTests
{
    [Fact]
    public void Filtro_sin_condiciones_es_solo_de_persona()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio());
        Assert.Equal("(objectCategory=person)", filtro);
    }

    [Fact]
    public void Filtro_de_nombre_coincidencia_parcial()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio(NombreContiene: "Álvarez"));
        Assert.Contains("(displayName=Álvarez*)", filtro);
        Assert.StartsWith("(&", filtro); // AND de cláusulas
    }

    [Fact]
    public void Filtro_por_departamento_y_oficina_son_igualdad()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio(Departamento: "IT", Oficina: "Madrid"));
        Assert.Contains("(department=IT)", filtro);
        Assert.Contains("(physicalDeliveryOfficeName=Madrid)", filtro);
    }

    [Fact]
    public void Filtro_por_extension_es_valor_exacto()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio(ExtensionExacta: "1102"));
        Assert.Contains("(telephoneNumber=1102)", filtro);
    }

    [Fact]
    public void Los_metacaracteres_ldap_se_escapan_para_no_inyectar_filtro()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio(NombreContiene: "a*)(objectCategory=person"));
        Assert.DoesNotContain("(displayName=a*)", filtro); // el paréntesis inyectado escapó
        Assert.Contains("\\28", filtro); // ( codificado
    }

    [Fact]
    public void Blancos_no_producen_clausulas()
    {
        var filtro = LdapLector.ComponeFiltroLdap(new FiltrosDirectorio(NombreContiene: "   ", Departamento: " "));
        Assert.Equal("(objectCategory=person)", filtro); // rama de IsNullOrWhiteSpace
    }

    [Fact]
    public void ContextoIdentidad_lee_sAM_y_rol_de_claims_reales()
    {
        // Rama negativa: principal de empleado sin rol HR — vía HttpContext real (CON-020).
        var principal = SustitutoOidc.PrincipalDe(new Portal.Identidad.SesionAutenticada("empleado07", "Empleado Siete", false));
        var contexto = ContextoDe(principal);
        Assert.Equal("empleado07", contexto.GetSAMAccountName());
        Assert.False(contexto.IsGrupoHR());
        Assert.Equal("Empleado Siete", contexto.ObtenerSesion().NombreCompleto);
    }

    [Fact]
    public void ContextoIdentidad_con_rol_HR_en_claims_evalua_verdadero()
    {
        // Rama positiva: pertenencia al grupo HR federada en claims (CON-026).
        var principal = SustitutoOidc.PrincipalDe(new Portal.Identidad.SesionAutenticada("rrhh09", "RRHH Nueve", true));
        var contexto = ContextoDe(principal);
        Assert.True(contexto.IsGrupoHR());
        Assert.True(contexto.ObtenerSesion().MiembroGrupoHr);
    }

    [Fact]
    public void Sesion_sin_sAMAccountName_en_claims_se_rechaza()
    {
        // Rama de fallo: token sin identidad — el mecanismo no inventa identidad.
        var principal = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity("OIDC-test"));
        var contexto = ContextoDe(principal);
        Assert.Throws<InvalidOperationException>(() => contexto.GetSAMAccountName());
    }

    private static ContextoIdentidad ContextoDe(System.Security.Claims.ClaimsPrincipal principal)
    {
        var http = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = principal };
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [OpcionesOidc.Seccion + ":RoleGrupoHR"] = "HR" // el nombre del rol, en configuración (CON-027)
            })
            .Build();
        http.RequestServices = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuracion)
            .BuildServiceProvider();
        return new ContextoIdentidad(new Microsoft.AspNetCore.Http.HttpContextAccessor { HttpContext = http });
    }
}
