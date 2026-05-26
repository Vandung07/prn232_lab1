using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Interfaces;

namespace PRN232.LAB1.API.Controllers;

[Route("api/semesters")]
public sealed class SemestersController(ISemesterService semesterService) : LmsControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetSemesters(
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await semesterService.GetSemestersAsync(query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> GetSemesterById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var semester = await semesterService.GetSemesterByIdAsync(id, cancellationToken);
            return Success(semester.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> CreateSemester(
        SemesterUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var semester = await semesterService.CreateSemesterAsync(request.ToModel(), cancellationToken);
            var response = semester.ToResponse();
            return CreatedResource(nameof(GetSemesterById), new { id = response.SemesterId }, response);
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> UpdateSemester(
        int id,
        SemesterUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var semester = await semesterService.UpdateSemesterAsync(id, request.ToModel(), cancellationToken);
            return Success(semester.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteSemester(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await semesterService.DeleteSemesterAsync(id, cancellationToken);
            return Deleted();
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }
}
