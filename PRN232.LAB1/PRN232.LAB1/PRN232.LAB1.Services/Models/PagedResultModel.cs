namespace PRN232.LAB1.Services.Models;

public sealed class PagedResultModel<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public PaginationModel Pagination { get; init; } = new();
}
