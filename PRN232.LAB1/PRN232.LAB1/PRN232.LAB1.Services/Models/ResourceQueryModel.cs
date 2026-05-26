namespace PRN232.LAB1.Services.Models;

public sealed class ResourceQueryModel
{
    public string? Search { get; init; }
    public string? Sort { get; init; }
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 10;
    public IReadOnlyList<string> Fields { get; init; } = [];
    public IReadOnlyList<string> Expand { get; init; } = [];

    public bool HasExpand(string value)
    {
        return Expand.Any(item => item.Equals(value, StringComparison.OrdinalIgnoreCase));
    }
}
