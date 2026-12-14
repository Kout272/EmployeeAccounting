using System.Text.RegularExpressions;
using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Validation;

public class EmployeeValidator : IEmployeeValidator
{
    // Константы ограничений, совпадают со схемой таблиц в PostgreSQL
    public const int MaxPhotoSizeBytes = 10 * 1024 * 1024;
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 30;
    public const int MaxEmailLength = 150;
    public const int MaxAddressLength = 300;
    public const int MinEmployeeAge = 16;
    public const int MaxEmployeeAge = 90;

    private static readonly Regex NamePartRegex = new Regex(@"^[А-ЯЁІЎA-Z][а-яёіўa-z]+$");
    // Проверяем мобильные (25, 29, 33, 44) и городские коды Беларуси
    private static readonly Regex BelarusPhoneRegex = new Regex(@"^(\+?375|80)(15|16|17|21|22|23|25|29|33|44)\d{7}$");
    private static readonly Regex PhoneCharsRegex = new Regex(@"^[\d\+\-\(\)\s]+$");
    private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");

    public ValidationResult Validate(EmployeeDetailsDto employee)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee));

        var result = new ValidationResult();

        ValidateNamePart(result, "LastName", "Фамилия", employee.LastName);
        ValidateNamePart(result, "FirstName", "Имя", employee.FirstName);
        ValidateNamePart(result, "Patronymic", "Отчество", employee.Patronymic);

        // Возраст берем в разумных пределах от 16 до 90 лет
        var minBirthDate = DateTime.Today.AddYears(-MaxEmployeeAge);
        var maxBirthDate = DateTime.Today.AddYears(-MinEmployeeAge);

        if (employee.BirthDate == default)
        {
            result.AddError("BirthDate", "Необходимо указать дату рождения.");
        }
        else if (employee.BirthDate.Date < minBirthDate || employee.BirthDate.Date > maxBirthDate)
        {
            result.AddError(
                "BirthDate",
                $"Возраст работника должен быть от {MinEmployeeAge} до {MaxEmployeeAge} лет ({minBirthDate:dd.MM.yyyy} - {maxBirthDate:dd.MM.yyyy}).");
        }

        if (employee.LocalityId <= 0)
        {
            result.AddError("LocalityId", "Необходимо выбрать место рождения.");
        }

        // Проверяем телефон только если пользователь его ввел
        if (!string.IsNullOrWhiteSpace(employee.Phone))
        {
            var phone = employee.Phone.Trim();
            if (phone.Length > MaxPhoneLength || !IsValidBelarusPhone(phone))
            {
                result.AddError(
                    "Phone",
                    "Укажите корректный номер РБ: +375 (29/33/44/25/17/...) XXX-XX-XX или 8 (029/033/044/025/017/...) XXX-XX-XX.");
            }
        }

        // Проверка email также опциональна, но при заполнении сверяем формат
        if (!string.IsNullOrWhiteSpace(employee.Email))
        {
            var email = employee.Email.Trim();
            if (email.Length > MaxEmailLength || !EmailRegex.IsMatch(email))
            {
                result.AddError(
                    "Email",
                    "Некорректный формат адреса электронной почты (например: user@example.com).");
            }
        }

        if (!string.IsNullOrWhiteSpace(employee.Address) && employee.Address.Trim().Length > MaxAddressLength)
        {
            result.AddError("Address", $"Адрес не должен превышать {MaxAddressLength} символов.");
        }

        // Проверяем зарплату и размер загруженной фотографии
        if (employee.Salary < 0)
        {
            result.AddError("Salary", "Зарплата не может быть отрицательной.");
        }

        if (employee.Photo != null && employee.Photo.Length > MaxPhotoSizeBytes)
        {
            result.AddError("Photo", "Размер фотографии не должен превышать 10 МБ.");
        }

        return result;
    }

    // Очищаем номер от скобок, пробелов и дефисов перед сверкой с регуляркой
    private static bool IsValidBelarusPhone(string phone)
    {
        if (!PhoneCharsRegex.IsMatch(phone))
            return false;

        var digits = new string(phone.Where(char.IsDigit).ToArray());
        var normalized = phone.StartsWith("+") ? "+" + digits : digits;

        return BelarusPhoneRegex.IsMatch(normalized);
    }

    // Общая проверка для Фамилии, Имени и Отчества
    private static void ValidateNamePart(ValidationResult result, string fieldName, string displayName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            result.AddError(fieldName, $"Необходимо указать поле '{displayName}'.");
            return;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxNameLength)
        {
            result.AddError(fieldName, $"Поле '{displayName}' не должно превышать {MaxNameLength} символов.");
            return;
        }

        if (!NamePartRegex.IsMatch(trimmed))
        {
            result.AddError(
                fieldName,
                $"Поле '{displayName}' должно начинаться с одной заглавной буквы, остальные буквы - строчные.");
        }
    }
}
