using Portal.Contracts;

namespace Portal.Identity;

/// <summary>
/// CLS-010 — de los grupos del token al nivel de permiso.
///
/// Dos niveles y solo dos, derivados de un grupo de AD (SS-F-02). No lee la
/// categoria del trabajador: esa no es un permiso (SS-F-03) y el alcance no la
/// usa para autorizar nada.
///
/// La reclamacion y el grupo son configuracion y no literales: es el otro punto
/// donde una divergencia con el proveedor real se corrige sin tocar codigo
/// (R004, CON-014).
///
/// La comparacion es Ordinal y NO OrdinalIgnoreCase (CR #10): el proveedor de
/// identidad entrega el nombre del grupo tal como esta dado de alta, y aceptar
/// una variante de capitalizacion convierte un grupo que se PARECE al de RRHH en
/// el grupo de RRHH. Un unico caracter de diferencia no puede elevar el nivel.
/// </summary>
public sealed class MapaDeGruposDeAd
{
    public string Reclamacion { get; init; } = "groups";

    public string GrupoDeRrhh { get; init; } = "portal-rrhh";

    public NivelDePermiso Nivel(IReadOnlyCollection<string> grupos) =>
        grupos.Any(g => string.Equals(g, GrupoDeRrhh, StringComparison.Ordinal))
            ? NivelDePermiso.Rrhh
            : NivelDePermiso.Empleado;
}
