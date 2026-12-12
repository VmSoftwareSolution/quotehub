namespace QuoteHub.Application.Interfaces;

public sealed record PageCriteria(int Page, int PageSize)
{
    public int Skip => (Page - 1) * PageSize;
}
