using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeListItemDto>> SearchAsync(EmployeeSearchFilter filter);
    Task<EmployeeDetailsDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(EmployeeDetailsDto employee);
    Task UpdateAsync(EmployeeDetailsDto employee);
    Task DeleteAsync(int id);
}
