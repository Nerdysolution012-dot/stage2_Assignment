using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using StudentRecordAPI.Services.Interfaces;

namespace StudentRecordAPI.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseDto>> GetAllAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .OrderBy(course => course.Title)
                .Select(course => new CourseDto
                {
                    Id = course.Id,
                    Title = course.Title,
                    Credits = course.Credits,
                    DepartmentId = course.DepartmentId,
                    DepartmentName = course.Department.Name
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<CourseDto>>
            CreateAsync(CreateCourseDto createCourseDto)
        {
            var departmentExists = await _context.Departments
                .AnyAsync(department =>
                    department.Id == createCourseDto.DepartmentId);

            if (!departmentExists)
            {
                return ServiceResult<CourseDto>.BadRequest(
                    "Department does not exist.");
            }

            var course = new Course
            {
                Title = createCourseDto.Title.Trim(),
                Credits = createCourseDto.Credits,
                DepartmentId = createCourseDto.DepartmentId
            };

            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            var courseDto = await _context.Courses
                .AsNoTracking()
                .Where(savedCourse =>
                    savedCourse.Id == course.Id)
                .Select(savedCourse => new CourseDto
                {
                    Id = savedCourse.Id,
                    Title = savedCourse.Title,
                    Credits = savedCourse.Credits,
                    DepartmentId = savedCourse.DepartmentId,
                    DepartmentName = savedCourse.Department.Name
                })
                .FirstAsync();

            return ServiceResult<CourseDto>.Success(courseDto);
        }
    }

}
