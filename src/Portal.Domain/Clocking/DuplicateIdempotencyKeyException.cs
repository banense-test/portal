namespace Portal.Domain.Clocking;

/// <summary>
/// AC-005, R008: the store refused a second row for an idempotency key it already holds.
/// The caller re-reads the stored row and answers with it — nothing is written twice.
/// </summary>
public sealed class DuplicateIdempotencyKeyException : Exception
{
    public DuplicateIdempotencyKeyException(string message) : base(message)
    {
    }
}
