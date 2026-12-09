namespace EmployeeAccounting.Application.Validation;

public class ValidationResult
{
    private readonly List<ValidationError> _errors = new List<ValidationError>();

    public bool IsValid => _errors.Count == 0;

    public List<ValidationError> Errors => _errors;

    public void AddError(string field, string message)
    {
        _errors.Add(new ValidationError(field, message));
    }

    public string? GetError(string field)
    {
        var error = _errors.FirstOrDefault(e => string.Equals(e.Field, field, StringComparison.OrdinalIgnoreCase));
        return error != null ? error.Message : null;
    }
}
