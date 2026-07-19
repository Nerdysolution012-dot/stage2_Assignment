

using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Data;
using StudentRecordAPI.Dtos;
using StudentRecordAPI.Model;
using StudentRecordAPI.Repository;
using StudentRecordAPI.Services.Interfaces;

namespace StudentRecordAPI.Services;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;
    public DepartmentRepository(AppDbContext context) => _context = context;

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .Select(department => new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            })
            .ToListAsync();
    }

    public async Task<ServiceResult<DepartmentDto>>
        GetByIdAsync(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Where(department => department.Id == id)
            .Select(department => new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            })
            .FirstOrDefaultAsync();

        if (department is null)
        {
            return ServiceResult<DepartmentDto>.NotFound(
                "Department not found.");
        }

        return ServiceResult<DepartmentDto>.Success(department);
    }

    public async Task<ServiceResult<DepartmentDto>>
        CreateAsync(CreateDepartmentDto createDepartmentDto)
    {
        var departmentName =
            createDepartmentDto.Name.Trim();

        /*
         * Business rule:
         * Department names must be unique regardless of case.
         *
         * This check gives the client a clear 409 response before
         * the database unique index is reached.
         */
        var duplicateExists = await _context.Departments
            .AnyAsync(department =>
                department.Name.ToLower() ==
                departmentName.ToLower());

        if (duplicateExists)
        {
            return ServiceResult<DepartmentDto>.Conflict(
                "A department with this name already exists.");
        }

        var department = new Department
        {
            Name = departmentName,
            Code = createDepartmentDto.Code.Trim()
        };

        _context.Departments.Add(department);

        await _context.SaveChangesAsync();

        return ServiceResult<DepartmentDto>.Success(
            new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            });
    }
}