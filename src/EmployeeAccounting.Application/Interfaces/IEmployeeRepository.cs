using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Domain;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<EmployeeListItemDto>> SearchAsync(
        EmployeeSearchFilter filter,
        CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
