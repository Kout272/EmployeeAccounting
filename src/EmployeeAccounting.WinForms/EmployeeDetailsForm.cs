using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;

namespace EmployeeAccounting.WinForms;

public partial class EmployeeDetailsForm : Form
{
    private readonly IEmployeeService _employeeService;
    private readonly ILookupRepository _lookupRepository;
    private readonly IEmployeeValidator _employeeValidator;
    private readonly int? _employeeId;

    public EmployeeDetailsForm(
        IEmployeeService employeeService,
        ILookupRepository lookupRepository,
        IEmployeeValidator employeeValidator,
        int? employeeId = null)
    {
        ArgumentNullException.ThrowIfNull(employeeService);
        ArgumentNullException.ThrowIfNull(lookupRepository);
        ArgumentNullException.ThrowIfNull(employeeValidator);

        _employeeService = employeeService;
        _lookupRepository = lookupRepository;
        _employeeValidator = employeeValidator;
        _employeeId = employeeId;

        InitializeComponent();
    }
}
