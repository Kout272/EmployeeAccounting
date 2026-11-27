namespace EmployeeAccounting.WinForms;

partial class EmployeeDetailsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 640);
        Name = "EmployeeDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка работника";
    }
}
