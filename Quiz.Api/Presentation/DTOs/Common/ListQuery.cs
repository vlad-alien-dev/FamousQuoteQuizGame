namespace Quiz.Api.Contracts.Common;

public abstract class ListQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    public string? SortBy { get; init; }
    public string? SortDir { get; init; } // "asc" | "desc"
}