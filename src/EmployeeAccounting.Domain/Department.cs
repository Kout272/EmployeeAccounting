namespace EmployeeAccounting.Domain;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Department()
    {
    }

    public Department(string name)
    {
        Name = name;
    }
}
