namespace EmployeeAccounting.Application.Validation;

public sealed record ValidationError(string Field, string Message);
