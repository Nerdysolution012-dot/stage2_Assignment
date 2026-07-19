
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRecordAPI.Services.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<StudentDto>> GetAllAsync();
        Task<ServiceResult<StudentDto>> GetByIdAsync(int id);
        Task<ServiceResult<StudentDto>> CreateAsync(CreateStudentDto createStudentDto);

        Task<ServiceResult> UpdateAsync(int id, UpdateStudentDto updateStudentDto);

        Task<ServiceResult> DeleteAsync(int id);

        Task<ServiceResult<List<StudentEnrollmentDto>>> GetStudentEnrollmentsAsync(int studentId);

    }
}
