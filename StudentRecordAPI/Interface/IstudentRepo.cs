using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using System;

public interface IstudentRepo
{
    Task<IEnumerable<StudentDto>> GetStudents();
    Task<StudentDto?> GetStudentById(int id);
    Task<StudentDto> AddStudent(CreateStudentDto studentDto);

    Task<bool> UpdateStudent(UpdateStudentDto studentUpdateDto, int id);

    Task<bool> DeleteStudent(int id);

}
