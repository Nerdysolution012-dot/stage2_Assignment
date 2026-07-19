using Microsoft.AspNetCore.Mvc;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using StudentRecordAPI.Services.Interfaces;


namespace StudentRecordsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentRepository _enrollmentService;

    public EnrollmentsController(IEnrollmentRepository enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentDto>>
        Create(CreateEnrollmentDto createEnrollmentDto)
    {
        var result =
            await _enrollmentService.CreateAsync(
                createEnrollmentDto);

        if (result.ResultType ==
            ServiceResultType.BadRequest)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        if (result.ResultType ==
            ServiceResultType.Conflict)
        {
            return Conflict(new
            {
                message = result.Message
            });
        }

        return Created(
            $"/api/students/{result.Data!.StudentId}/enrollments",
            result.Data);
    }
}