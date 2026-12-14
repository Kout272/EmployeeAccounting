using EmployeeAccounting.Application.DTOs;

namespace EmployeeAccounting.Application.Interfaces;

public interface ILookupRepository
{
    Task<List<LookupItemDto>> GetDepartmentsAsync();
    Task<List<LookupItemDto>> GetPositionsAsync();
    Task<List<LookupItemDto>> GetLocalitiesAsync();
    Task<LookupItemDto> EnsureLocalityAsync(string name);
}
