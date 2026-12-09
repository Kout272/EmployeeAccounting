namespace EmployeeAccounting.Application.Validation;

public class ValidationException : Exception
{
    public ValidationResult ValidationResult { get; }

    public ValidationException(ValidationResult validationResult)
        : base(string.Join(Environment.NewLine, validationResult.Errors.Select(e => e.Message)))
    {
        ValidationResult = validationResult;
    }
}
