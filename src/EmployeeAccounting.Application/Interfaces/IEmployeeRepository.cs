using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Domain;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<List<EmployeeListItemDto>> SearchAsync(EmployeeSearchFilter filter);
    Task<Employee?> GetByIdAsync(int id);
    Task<int> CreateAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);
}
