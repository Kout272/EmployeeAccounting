namespace EmployeeAccounting.Application.DTOs;

public class LookupItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public LookupItemDto()
    {
    }

    public LookupItemDto(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
