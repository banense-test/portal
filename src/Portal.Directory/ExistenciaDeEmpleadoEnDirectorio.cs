using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// CLS-016 — COMP-003; contesta la pregunta de existencia de una persona.
///
/// Vive aqui y no en el consumidor porque el conocimiento de que un
/// identificador nombra a alguien solo lo tiene el adaptador de AD: una copia del
/// dato en el portal reabriria el proceso de sincronizacion que CON-012 excluye.
///
/// Es una comprobacion y no una lectura de atributos: devuelve si existe, y no
/// proyecta ni copia nada. El puerto LDAP trae los atributos y esta clase solo
/// cuenta si vino alguno. Es la misma respuesta que sirve AsignarCategoriaAsync,
/// de modo que la busqueda del directorio y la comprobacion previa a una escritura
/// no pueden discrepar (CR #7, CR #11).
/// </summary>
public sealed class ExistenciaDeEmpleadoEnDirectorio : IExistenciaDeEmpleado
{
    private readonly IAtributosDeDirectorio _atributos;

    public ExistenciaDeEmpleadoEnDirectorio(IAtributosDeDirectorio atributos) => _atributos = atributos;

    public async Task<bool> ExisteAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        var resueltos = await _atributos.LeerAsync([empleado], ct);

        return resueltos.Any(a => a.Identificador == empleado);
    }
}
