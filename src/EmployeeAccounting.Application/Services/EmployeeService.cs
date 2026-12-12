using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;
using EmployeeAccounting.Domain;

namespace EmployeeAccounting.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeValidator _validator;

    public EmployeeService(IEmployeeRepository employeeRepository, IEmployeeValidator validator)
    {
        _employeeRepository = employeeRepository;
        _validator = validator;
    }

    // Поиск работников с проверкой корректности диапазона дат рождения
    public Task<List<EmployeeListItemDto>> SearchAsync(EmployeeSearchFilter filter)
    {
        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        if (filter.BirthDateFrom.HasValue &&
            filter.BirthDateTo.HasValue &&
            filter.BirthDateFrom.Value.Date > filter.BirthDateTo.Value.Date)
        {
            throw new ArgumentException("Дата рождения 'С' не может быть позже даты 'ПО'.");
        }

        return _employeeRepository.SearchAsync(filter);
    }

    // Получение полной карточки работника по id
    public async Task<EmployeeDetailsDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            return null;

        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return null;

        return MapToDetailsDto(employee);
    }

    // Создание новой записи после валидации
    public Task<int> CreateAsync(EmployeeDetailsDto dto)
    {
        ValidateOrThrow(dto);

        var employee = MapToEntity(dto);
        return _employeeRepository.CreateAsync(employee);
    }

    // Обновление существующего работника
    public Task UpdateAsync(EmployeeDetailsDto dto)
    {
        ValidateOrThrow(dto);

        if (dto.Id <= 0)
            throw new ArgumentException("Некорректный идентификатор сотрудника для обновления.", nameof(dto));

        var employee = MapToEntity(dto);
        return _employeeRepository.UpdateAsync(employee);
    }

    // Удаление работника по id
    public Task DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Некорректный идентификатор сотрудника для удаления.", nameof(id));

        return _employeeRepository.DeleteAsync(id);
    }

    // Перед сохранением всегда прогоняем данные через валидатор
    private void ValidateOrThrow(EmployeeDetailsDto dto)
    {
        var validationResult = _validator.Validate(dto);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult);
    }

    // Перевод сущности Domain в DTO для формы карточки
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

    // Перевод DTO из формы в сущность Domain с обрезкой лишних пробелов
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
            PositionId = dto.PositionId.HasValue && dto.PositionId.Value > 0 ? dto.PositionId : null,
            DepartmentId = dto.DepartmentId.HasValue && dto.DepartmentId.Value > 0 ? dto.DepartmentId : null,
            Salary = dto.Salary,
            Note = dto.Note.Trim(),
            Photo = dto.Photo
        };
    }
}
