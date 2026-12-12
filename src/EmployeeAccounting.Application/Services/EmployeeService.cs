using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;
using EmployeeAccounting.Domain;

namespace EmployeeAccounting.Application.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeValidator _validator;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IEmployeeValidator validator)
    {
        ArgumentNullException.ThrowIfNull(employeeRepository);
        ArgumentNullException.ThrowIfNull(validator);

        _employeeRepository = employeeRepository;
        _validator = validator;
    }

    public Task<IReadOnlyList<EmployeeListItemDto>> SearchAsync(
        EmployeeSearchFilter filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);

        if (filter.BirthDateFrom.HasValue &&
            filter.BirthDateTo.HasValue &&
            filter.BirthDateFrom.Value.Date > filter.BirthDateTo.Value.Date)
        {
            throw new ArgumentException("Дата рождения «С» не может быть позже даты «ПО».");
        }

        return _employeeRepository.SearchAsync(filter, cancellationToken);
    }

    public async Task<EmployeeDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        return employee is null ? null : MapToDetailsDto(employee);
    }

    public Task<int> CreateAsync(EmployeeDetailsDto dto, CancellationToken cancellationToken = default)
    {
        ValidateOrThrow(dto);

        Employee employee = MapToEntity(dto);
        return _employeeRepository.CreateAsync(employee, cancellationToken);
    }

    public Task UpdateAsync(EmployeeDetailsDto dto, CancellationToken cancellationToken = default)
    {
        ValidateOrThrow(dto);

        if (dto.Id <= 0)
        {
            throw new ArgumentException("Некорректный идентификатор сотрудника для обновления.", nameof(dto));
        }

        Employee employee = MapToEntity(dto);
        return _employeeRepository.UpdateAsync(employee, cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный идентификатор сотрудника для удаления.", nameof(id));
        }

        return _employeeRepository.DeleteAsync(id, cancellationToken);
    }

    private void ValidateOrThrow(EmployeeDetailsDto dto)
    {
        ValidationResult validationResult = _validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }
    }

    private static EmployeeDetailsDto MapToDetailsDto(Employee employee)
    {
        return new EmployeeDetailsDto
        {
            Id = employee.Id,
            LastName = employee.LastName,
            FirstName = employee.FirstName,
            Patronymic = employee.Patronymic,
            BirthDate = employee.BirthDate,
            LocalityId = employee.LocalityId,
            Phone = employee.Phone,
            Email = employee.Email,
            Address = employee.Address,
            PositionId = employee.PositionId,
            DepartmentId = employee.DepartmentId,
            Salary = employee.Salary,
            Note = employee.Note,
            Photo = employee.Photo
        };
    }

    private static Employee MapToEntity(EmployeeDetailsDto dto)
    {
        return new Employee
        {
            Id = dto.Id,
            LastName = dto.LastName.Trim(),
            FirstName = dto.FirstName.Trim(),
            Patronymic = dto.Patronymic.Trim(),
            BirthDate = dto.BirthDate.Date,
            LocalityId = dto.LocalityId,
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim(),
            Address = dto.Address.Trim(),
            PositionId = dto.PositionId is > 0 ? dto.PositionId : null,
            DepartmentId = dto.DepartmentId is > 0 ? dto.DepartmentId : null,
            Salary = dto.Salary,
            Note = dto.Note.Trim(),
            Photo = dto.Photo
        };
    }
}
