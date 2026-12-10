using Portal.Identidad;
using Xunit;

namespace Portal.Tests;

/// <summary>Cobertura BLACK-BOX del mecanismo COMP-005: lo que el contrato
/// INT-001/INT-002 promete, probado contra los sustitutos CON-027.</summary>
public class IdentidadBlackBoxTests
{
    [Fact]
    public void Sesin_empleado_no_pertenece_al_grupo_HR()
    {
        IContextoIdentidad identidad = SustitutoOidc.Empleado();
        Assert.False(identidad.IsGrupoHR()); // CON-026: empleado de lectura
    }

    [Fact]
    public void Sesion_RRHH_pertenece_al_grupo_HR()
    {
        IContextoIdentidad identidad = SustitutoOidc.PersonalRRHH();
        Assert.True(identidad.IsGrupoHR()); // CON-026: guarda de gestión
    }

    [Fact]
    public void El_sAMAccountName_de_la_sesion_es_el_EmployeeId_del_CSV()
    {
        IContextoIdentidad identidad = SustitutoOidc.PersonalRRHH("rrhh01");
        Assert.Equal("rrhh01", identidad.GetSAMAccountName()); // CON-004 — sin tabla de correspondencia
    }

    [Fact]
    public void La_sesion_lleva_identidad_completa()
    {
        var sesion = SustitutoOidc.Empleado("empleado01").ObtenerSesion();
        Assert.Equal("empleado01", sesion.SamAccountName);
        Assert.Equal("Empleado Uno", sesion.NombreCompleto);
        Assert.False(sesion.MiembroGrupoHr);
    }

    [Fact]
    public void El_directorio_devuelve_los_seis_atributos_de_la_tarjeta()
    {
        ILecturaLdapDirectorio ldap = SustitutoLdap.PlantelConHuecos();
        var tarjeta = Assert.Single(ldap.BuscarEmpleados(new FiltrosDirectorio(ExtensionExacta: "1101")));
        Assert.Equal("empleado01", tarjeta.SamAccountName); // CON-004
        Assert.Equal("Ana Álvarez", tarjeta.Nombre);
        Assert.Equal("Analista", tarjeta.Puesto);
        Assert.Equal("IT", tarjeta.Departamento);
        Assert.Equal("Madrid", tarjeta.Oficina);
        Assert.Equal("ana@cubacorp.local", tarjeta.Email);
        Assert.Equal("1101", tarjeta.TelefonoExtension);
    }

    [Fact]
    public void Los_huecos_de_AD_llegan_sin_valor_inventado()
    {
        ILecturaLdapDirectorio ldap = SustitutoLdap.PlantelConHuecos(); // R001 plantado (CON-027)

        var sinPuesto = Assert.Single(ldap.BuscarEmpleados(new FiltrosDirectorio(Departamento: "IT"))
            .Where(t => t.SamAccountName == "empleado02"));
        Assert.Null(sinPuesto.Puesto); // CON-011: sin valor por defecto

        var sinExtension = Assert.Single(ldap.BuscarEmpleados(new FiltrosDirectorio(Departamento: "Finanzas")));
        Assert.Null(sinExtension.TelefonoExtension); // hueco tal cual (R001)
    }

    [Fact]
    public void GetFullName_devuelve_vacio_cuando_el_atributo_no_esta_relleno()
    {
        ILecturaLdapDirectorio ldap = new SustitutoLdap(
            new TarjetaDirectorio("sin_nombre", null, "Operario", null, null, null, null));
        Assert.Equal(string.Empty, ldap.GetFullName("sin_nombre")); // CON-011
    }
}
