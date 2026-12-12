using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;

namespace EmployeeAccounting.WinForms;

public partial class EmployeeListForm : Form
{
    private readonly IEmployeeService _employeeService;
    private readonly ILookupRepository _lookupRepository;
    private readonly IEmployeeValidator _employeeValidator;

    public EmployeeListForm(
        IEmployeeService employeeService,
        ILookupRepository lookupRepository,
        IEmployeeValidator employeeValidator)
    {
        _employeeService = employeeService;
        _lookupRepository = lookupRepository;
        _employeeValidator = employeeValidator;

        InitializeComponent();
    }

    private void OpenDetailsButton_Click(object? sender, EventArgs e)
    {
        using var detailsForm = new EmployeeDetailsForm(_employeeService, _lookupRepository, _employeeValidator);
        detailsForm.ShowDialog(this);
    }
}