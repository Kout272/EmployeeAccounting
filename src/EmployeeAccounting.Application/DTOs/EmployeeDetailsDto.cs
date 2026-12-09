namespace EmployeeAccounting.Application.DTOs;

public sealed class EmployeeDetailsDto
{
    public int Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string Patronymic { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public int LocalityId { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public int? PositionId { get; set; }

    public int? DepartmentId { get; set; }

    public decimal Salary { get; set; }

    public string Note { get; set; } = string.Empty;

    public byte[]? Photo { get; set; }
}
