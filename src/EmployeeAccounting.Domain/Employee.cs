namespace EmployeeAccounting.Domain;

public class Employee
{
    public int Id { get; set; }

    public string LastName { get; set; }

    public string FirstName { get; set; }

    public string Patronymic { get; set; }

    public DateTime BirthDate { get; set; }

    public int LocalityId { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }

    public string Address { get; set; }

    public int PositionId { get; set; }

    public int DepartmentId { get; set; }

    public decimal Salary { get; set; }

    public string Note { get; set; }

    public byte[]? Photo { get; set; }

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
        Phone = "";
        Email = "";
        Address = "";
        Note = "";
    }
}
