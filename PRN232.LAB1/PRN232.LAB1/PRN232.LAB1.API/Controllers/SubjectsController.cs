using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Interfaces;

namespace PRN232.LAB1.API.Controllers;

[Route("api/subjects")]
public sealed class SubjectsController(ISubjectService subjectService) : LmsControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetSubjects(
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await subjectService.GetSubjectsAsync(query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> GetSubjectById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var subject = await subjectService.GetSubjectByIdAsync(id, cancellationToken);
            return Success(subject.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> CreateSubject(
        SubjectUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var subject = await subjectService.CreateSubjectAsync(request.ToModel(), cancellationToken);
            var response = subject.ToResponse();
            return CreatedResource(nameof(GetSubjectById), new { id = response.SubjectId }, response);
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> UpdateSubject(
        int id,
        SubjectUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var subject = await subjectService.UpdateSubjectAsync(id, request.ToModel(), cancellationToken);
            return Success(subject.ToResponse());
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
    public async Task<ActionResult<ApiResponse<object>>> DeleteSubject(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await subjectService.DeleteSubjectAsync(id, cancellationToken);
            return Deleted();
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }
}
