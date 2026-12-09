using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeListItemDto>> SearchAsync(
        EmployeeSearchFilter filter,
        CancellationToken cancellationToken = default);

    Task<EmployeeDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(EmployeeDetailsDto employee, CancellationToken cancellationToken = default);

    Task UpdateAsync(EmployeeDetailsDto employee, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
