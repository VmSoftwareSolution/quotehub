using System.Linq.Expressions;
using QuoteHub.Application.Common.Pagination;

namespace QuoteHub.Infrastructure.Persistence;

internal static class QueryableSortExtensions
{
    public static IOrderedQueryable<T> OrderBy<T, TKey>(this IQueryable<T> source, Expression<Func<T, TKey>> key, SortDirection direction) =>
        direction == SortDirection.Asc ? source.OrderBy(key) : source.OrderByDescending(key);
}
