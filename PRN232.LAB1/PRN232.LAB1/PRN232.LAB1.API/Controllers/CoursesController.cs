using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Interfaces;

namespace PRN232.LAB1.API.Controllers;

[Route("api/courses")]
public sealed class CoursesController(
    ICourseService courseService,
    IEnrollmentService enrollmentService) : LmsControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetCourses(
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await courseService.GetCoursesAsync(query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> GetCourseById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var course = await courseService.GetCourseByIdAsync(id, cancellationToken);
            return Success(course.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}/enrollments")]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetCourseEnrollments(
        int id,
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await enrollmentService.GetEnrollmentsByCourseAsync(id, query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> CreateCourse(
        CourseUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var course = await courseService.CreateCourseAsync(request.ToModel(), cancellationToken);
            var response = course.ToResponse();
            return CreatedResource(nameof(GetCourseById), new { id = response.CourseId }, response);
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<CourseResponse>>> UpdateCourse(
        int id,
        CourseUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var course = await courseService.UpdateCourseAsync(id, request.ToModel(), cancellationToken);
            return Success(course.ToResponse());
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
    public async Task<ActionResult<ApiResponse<object>>> DeleteCourse(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await courseService.DeleteCourseAsync(id, cancellationToken);
            return Deleted();
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }
}
