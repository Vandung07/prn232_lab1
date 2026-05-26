using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.API.Models.Responses;

public sealed class PaginationResponse
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; init; }

    public static PaginationResponse FromModel(PaginationModel model)
    {
        return new PaginationResponse
        {
            Page = model.Page,
            PageSize = model.PageSize,
            TotalItems = model.TotalItems,
            TotalPages = model.TotalPages
        };
    }
}
