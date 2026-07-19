

using Microsoft.AspNetCore.Mvc;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using StudentRecordAPI.Services.Interfaces;


namespace StudentRecordsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentRepository _departmentService;

    public DepartmentsController(IDepartmentRepository departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>>
        GetAll()
    {
        var departments =
            await _departmentService.GetAllAsync();

        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>>
        GetById(int id)
    {
        var result =
            await _departmentService.GetByIdAsync(id);

        if (!result.IsSuccessful)
        {
            return NotFound(new
            {
                message = result.Message
            });
        }

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>>
        Create(CreateDepartmentDto createDepartmentDto)
    {
        var result =
            await _departmentService.CreateAsync(
                createDepartmentDto);

        if (result.ResultType == ServiceResultType.Conflict)
        {
            return Conflict(new
            {
                message = result.Message
            });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id });

    }
}
