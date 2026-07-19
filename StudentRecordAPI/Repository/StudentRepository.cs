
using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using StudentRecordAPI.Repository;
using StudentRecordAPI.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRecordAPI.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .OrderBy(student => student.FullName)
                .Select(student => new StudentDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,
                    Age = student.Age,
                    EnrolmentDate = student.EnrolmentDate,
                    DepartmentId = student.DepartmentId,
                    DepartmentName = student.Department.Name,

                    EnrolledCourseTitles = student.Enrollments
                        .Select(enrollment => enrollment.Course.Title)
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<StudentDto>>
            GetByIdAsync(int id)
        {
            var student = await _context.Students
                .AsNoTracking()
                .Where(student => student.Id == id)
                .Select(student => new StudentDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,
                    Age = student.Age,
                    EnrolmentDate = student.EnrolmentDate,
                    DepartmentId = student.DepartmentId,
                    DepartmentName = student.Department.Name,

                    EnrolledCourseTitles = student.Enrollments
                        .Select(enrollment => enrollment.Course.Title)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (student is null)
            {
                return ServiceResult<StudentDto>.NotFound(
                    "Student not found.");
            }

            return ServiceResult<StudentDto>.Success(student);
        }

        public async Task<ServiceResult<StudentDto>>
            CreateAsync(CreateStudentDto createStudentDto)
        {
            // Business rule: the enrolment date cannot be in the future.
            if (createStudentDto.EnrolmentDate.Date > DateTime.Today)
            {
                return ServiceResult<StudentDto>.BadRequest(
                    "EnrolmentDate cannot be in the future.");
            }

            // Business rule: the supplied department must exist.
            var departmentExists = await _context.Departments
                .AnyAsync(department =>
                    department.Id == createStudentDto.DepartmentId);

            if (!departmentExists)
            {
                return ServiceResult<StudentDto>.BadRequest(
                    "Department does not exist.");
            }

            var student = new Student
            {
                FullName = createStudentDto.FullName.Trim(),
                Email = createStudentDto.Email.Trim(),
                Age = createStudentDto.Age,
                EnrolmentDate = createStudentDto.EnrolmentDate,
                DepartmentId = createStudentDto.DepartmentId
            };

            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(student.Id);
        }

        public async Task<ServiceResult> UpdateAsync(
            int id,
            UpdateStudentDto updateStudentDto)
        {
            var student = await _context.Students
                .FindAsync(id);

            if (student is null)
            {
                return ServiceResult.NotFound(
                    "Student not found.");
            }

            if (updateStudentDto.EnrolmentDate.Date > DateTime.Today)
            {
                return ServiceResult.BadRequest(
                    "EnrolmentDate cannot be in the future.");
            }

            var departmentExists = await _context.Departments
                .AnyAsync(department =>
                    department.Id == updateStudentDto.DepartmentId);

            if (!departmentExists)
            {
                return ServiceResult.BadRequest(
                    "Department does not exist.");
            }

            student.FullName = updateStudentDto.FullName.Trim();
            student.Email = updateStudentDto.Email.Trim();
            student.Age = updateStudentDto.Age;
            student.EnrolmentDate = updateStudentDto.EnrolmentDate;
            student.DepartmentId = updateStudentDto.DepartmentId;

            await _context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var student = await _context.Students
                .FindAsync(id);

            if (student is null)
            {
                return ServiceResult.NotFound(
                    "Student not found.");
            }

            _context.Students.Remove(student);

            await _context.SaveChangesAsync();

            return ServiceResult.Success();
        }

        public async Task<ServiceResult<List<StudentEnrollmentDto>>>
            GetStudentEnrollmentsAsync(int studentId)
        {
            var studentExists = await _context.Students
                .AnyAsync(student => student.Id == studentId);

            if (!studentExists)
            {
                return ServiceResult<List<StudentEnrollmentDto>>
                    .NotFound("Student not found.");
            }

            var enrollments = await _context.Enrollments
                .AsNoTracking()
                .Where(enrollment =>
                    enrollment.StudentId == studentId)
                .Select(enrollment => new StudentEnrollmentDto
                {
                    EnrollmentId = enrollment.Id,
                    CourseId = enrollment.CourseId,
                    CourseTitle = enrollment.Course.Title,
                    EnrollmentDate = enrollment.EnrollmentDate,
                    Grade = enrollment.Grade
                })
                .ToListAsync();

            return ServiceResult<List<StudentEnrollmentDto>>
                .Success(enrollments);
        }
    }
}