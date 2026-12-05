using Portal.Contracts;

namespace Portal.Directory;

/// <summary>
/// INT-012 — la respuesta de COMP-003 a la pregunta que dos subsistemas hacen.
///
/// Vive aqui y no en el consumidor porque el conocimiento de que un
/// identificador nombra a alguien solo lo tiene el adaptador de AD: una copia del
/// dato en el portal reabriria el proceso de sincronizacion que CON-012 excluye.
///
/// Es una comprobacion y no una lectura de atributos: devuelve si existe, y no
/// proyecta ni copia nada. El puerto INT-011 trae los atributos y esta clase solo
/// cuenta si vino alguno.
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
