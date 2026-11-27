namespace EmployeeAccounting.Domain;

public class Locality
{
    public int Id { get; set; }

    public string Name { get; set; }

    public Locality(string name)
    {
        Name = name;
    }
}
