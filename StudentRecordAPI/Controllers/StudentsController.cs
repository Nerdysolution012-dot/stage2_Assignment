using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentRecordAPI.Data;
using StudentRecordAPI.Model;

namespace StudentRecordAPI.Controllers;

//When making database calls, always await the call since its asynchronous
[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext context;

    public StudentsController(AppDbContext _context)
    {
        context = _context;
    }


    [HttpGet]
    public ActionResult<Student> GetAllStudents()
    {

        var students = context.Students.ToList();
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetStudent(int id)
    {
        if (id < 0)
        {
            return BadRequest($"{id} cant be negative");
        }

        var exisitingStudent = context.Students.FirstOrDefault(x => x.Id == id);

        if (exisitingStudent == null)
        {
            return NotFound($"{id} doesnt existing");
        }

        return Ok(exisitingStudent);
    }

    [HttpPost]
    public ActionResult<Student> CreateStudent([FromBody] Student student)
    {
        if (student == null)
        {
            return BadRequest("Student cant be null");
        }

        context.Students.Add(student);
        context.SaveChanges();
        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateStudent(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest("Id in the URL does not match Id in the body");
        }

        var existingStudent = context.Students.FirstOrDefault(x => x.Id == id);

        if (existingStudent == null)
        {
            return NotFound($"Student with Id {id} not found");
        }
        existingStudent.FullName = student.FullName;
        existingStudent.Age = student.Age;
        existingStudent.Email = student.Email;
        existingStudent.EnrolmentDate = student.EnrolmentDate;
        context.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult DeleteStudent(int id)
    {
        var existingStudent = context.Students.FirstOrDefault(x => x.Id == id);
        if (existingStudent == null)
        {
            return NotFound($"Student with Id {id} not found");
        }
        context.Students.Remove(existingStudent);
        context.SaveChanges();
        return NoContent();
    }
}
