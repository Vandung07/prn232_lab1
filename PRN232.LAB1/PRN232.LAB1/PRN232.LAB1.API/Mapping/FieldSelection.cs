using System.Reflection;

namespace PRN232.LAB1.API.Mapping;

public static class FieldSelection
{
    public static IReadOnlyList<object> ShapeMany<TResponse>(
        IEnumerable<TResponse> items,
        IReadOnlyList<string> requestedFields)
    {
        if (requestedFields.Count == 0)
        {
            return items.Cast<object>().ToArray();
        }

        return items.Select(item => Shape(item, requestedFields)).Cast<object>().ToArray();
    }

    private static Dictionary<string, object?> Shape<TResponse>(
        TResponse item,
        IReadOnlyList<string> requestedFields)
    {
        var properties = typeof(TResponse)
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .ToDictionary(property => ToCamelCase(property.Name), StringComparer.OrdinalIgnoreCase);

        var shaped = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (var requestedField in requestedFields)
        {
            if (properties.TryGetValue(requestedField, out var property))
            {
                shaped[ToCamelCase(property.Name)] = property.GetValue(item);
            }
        }

        return shaped;
    }

    private static string ToCamelCase(string value)
    {
        return string.IsNullOrEmpty(value)
            ? value
            : char.ToLowerInvariant(value[0]) + value[1..];
    }
}
