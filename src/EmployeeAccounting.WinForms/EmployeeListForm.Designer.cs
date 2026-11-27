namespace EmployeeAccounting.WinForms;

partial class EmployeeListForm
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
        openDetailsButton = new Button();
        SuspendLayout();
        openDetailsButton.Location = new Point(24, 24);
        openDetailsButton.Name = "openDetailsButton";
        openDetailsButton.Size = new Size(220, 36);
        openDetailsButton.TabIndex = 0;
        openDetailsButton.Text = "Карточка работника";
        openDetailsButton.UseVisualStyleBackColor = true;
        openDetailsButton.Click += OpenDetailsButton_Click;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 520);
        Controls.Add(openDetailsButton);
        Name = "EmployeeListForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список работников организации";
        ResumeLayout(false);
    }

    private Button openDetailsButton;
}
