using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;

namespace StudentRecordAPI.Controllers;

//When making database calls, always await the call since its asynchronous
[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly IstudentRepo _studentRepo;

    public StudentsController(IstudentRepo studentRepo)
    {
        _studentRepo = studentRepo;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAllStudents()
    {

        var students = await _studentRepo.GetStudents();
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto?>> GetStudent(int id)
    {
        var exisitingStudent = await _studentRepo.GetStudentById(id);

        if (exisitingStudent == null)
        {
            return NotFound($"{id} doesnt existing");
        }

        return Ok(exisitingStudent);
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent([FromBody] CreateStudentDto studentDto)
    {
        if (studentDto == null)
        {
            return BadRequest("Student cant be null");
        }

        var student = new CreateStudentDto
        {
            FullName = studentDto.FullName,
            Email = studentDto.Email,
            Age = studentDto.Age,
            EnrolmentDate = DateTime.UtcNow
        };

        var createdStudent = await _studentRepo.AddStudent(student);
        return CreatedAtAction(nameof(GetStudent), new { id = createdStudent.Id }, createdStudent);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<bool>> UpdateStudent(int id, UpdateStudentDto studentUpdateDto)
    {
        var response = await _studentRepo.UpdateStudent(studentUpdateDto, id);
        if (!response)
        {
            return NotFound($"Student with Id {id} not found");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<bool>> DeleteStudent(int id)
    {
        var response = await _studentRepo.DeleteStudent(id);

        if (!response)
        {
            return NotFound($"Student with Id {id} not found");
        }

        return NoContent();
    }
}
