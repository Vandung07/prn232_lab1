using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.API.Models.Requests;

public sealed class ListQueryRequest
{
    public string? Search { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;

    [FromQuery(Name = "size")]
    public int Size { get; set; } = 10;

    public string? Fields { get; set; }
    public string? Expand { get; set; }

    public ResourceQueryModel ToQueryModel()
    {
        return new ResourceQueryModel
        {
            Search = Search,
            Sort = Sort,
            Page = Page,
            Size = Size,
            Fields = SplitCsv(Fields),
            Expand = SplitCsv(Expand)
        };
    }

    public IReadOnlyList<string> GetFields()
    {
        return SplitCsv(Fields);
    }

    private static IReadOnlyList<string> SplitCsv(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .ToArray();
    }
}
