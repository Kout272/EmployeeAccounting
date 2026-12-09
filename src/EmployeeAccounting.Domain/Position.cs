namespace EmployeeAccounting.Domain;

public class Position
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Position()
    {
    }

    public Position(string name)
    {
        Name = name;
    }
}
