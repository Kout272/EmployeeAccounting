using System.Text.RegularExpressions;
using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Validation;

public class EmployeeValidator : IEmployeeValidator
{
    public const int MaxPhotoSizeBytes = 10 * 1024 * 1024;

    private static readonly DateTime MinBirthDate = new DateTime(1900, 1, 1);
    private static readonly Regex PhoneRegex = new Regex(@"^\+?[\d\s\-\(\)]{10,20}$");
    private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");

    public ValidationResult Validate(EmployeeDetailsDto employee)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(employee.LastName))
            result.AddError("LastName", "Необходимо указать фамилию.");

        if (string.IsNullOrWhiteSpace(employee.FirstName))
            result.AddError("FirstName", "Необходимо указать имя.");

        if (string.IsNullOrWhiteSpace(employee.Patronymic))
            result.AddError("Patronymic", "Необходимо указать отчество.");

        if (employee.BirthDate < MinBirthDate || employee.BirthDate.Date > DateTime.Today)
            result.AddError("BirthDate", "Укажите корректную дату рождения.");

        if (employee.LocalityId <= 0)
            result.AddError("LocalityId", "Необходимо выбрать место рождения.");

        if (!string.IsNullOrWhiteSpace(employee.Phone))
        {
            var phone = employee.Phone.Trim();
            var digitsCount = phone.Count(char.IsDigit);
            if (!PhoneRegex.IsMatch(phone) || digitsCount < 10 || digitsCount > 15)
                result.AddError("Phone", "Некорректный формат телефонного номера.");
        }

        if (!string.IsNullOrWhiteSpace(employee.Email))
        {
            var email = employee.Email.Trim();
            if (!EmailRegex.IsMatch(email))
                result.AddError("Email", "Некорректный формат адреса электронной почты.");
        }

        if (employee.Salary < 0)
            result.AddError("Salary", "Зарплата не может быть отрицательной.");

        if (employee.Photo != null && employee.Photo.Length > MaxPhotoSizeBytes)
            result.AddError("Photo", "Размер фотографии не должен превышать 10 МБ.");

        return result;
    }
}