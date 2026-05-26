using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class LmsControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> Success<T>(T data, string message = "Request processed successfully")
    {
        return Ok(ApiResponse<T>.Ok(data, message));
    }

    protected ActionResult<ApiResponse<T>> CreatedResource<T>(
        string actionName,
        object routeValues,
        T data)
    {
        return CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, "Resource created successfully"));
    }

    protected ActionResult<ApiResponse<object>> Deleted()
    {
        return Ok(ApiResponse<object>.Ok(null, "Resource deleted successfully"));
    }

    protected static PagedDataResponse ToPagedData<TModel, TResponse>(
        PagedResultModel<TModel> result,
        Func<TModel, TResponse> map,
        IReadOnlyList<string> requestedFields)
    {
        var responseItems = result.Items.Select(map).ToArray();

        return new PagedDataResponse
        {
            Items = FieldSelection.ShapeMany(responseItems, requestedFields),
            Pagination = PaginationResponse.FromModel(result.Pagination)
        };
    }

    protected ActionResult HandleException(Exception exception)
    {
        return exception switch
        {
            BadRequestException badRequestException => BadRequest(
                ApiResponse<object>.Fail("Bad request", badRequestException.Errors)),
            NotFoundException notFoundException => NotFound(
                ApiResponse<object>.Fail("Resource not found", [notFoundException.Message])),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse<object>.Fail("Internal server error", ["An unexpected error occurred."]))
        };
    }
}
