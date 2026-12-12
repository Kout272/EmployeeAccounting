namespace EmployeeAccounting.Application.DTOs;

public sealed class EmployeeSearchFilter
{
    public string? FullName { get; set; }

    public DateTime? BirthDateFrom { get; set; }

    public DateTime? BirthDateTo { get; set; }

    public int? DepartmentId { get; set; }

    public bool HasAnyCriteria =>
        !string.IsNullOrWhiteSpace(FullName) ||
        BirthDateFrom.HasValue ||
        BirthDateTo.HasValue ||
        DepartmentId is > 0;
}
