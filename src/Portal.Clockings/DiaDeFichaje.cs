using Portal.Contracts;

namespace Portal.Clockings;

/// <summary>
/// CLS-013 — el dia compuesto con sus marcas. NO se persiste: se compone al leer,
/// y por eso su estado no puede desviarse tras una correccion.
///
/// Es un tipo de DOMINIO y por eso vive aqui y no en Portal.Contracts: solo
/// COMP-004 lo nombra, y lo que cruza hacia la capa visual es DiaPresentable, ya
/// rendido (ADR-008, regla 2 del SAD). Trae los instantes absolutos porque es el
/// intermedio con el que se calculan la secuencia y las horas; ninguno de los dos
/// sale de este modulo.
/// </summary>
public sealed record DiaDeFichaje(
    DateOnly FechaLocal,
    MarcaDeFichaje? Entrada,
    MarcaDeFichaje? Salida,
    EstadoDelDia Estado,
    TimeSpan? HorasComputadas);
