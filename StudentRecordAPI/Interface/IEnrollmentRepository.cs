
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using System.Threading.Tasks;

namespace StudentRecordAPI.Services.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<ServiceResult<EnrollmentDto>> CreateAsync(
               CreateEnrollmentDto createEnrollmentDto);
    }
}
