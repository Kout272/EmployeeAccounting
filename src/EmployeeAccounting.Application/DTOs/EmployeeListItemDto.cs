namespace EmployeeAccounting.Application.DTOs;

public sealed class EmployeeListItemDto
{
    public int Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string Patronymic { get; set; } = string.Empty;

    public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();

    public DateTime BirthDate { get; set; }

    public string LocalityName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public string? PositionName { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public decimal Salary { get; set; }
}
