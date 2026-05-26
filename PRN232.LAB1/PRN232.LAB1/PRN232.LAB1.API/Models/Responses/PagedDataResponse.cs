namespace PRN232.LAB1.API.Models.Responses;

public sealed class PagedDataResponse
{
    public IReadOnlyList<object> Items { get; init; } = [];
    public PaginationResponse Pagination { get; init; } = new();
}
