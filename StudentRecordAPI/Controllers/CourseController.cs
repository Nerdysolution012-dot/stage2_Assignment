

using Microsoft.AspNetCore.Mvc;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Services.Interfaces;


namespace StudentRecordsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _courseService;

    public CoursesController(ICourseRepository courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseDto>>> GetAll()
    {
        var courses =
            await _courseService.GetAllAsync();

        return Ok(courses);
    }

    [HttpPost]
    public async Task<ActionResult<CourseDto>>
        Create(CreateCourseDto createCourseDto)
    {
        var result =
            await _courseService.CreateAsync(
                createCourseDto);

        if (!result.IsSuccessful)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        return Created($"/api/courses/{result.Data!.Id}", result.Data);

    }
}