namespace EmployeeAccounting.Domain;

public class Locality
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Locality()
    {
    }

    public Locality(string name)
    {
        Name = name;
    }
}
