using System.Runtime.CompilerServices;

// The unit tests exercise the internal constraint mapping of the store repository
// (the unique-violation translation of ADR-004) — they are not a separate deployment.
[assembly: InternalsVisibleTo("Portal.Tests")]
