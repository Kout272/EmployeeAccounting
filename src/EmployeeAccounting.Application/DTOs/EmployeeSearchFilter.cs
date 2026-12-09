namespace EmployeeAccounting.Application.DTOs;

public class EmployeeSearchFilter
{
    public string? FullName { get; set; }
    public DateTime? BirthDateFrom { get; set; }
    public DateTime? BirthDateTo { get; set; }
    public int? DepartmentId { get; set; }
}