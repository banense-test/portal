using Portal.Identidad;
using Xunit;

namespace Portal.Tests;

/// <summary>Cobertura WHITE-BOX del mecanismo COMP-005: cada rama de decisión.
/// Filtro LDAP = el contralto de traducción FR-011 → (objectCategory=person)&….</summary>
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
}
