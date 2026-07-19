
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using StudentRecordAPI.Repository;
using StudentRecordAPI.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRecordAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _studentService;

    public StudentsController(IStudentRepository studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentDto>>> GetAll()
    {
        var students = await _studentService.GetAllAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById(
        int id)
    {
        var result = await _studentService.GetByIdAsync(id);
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
    public async Task<ActionResult<StudentDto>> Create(CreateStudentDto createStudentDto)

    {
        var result = await _studentService.CreateAsync(createStudentDto);


        if (!result.IsSuccessful)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateStudentDto updateStudentDto)
    {
        var result = await _studentService.UpdateAsync(
            id,
            updateStudentDto);

        if (result.ResultType ==
            ServiceResultType.NotFound)
        {
            return NotFound(new
            {
                message = result.Message
            });
        }

        if (result.ResultType ==
            ServiceResultType.BadRequest)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result =
            await _studentService.DeleteAsync(id);

        if (!result.IsSuccessful)
        {
            return NotFound(new
            {
                message = result.Message
            });
        }

        return NoContent();
    }

    [HttpGet("{id:int}/enrollments")]
    public async Task<
        ActionResult<List<StudentEnrollmentDto>>>
        GetEnrollments(int id)
    {
        var result =
            await _studentService
                .GetStudentEnrollmentsAsync(id);

        if (!result.IsSuccessful)
        {
            return NotFound(new
            {
                message = result.Message
            });
        }

        return Ok(result.Data);
    }
}

//[ApiController]
//[Route("api/[controller]")]
//public class StudentsController : ControllerBase
//{
//    private readonly IstudentRepo _studentRepo;
//    private readonly AppDbContext _context;

//    public StudentsController(IstudentRepo studentRepo, AppDbContext context)
//    {
//        _studentRepo = studentRepo;
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAllStudents()
//    {
//        var students = await _studentRepo.GetStudents();
//        return Ok(students);
//    }

//    [HttpGet("{id:int}")]
//    public async Task<ActionResult<StudentDto?>> GetStudent(int id)
//    {
//        var existingStudent = await _studentRepo.GetStudentById(id);
//        if (existingStudent == null) return NotFound($"{id} doesn't exist");
//        return Ok(existingStudent);
//    }

//    [HttpPost]
//    public async Task<ActionResult<StudentDto>> CreateStudent([FromBody] CreateStudentDto studentDto)
//    {
//        if (studentDto == null)
//            return BadRequest("Student cannot be null.");

//        // [ApiController] enforces ModelState and will automatically return 400 with default body when invalid.

//        // Business-rule: DepartmentId must reference an existing department
//        var deptExists = await _context.Departments.AnyAsync(d => d.Id == studentDto.DepartmentId);
//        if (!deptExists)
//            return BadRequest(new { message = "Department does not exist." });

//        // Business-rule: enrolment date cannot be in the future
//        if (studentDto.EnrolmentDate > DateTime.UtcNow)
//            return BadRequest(new { message = "EnrolmentDate cannot be in the future." });

//        var createdStudent = await _studentRepo.AddStudent(studentDto);
//        return CreatedAtAction(nameof(GetStudent), new { id = createdStudent.Id }, createdStudent);
//    }

//    [HttpPut("{id:int}")]
//    public async Task<ActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto studentUpdateDto)
//    {
//        if (studentUpdateDto == null) return BadRequest();

//        // Business-rule: DepartmentId must reference existing department
//        var deptExists = await _context.Departments.AnyAsync(d => d.Id == studentUpdateDto.DepartmentId);
//        if (!deptExists)
//            return BadRequest(new { message = "Department does not exist." });

//        // Business-rule: enrolment date cannot be in the future
//        if (studentUpdateDto.EnrolmentDate > DateTime.UtcNow)
//            return BadRequest(new { message = "EnrolmentDate cannot be in the future." });

//        var response = await _studentRepo.UpdateStudent(studentUpdateDto, id);
//        if (!response) return NotFound($"Student with Id {id} not found");

//        return NoContent();
//    }

//    [HttpDelete("{id:int}")]
//    public async Task<ActionResult> DeleteStudent(int id)
//    {
//        var response = await _studentRepo.DeleteStudent(id);
//        if (!response) return NotFound($"Student with Id {id} not found");
//        return NoContent();
//    }
//}
