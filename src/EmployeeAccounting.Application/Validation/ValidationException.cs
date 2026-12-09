namespace EmployeeAccounting.Application.Validation;

public sealed class ValidationException : Exception
{
    public ValidationResult ValidationResult { get; }

    public ValidationException(ValidationResult validationResult)
        : base(BuildMessage(validationResult))
    {
        ValidationResult = validationResult;
    }

    private static string BuildMessage(ValidationResult validationResult)
    {
        return string.Join(
            Environment.NewLine,
            validationResult.Errors.Select(e => e.Message));
    }
}
