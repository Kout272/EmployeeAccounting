namespace EmployeeAccounting.Domain;

public class Employee
{
    public int Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string Patronymic { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    public int LocalityId { get; set; }
    public Locality? Locality { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public int? PositionId { get; set; }
    public Position? Position { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public decimal Salary { get; set; }

    public string Note { get; set; } = string.Empty;

    public byte[]? Photo { get; set; }

    public Employee()
    {
    }

    public Employee(
        string lastName,
        string firstName,
        string patronymic,
        DateTime birthDate,
        int localityId)
    {
        LastName = lastName;
        FirstName = firstName;
        Patronymic = patronymic;
        BirthDate = birthDate;
        LocalityId = localityId;
    }

    public string GetFullName() => $"{LastName} {FirstName} {Patronymic}".Trim();
}
