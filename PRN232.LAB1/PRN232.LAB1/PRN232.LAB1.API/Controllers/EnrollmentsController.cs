using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Interfaces;

namespace PRN232.LAB1.API.Controllers;

[Route("api/enrollments")]
public sealed class EnrollmentsController(IEnrollmentService enrollmentService) : LmsControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetEnrollments(
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await enrollmentService.GetEnrollmentsAsync(query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> GetEnrollmentById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var enrollment = await enrollmentService.GetEnrollmentByIdAsync(id, cancellationToken);
            return Success(enrollment.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> CreateEnrollment(
        EnrollmentUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var enrollment = await enrollmentService.CreateEnrollmentAsync(request.ToModel(), cancellationToken);
            var response = enrollment.ToResponse();
            return CreatedResource(nameof(GetEnrollmentById), new { id = response.EnrollmentId }, response);
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<EnrollmentResponse>>> UpdateEnrollment(
        int id,
        EnrollmentUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var enrollment = await enrollmentService.UpdateEnrollmentAsync(id, request.ToModel(), cancellationToken);
            return Success(enrollment.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteEnrollment(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await enrollmentService.DeleteEnrollmentAsync(id, cancellationToken);
            return Deleted();
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }
}
