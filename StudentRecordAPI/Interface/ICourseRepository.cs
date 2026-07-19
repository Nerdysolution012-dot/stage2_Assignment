
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRecordAPI.Services.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<CourseDto>> GetAllAsync();

        Task<ServiceResult<CourseDto>> CreateAsync(
            CreateCourseDto createCourseDto);
    }
}
