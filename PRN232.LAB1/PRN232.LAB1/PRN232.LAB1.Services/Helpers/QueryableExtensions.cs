using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Helpers;

internal static class QueryableExtensions
{
    public static IQueryable<TEntity> ApplySorting<TEntity>(
        this IQueryable<TEntity> query,
        string? sort,
        IReadOnlyDictionary<string, Expression<Func<TEntity, object>>> allowedSorts,
        string defaultSort)
    {
        var sortText = string.IsNullOrWhiteSpace(sort) ? defaultSort : sort;
        var sortParts = sortText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        IOrderedQueryable<TEntity>? orderedQuery = null;

        foreach (var sortPart in sortParts)
        {
            var isDescending = sortPart.StartsWith("-", StringComparison.Ordinal);
            var fieldName = isDescending ? sortPart[1..] : sortPart;

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                continue;
            }

            if (!allowedSorts.TryGetValue(fieldName, out var sortExpression))
            {
                throw new BadRequestException($"Sort field '{fieldName}' is not supported.");
            }

            orderedQuery = orderedQuery is null
                ? ApplyFirstSort(query, sortExpression, isDescending)
                : ApplyNextSort(orderedQuery, sortExpression, isDescending);
        }

        return orderedQuery ?? query;
    }

    public static async Task<PagedResultModel<TModel>> ToPagedResultAsync<TEntity, TModel>(
        this IQueryable<TEntity> query,
        ResourceQueryModel queryModel,
        Func<TEntity, TModel> map,
        CancellationToken cancellationToken)
    {
        if (queryModel.Page < 1)
        {
            throw new BadRequestException("Page must be greater than or equal to 1.");
        }

        if (queryModel.Size < 1)
        {
            throw new BadRequestException("Size must be greater than or equal to 1.");
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalItems / (double)queryModel.Size);
        var skip = (queryModel.Page - 1) * queryModel.Size;
        var entities = await query.Skip(skip).Take(queryModel.Size).ToListAsync(cancellationToken);

        return new PagedResultModel<TModel>
        {
            Items = entities.Select(map).ToArray(),
            Pagination = new PaginationModel
            {
                Page = queryModel.Page,
                PageSize = queryModel.Size,
                TotalItems = totalItems,
                TotalPages = totalPages
            }
        };
    }

    private static IOrderedQueryable<TEntity> ApplyFirstSort<TEntity>(
        IQueryable<TEntity> query,
        Expression<Func<TEntity, object>> sortExpression,
        bool isDescending)
    {
        return isDescending ? query.OrderByDescending(sortExpression) : query.OrderBy(sortExpression);
    }

    private static IOrderedQueryable<TEntity> ApplyNextSort<TEntity>(
        IOrderedQueryable<TEntity> query,
        Expression<Func<TEntity, object>> sortExpression,
        bool isDescending)
    {
        return isDescending ? query.ThenByDescending(sortExpression) : query.ThenBy(sortExpression);
    }
}
