namespace QuoteHub.Application.Interfaces;

public sealed record PagedEntities<T>(IReadOnlyList<T> Items, int TotalCount);
