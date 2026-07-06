using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using System;

public class StudentRepo : IstudentRepo
{

    private readonly AppDbContext _context;
    public StudentRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentDto>> GetStudents()
    {
        var students = await _context.Students.ToListAsync();

        var response = students.Select(x => new StudentDto
        {
            Id = x.Id,
            FullName = x.FullName,
            Email = x.Email,
            Age = x.Age,
            EnrolmentDate = x.EnrolmentDate
        }).ToList();

        return response;
    }


    public async Task<StudentDto?> GetStudentById(int id)
    {
        var student = _context.Students.FirstOrDefault(x => x.Id == id);

        if (student == null)
        {
            return null;
        }

        var studentDto = new StudentDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            Age = student.Age,
            EnrolmentDate = student.EnrolmentDate
        };

        return studentDto;
    }

    public async Task<StudentDto> AddStudent(CreateStudentDto studentDto)
    {
        var newStudent = new Student
        {
            FullName = studentDto.FullName,
            Email = studentDto.Email,
            Age = studentDto.Age,
            EnrolmentDate = DateTime.UtcNow
        };

        _context.Students.Add(newStudent);
        await _context.SaveChangesAsync();

        var createdStudentDto = new StudentDto
        {
            Id = newStudent.Id,
            FullName = newStudent.FullName,
            Email = newStudent.Email,
            Age = newStudent.Age,
            EnrolmentDate = newStudent.EnrolmentDate
        };

        return createdStudentDto;
    }

    public async Task<bool> DeleteStudent(int id)
    {
        var existingData = _context.Students.FirstOrDefault(x => x.Id == id);

        if (existingData == null)
        {
            return false;
        }

        _context.Students.Remove(existingData);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStudent(UpdateStudentDto studentUpdateDto, int id)
    {
        var student = new Student
        {
            FullName = studentUpdateDto.FullName,
            Email = studentUpdateDto.Email,
            Age = studentUpdateDto.Age
        };

        var existingData = _context.Students.FirstOrDefault(x => x.Id == id);

        if (existingData == null)
        {
            return false;
        }



        existingData.FullName = student.FullName;
        existingData.Email = student.Email;
        existingData.Age = student.Age;

        await _context.SaveChangesAsync();
        return true;

    }
}
