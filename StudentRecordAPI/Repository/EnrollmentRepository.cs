using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using StudentRecordAPI.Services.Interfaces;

namespace StudentRecordAPI.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<EnrollmentDto>>
            CreateAsync(CreateEnrollmentDto createEnrollmentDto)
        {
            if (createEnrollmentDto.EnrollmentDate.Date >
                DateTime.Today)
            {
                return ServiceResult<EnrollmentDto>.BadRequest(
                    "EnrollmentDate cannot be in the future.");
            }

            var studentExists = await _context.Students
                .AnyAsync(student =>
                    student.Id == createEnrollmentDto.StudentId);

            if (!studentExists)
            {
                return ServiceResult<EnrollmentDto>.BadRequest(
                    "Student does not exist.");
            }

            var courseExists = await _context.Courses
                .AnyAsync(course =>
                    course.Id == createEnrollmentDto.CourseId);

            if (!courseExists)
            {
                return ServiceResult<EnrollmentDto>.BadRequest(
                    "Course does not exist.");
            }

            /*
             * Business rule:
             * The same student cannot enroll in the same course twice.
             */
            var duplicateEnrollmentExists =
                await _context.Enrollments.AnyAsync(enrollment =>
                    enrollment.StudentId ==
                    createEnrollmentDto.StudentId
                    &&
                    enrollment.CourseId ==
                    createEnrollmentDto.CourseId);

            if (duplicateEnrollmentExists)
            {
                return ServiceResult<EnrollmentDto>.Conflict(
                    "The student is already enrolled in this course.");
            }

            var enrollment = new Enrollment
            {
                StudentId = createEnrollmentDto.StudentId,
                CourseId = createEnrollmentDto.CourseId,
                EnrollmentDate =
                    createEnrollmentDto.EnrollmentDate,
                Grade = createEnrollmentDto.Grade
            };

            _context.Enrollments.Add(enrollment);

            await _context.SaveChangesAsync();

            var enrollmentDto = await _context.Enrollments
                .AsNoTracking()
                .Where(savedEnrollment =>
                    savedEnrollment.Id == enrollment.Id)
                .Select(savedEnrollment => new EnrollmentDto
                {
                    Id = savedEnrollment.Id,
                    StudentId = savedEnrollment.StudentId,
                    StudentName =
                        savedEnrollment.Student.FullName,
                    CourseId = savedEnrollment.CourseId,
                    CourseTitle =
                        savedEnrollment.Course.Title,
                    EnrollmentDate =
                        savedEnrollment.EnrollmentDate,
                    Grade = savedEnrollment.Grade
                })
                .FirstAsync();

            return ServiceResult<EnrollmentDto>.Success(
                enrollmentDto);
        }
    }
}
