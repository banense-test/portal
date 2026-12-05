namespace Portal.Contracts;

/// <summary>
/// INT-001 — la unica frontera que lee un claim del token (regla 2 del SAD).
/// Devuelve el identificador de AD y el nivel, y nada mas: nombre, puesto y
/// departamento son de COMP-003.
/// </summary>
public interface ISesionDeUsuario
{
    Task<IdDeAd> SujetoActualAsync(CancellationToken ct = default);

    Task<NivelDePermiso> NivelDePermisoAsync(CancellationToken ct = default);

    Task ExigirNivelAsync(NivelDePermiso nivel, CancellationToken ct = default);
}

/// <summary>
/// INT-002 — COMP-004.
///
/// Las tres operaciones de lectura devuelven <see cref="DiaPresentable"/> y no un
/// tipo de dominio: el dia llega con fecha, entrada, salida, estado y boton ya
/// resueltos, de modo que la capa visual no tiene campo donde recibir un dia a
/// medio componer y no puede derivar el boton por su cuenta (ADR-008, regla 1
/// del SAD).
///
/// FicharAsync recibe el instante y la clave y no los genera: es CON-021 y ADR-003
/// convertidos en firma, porque no hay de donde tomarlos dentro del servidor.
///
/// CorregirAsync recibe un CorreccionDeFichaje, cuyo Motivo no es anulable: una
/// correccion sin motivo no es representable. La resolucion del empleado antes de
/// escribir llega por <see cref="IExistenciaDeEmpleado"/> (CR #11).
/// </summary>
public interface IRegistroDeFichajes
{
    Task<DiaPresentable> EstadoDelDiaAsync(IdDeAd empleado, CancellationToken ct = default);

    Task<ResultadoDeFichaje> FicharAsync(
        IdDeAd empleado,
        TipoDeMarca tipo,
        DateTimeOffset instantePulsado,
        Guid clave,
        CancellationToken ct = default);

    Task<IReadOnlyList<DiaPresentable>> MesEnCursoAsync(IdDeAd empleado, CancellationToken ct = default);

    Task<IReadOnlyList<DiaPresentable>> HistoricoAsync(IdDeAd empleado, PeriodoMensual periodo, CancellationToken ct = default);

    Task<ResultadoDeCorreccion> CorregirAsync(IdDeAd empleado, CorreccionDeFichaje correccion, CancellationToken ct = default);

    Task<Stream> ExportarMesAsync(PeriodoMensual periodo, CancellationToken ct = default);
}

/// <summary>
/// INT-003 — COMP-005. Se declara aqui porque es la forma de la frontera, y la
/// implementa Portal.News cuando el Iteration Plan situa UC-005 a UC-007
/// (Construction It-1). Su firma ya impide lo que el requisito prohibe: no hay
/// operacion de borrado (FR-007) y no hay destacado automatico (FR-008).
/// </summary>
public interface IGestionEditorial
{
    Task<IReadOnlyList<Noticia>> PublicadasAsync(CategoriaDeNoticia? categoria = null, CancellationToken ct = default);

    Task<Noticia?> DestacadaAsync(CancellationToken ct = default);

    Task<ResultadoEditorial> PublicarAsync(BorradorDeNoticia borrador, CancellationToken ct = default);

    Task<ResultadoEditorial> EditarAsync(Guid id, BorradorDeNoticia borrador, CancellationToken ct = default);

    Task<ResultadoEditorial> DespublicarAsync(Guid id, CancellationToken ct = default);
}

/// <summary>INT-004 — COMP-003. Proyecta lo que AD tiene y une la categoria que solo el portal posee.</summary>
public interface IDirectorioDeEmpleados
{
    Task<ResultadoDeDirectorio> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default);

    Task<ResultadoDeCategoria> AsignarCategoriaAsync(IdDeAd empleado, CategoriaDeTrabajador? categoria, CancellationToken ct = default);
}

/// <summary>
/// La pregunta de si un identificador nombra a alguien, antes de escribir sobre esa
/// persona.
///
/// Existe como contrato de Portal.Contracts porque dos subsistemas tienen que
/// comprobar la misma propiedad y ninguno puede alcanzar al otro: COMP-003 antes de
/// asignar una categoria (CR #7, FR-010) y COMP-004 antes de corregir un fichaje
/// (CR #11, FR-003). Sin esta frontera, COMP-004 ganaria una arista hacia
/// Portal.Directory y el grafo de modulos dejaria de ser el de la vista de
/// implementacion (R5).
///
/// Es una PREGUNTA y no una lectura de atributos: quien la usa no proyecta la ficha,
/// solo decide si el identificador nombra a alguien. La contesta COMP-003 leyendo el
/// puerto LDAP bajo demanda, de modo que el portal no copia el dato del empleado
/// (CON-012).
/// </summary>
public interface IExistenciaDeEmpleado
{
    Task<bool> ExisteAsync(IdDeAd empleado, CancellationToken ct = default);
}

/// <summary>
/// INT-005 — COMP-006. Dos operaciones y nunca una con parametros opcionales:
/// es la firma lo que impide que valor anterior y motivo acaben donde NFR-003 no
/// los pide (ADR-004, R006).
///
/// Se invoca DENTRO de la unidad de trabajo del subsistema que actua: este
/// servicio no abre su propia transaccion (SS-R-08).
/// </summary>
public interface IRegistroDeAuditoria
{
    Task RegistrarAccionAsync(AccionAuditada accion, CancellationToken ct = default);

    Task RegistrarCorreccionDeFichajeAsync(DatosDeCorreccionAuditada correccion, CancellationToken ct = default);
}
