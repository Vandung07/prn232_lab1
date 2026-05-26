using Microsoft.AspNetCore.Mvc;
using PRN232.LAB1.API.Mapping;
using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Interfaces;

namespace PRN232.LAB1.API.Controllers;

[Route("api/students")]
public sealed class StudentsController(IStudentService studentService) : LmsControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedDataResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<PagedDataResponse>>> GetStudents(
        [FromQuery] ListQueryRequest query,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await studentService.GetStudentsAsync(query.ToQueryModel(), cancellationToken);
            return Success(ToPagedData(result, item => item.ToResponse(), query.GetFields()));
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> GetStudentById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var student = await studentService.GetStudentByIdAsync(id, cancellationToken);
            return Success(student.ToResponse());
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> CreateStudent(
        StudentUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var student = await studentService.CreateStudentAsync(request.ToModel(), cancellationToken);
            var response = student.ToResponse();
            return CreatedResource(nameof(GetStudentById), new { id = response.StudentId }, response);
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> UpdateStudent(
        int id,
        StudentUpsertRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var student = await studentService.UpdateStudentAsync(id, request.ToModel(), cancellationToken);
            return Success(student.ToResponse());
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
    public async Task<ActionResult<ApiResponse<object>>> DeleteStudent(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await studentService.DeleteStudentAsync(id, cancellationToken);
            return Deleted();
        }
        catch (Exception exception)
        {
            return HandleException(exception);
        }
    }
}
