namespace Portal.Auditoria;

/// <summary>
/// INT-003 «Entrada uniforme del rastro» — forma de mecanismo (ADR-007).
/// La llamada ocurre DENTRO de la transacción de la operación negocial (ADR-003):
/// si la operación cae, el rastro no queda huérfano; si el rastro cae, la
/// operación no queda sin él (NFR-003, CON-008). Destacar y quitar el destacado
/// NO la invocan — decisión del stakeholder sobre NFR-003.
/// </summary>
public interface IEntradaRastro
{
    void Record(EntradaRastro entrada);
}
