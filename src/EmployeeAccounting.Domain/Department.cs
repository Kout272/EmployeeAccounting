namespace EmployeeAccounting.Domain;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; }

    public Department(string name)
    {
        Name = name;
    }
}
