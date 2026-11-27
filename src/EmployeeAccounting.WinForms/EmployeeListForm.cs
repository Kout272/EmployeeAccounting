namespace EmployeeAccounting.WinForms;

public partial class EmployeeListForm : Form
{
    public EmployeeListForm()
    {
        InitializeComponent();
    }

    private void OpenDetailsButton_Click(object? sender, EventArgs e)
    {
        using EmployeeDetailsForm detailsForm = new EmployeeDetailsForm();
        detailsForm.ShowDialog(this);
    }
}
