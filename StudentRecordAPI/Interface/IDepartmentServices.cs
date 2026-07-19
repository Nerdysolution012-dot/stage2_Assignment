
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRecordAPI.Services.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<DepartmentDto>> GetAllAsync();

        Task<ServiceResult<DepartmentDto>> GetByIdAsync(int id);

        Task<ServiceResult<DepartmentDto>> CreateAsync(
            CreateDepartmentDto createDepartmentDto);
    }
}
