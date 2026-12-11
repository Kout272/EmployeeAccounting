using System.Text.RegularExpressions;
using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Validation;

public sealed partial class EmployeeValidator : IEmployeeValidator
{
    public const int MaxPhotoSizeBytes = 10 * 1024 * 1024; // 10 МБ
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 30;
    public const int MaxEmailLength = 150;
    public const int MaxAddressLength = 300;

    private static readonly DateTime MinBirthDate = new(1900, 1, 1);

    [GeneratedRegex(@"^\+?[\d\s\-\(\)]{10,20}$", RegexOptions.Compiled)]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    public ValidationResult Validate(EmployeeDetailsDto employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        ValidationResult result = new();

        if (string.IsNullOrWhiteSpace(employee.LastName))
        {
            result.AddError(nameof(employee.LastName), "Необходимо указать фамилию.");
        }
        else if (employee.LastName.Trim().Length > MaxNameLength)
        {
            result.AddError(nameof(employee.LastName), $"Фамилия не должна превышать {MaxNameLength} символов.");
        }

        if (string.IsNullOrWhiteSpace(employee.FirstName))
        {
            result.AddError(nameof(employee.FirstName), "Необходимо указать имя.");
        }
        else if (employee.FirstName.Trim().Length > MaxNameLength)
        {
            result.AddError(nameof(employee.FirstName), $"Имя не должно превышать {MaxNameLength} символов.");
        }

        if (string.IsNullOrWhiteSpace(employee.Patronymic))
        {
            result.AddError(nameof(employee.Patronymic), "Необходимо указать отчество.");
        }
        else if (employee.Patronymic.Trim().Length > MaxNameLength)
        {
            result.AddError(nameof(employee.Patronymic), $"Отчество не должно превышать {MaxNameLength} символов.");
        }

        if (employee.BirthDate < MinBirthDate || employee.BirthDate.Date > DateTime.Today)
        {
            result.AddError(
                nameof(employee.BirthDate),
                $"Дата рождения должна быть в диапазоне от {MinBirthDate:dd.MM.yyyy} до {DateTime.Today:dd.MM.yyyy}.");
        }

        if (employee.LocalityId <= 0)
        {
            result.AddError(nameof(employee.LocalityId), "Необходимо выбрать место рождения.");
        }

        if (!string.IsNullOrWhiteSpace(employee.Phone))
        {
            string phone = employee.Phone.Trim();
            int digitsCount = phone.Count(char.IsDigit);
            if (phone.Length > MaxPhoneLength || !PhoneRegex().IsMatch(phone) || digitsCount is < 10 or > 15)
            {
                result.AddError(
                    nameof(employee.Phone),
                    "Некорректный формат телефонного номера (например: +375 (29) 123-45-67).");
            }
        }

        if (!string.IsNullOrWhiteSpace(employee.Email))
        {
            string email = employee.Email.Trim();
            if (email.Length > MaxEmailLength || !EmailRegex().IsMatch(email))
            {
                result.AddError(
                    nameof(employee.Email),
                    "Некорректный формат адреса электронной почты (например: user@example.com).");
            }
        }

        if (!string.IsNullOrWhiteSpace(employee.Address) && employee.Address.Trim().Length > MaxAddressLength)
        {
            result.AddError(nameof(employee.Address), $"Адрес не должен превышать {MaxAddressLength} символов.");
        }

        if (employee.Salary < 0)
        {
            result.AddError(nameof(employee.Salary), "Зарплата не может быть отрицательной.");
        }

        if (employee.Photo is { Length: > MaxPhotoSizeBytes })
        {
            result.AddError(nameof(employee.Photo), "Размер фотографии не должен превышать 10 МБ.");
        }

        return result;
    }
}
