namespace EmployeeAccounting.WinForms;

partial class EmployeeListForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        toolTip = new ToolTip(components);
        topContainer = new Panel();
        searchGroupBox = new GroupBox();
        searchTableLayout = new TableLayoutPanel();
        fullNameLabel = new Label();
        fullNameTextBox = new TextBox();
        departmentLabel = new Label();
        departmentComboBox = new ComboBox();
        birthDateFromLabel = new Label();
        birthDateFromPicker = new DateTimePicker();
        birthDateToLabel = new Label();
        birthDateToPicker = new DateTimePicker();
        searchButton = new Button();
        resetFilterButton = new Button();
        actionsGroupBox = new GroupBox();
        createButton = new Button();
        openButton = new Button();
        deleteButton = new Button();
        refreshButton = new Button();
        gridContainer = new Panel();
        listGroupBox = new GroupBox();
        employeesGrid = new DataGridView();
        FullNameColumn = new DataGridViewTextBoxColumn();
        BirthDateColumn = new DataGridViewTextBoxColumn();
        LocalityNameColumn = new DataGridViewTextBoxColumn();
        DepartmentNameColumn = new DataGridViewTextBoxColumn();
        PositionNameColumn = new DataGridViewTextBoxColumn();
        PhoneColumn = new DataGridViewTextBoxColumn();
        EmailColumn = new DataGridViewTextBoxColumn();
        SalaryColumn = new DataGridViewTextBoxColumn();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        topContainer.SuspendLayout();
        searchGroupBox.SuspendLayout();
        searchTableLayout.SuspendLayout();
        actionsGroupBox.SuspendLayout();
        gridContainer.SuspendLayout();
        listGroupBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)employeesGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // toolTip
        // 
        toolTip.AutoPopDelay = 5000;
        toolTip.InitialDelay = 300;
        toolTip.ReshowDelay = 150;
        toolTip.ShowAlways = true;
        // 
        // topContainer
        // 
        topContainer.Controls.Add(searchGroupBox);
        topContainer.Controls.Add(actionsGroupBox);
        topContainer.Dock = DockStyle.Top;
        topContainer.Location = new Point(0, 0);
        topContainer.Name = "topContainer";
        topContainer.Padding = new Padding(12, 8, 12, 4);
        topContainer.Size = new Size(1120, 140);
        topContainer.TabIndex = 0;
        // 
        // actionsGroupBox
        // 
        actionsGroupBox.Controls.Add(refreshButton);
        actionsGroupBox.Controls.Add(deleteButton);
        actionsGroupBox.Controls.Add(openButton);
        actionsGroupBox.Controls.Add(createButton);
        actionsGroupBox.Dock = DockStyle.Top;
        actionsGroupBox.Location = new Point(12, 8);
        actionsGroupBox.Name = "actionsGroupBox";
        actionsGroupBox.Size = new Size(1096, 60);
        actionsGroupBox.TabIndex = 0;
        actionsGroupBox.TabStop = false;
        actionsGroupBox.Text = "Действия";
        // 
        // createButton
        // 
        createButton.ImageAlign = ContentAlignment.MiddleLeft;
        createButton.Location = new Point(12, 21);
        createButton.Name = "createButton";
        createButton.Padding = new Padding(8, 0, 8, 0);
        createButton.Size = new Size(124, 30);
        createButton.TabIndex = 0;
        createButton.Text = "Создать";
        createButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        createButton.UseVisualStyleBackColor = true;
        createButton.Click += createButton_Click;
        // 
        // openButton
        // 
        openButton.Enabled = false;
        openButton.ImageAlign = ContentAlignment.MiddleLeft;
        openButton.Location = new Point(146, 21);
        openButton.Name = "openButton";
        openButton.Padding = new Padding(8, 0, 8, 0);
        openButton.Size = new Size(124, 30);
        openButton.TabIndex = 1;
        openButton.Text = "Открыть";
        openButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        openButton.UseVisualStyleBackColor = true;
        openButton.Click += openButton_Click;
        // 
        // deleteButton
        // 
        deleteButton.Enabled = false;
        deleteButton.ImageAlign = ContentAlignment.MiddleLeft;
        deleteButton.Location = new Point(280, 21);
        deleteButton.Name = "deleteButton";
        deleteButton.Padding = new Padding(8, 0, 8, 0);
        deleteButton.Size = new Size(124, 30);
        deleteButton.TabIndex = 2;
        deleteButton.Text = "Удалить";
        deleteButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += deleteButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.ImageAlign = ContentAlignment.MiddleLeft;
        refreshButton.Location = new Point(414, 21);
        refreshButton.Name = "refreshButton";
        refreshButton.Padding = new Padding(8, 0, 8, 0);
        refreshButton.Size = new Size(126, 30);
        refreshButton.TabIndex = 3;
        refreshButton.Text = "Обновить";
        refreshButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        refreshButton.UseVisualStyleBackColor = true;
        refreshButton.Click += refreshButton_Click;
        // 
        // searchGroupBox
        // 
        searchGroupBox.Controls.Add(searchTableLayout);
        searchGroupBox.Dock = DockStyle.Bottom;
        searchGroupBox.Location = new Point(12, 74);
        searchGroupBox.Name = "searchGroupBox";
        searchGroupBox.Padding = new Padding(10, 4, 10, 6);
        searchGroupBox.Size = new Size(1096, 62);
        searchGroupBox.TabIndex = 1;
        searchGroupBox.TabStop = false;
        searchGroupBox.Text = "Поиск и фильтрация";
        // 
        // searchTableLayout
        // 
        searchTableLayout.ColumnCount = 10;
        searchTableLayout.ColumnStyles.Add(new ColumnStyle());
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        searchTableLayout.ColumnStyles.Add(new ColumnStyle());
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        searchTableLayout.ColumnStyles.Add(new ColumnStyle());
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        searchTableLayout.ColumnStyles.Add(new ColumnStyle());
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        searchTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        searchTableLayout.Controls.Add(fullNameLabel, 0, 0);
        searchTableLayout.Controls.Add(fullNameTextBox, 1, 0);
        searchTableLayout.Controls.Add(departmentLabel, 2, 0);
        searchTableLayout.Controls.Add(departmentComboBox, 3, 0);
        searchTableLayout.Controls.Add(birthDateFromLabel, 4, 0);
        searchTableLayout.Controls.Add(birthDateFromPicker, 5, 0);
        searchTableLayout.Controls.Add(birthDateToLabel, 6, 0);
        searchTableLayout.Controls.Add(birthDateToPicker, 7, 0);
        searchTableLayout.Controls.Add(searchButton, 8, 0);
        searchTableLayout.Controls.Add(resetFilterButton, 9, 0);
        searchTableLayout.Dock = DockStyle.Fill;
        searchTableLayout.Location = new Point(10, 21);
        searchTableLayout.Name = "searchTableLayout";
        searchTableLayout.RowCount = 1;
        searchTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        searchTableLayout.Size = new Size(1076, 35);
        searchTableLayout.TabIndex = 0;
        // 
        // fullNameLabel
        // 
        fullNameLabel.AutoSize = true;
        fullNameLabel.Dock = DockStyle.Fill;
        fullNameLabel.Location = new Point(0, 0);
        fullNameLabel.Margin = new Padding(0, 0, 4, 0);
        fullNameLabel.Name = "fullNameLabel";
        fullNameLabel.Size = new Size(40, 35);
        fullNameLabel.TabIndex = 0;
        fullNameLabel.Text = "ФИО:";
        fullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // fullNameTextBox
        // 
        fullNameTextBox.Dock = DockStyle.Fill;
        fullNameTextBox.Location = new Point(44, 4);
        fullNameTextBox.Margin = new Padding(0, 4, 10, 4);
        fullNameTextBox.Name = "fullNameTextBox";
        fullNameTextBox.PlaceholderText = "Поиск по ФИО...";
        fullNameTextBox.Size = new Size(256, 24);
        fullNameTextBox.TabIndex = 1;
        fullNameTextBox.KeyDown += fullNameTextBox_KeyDown;
        // 
        // departmentLabel
        // 
        departmentLabel.AutoSize = true;
        departmentLabel.Dock = DockStyle.Fill;
        departmentLabel.Location = new Point(310, 0);
        departmentLabel.Margin = new Padding(0, 0, 4, 0);
        departmentLabel.Name = "departmentLabel";
        departmentLabel.Size = new Size(47, 35);
        departmentLabel.TabIndex = 2;
        departmentLabel.Text = "Отдел:";
        departmentLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // departmentComboBox
        // 
        departmentComboBox.Dock = DockStyle.Fill;
        departmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        departmentComboBox.FormattingEnabled = true;
        departmentComboBox.Location = new Point(361, 4);
        departmentComboBox.Margin = new Padding(0, 4, 10, 4);
        departmentComboBox.Name = "departmentComboBox";
        departmentComboBox.Size = new Size(208, 24);
        departmentComboBox.TabIndex = 3;
        // 
        // birthDateFromLabel
        // 
        birthDateFromLabel.AutoSize = true;
        birthDateFromLabel.Dock = DockStyle.Fill;
        birthDateFromLabel.Location = new Point(579, 0);
        birthDateFromLabel.Margin = new Padding(0, 0, 4, 0);
        birthDateFromLabel.Name = "birthDateFromLabel";
        birthDateFromLabel.Size = new Size(44, 35);
        birthDateFromLabel.TabIndex = 4;
        birthDateFromLabel.Text = "Д.р. с:";
        birthDateFromLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // birthDateFromPicker
        // 
        birthDateFromPicker.Checked = false;
        birthDateFromPicker.Dock = DockStyle.Fill;
        birthDateFromPicker.Format = DateTimePickerFormat.Short;
        birthDateFromPicker.Location = new Point(627, 4);
        birthDateFromPicker.Margin = new Padding(0, 4, 8, 4);
        birthDateFromPicker.Name = "birthDateFromPicker";
        birthDateFromPicker.ShowCheckBox = true;
        birthDateFromPicker.Size = new Size(110, 24);
        birthDateFromPicker.TabIndex = 5;
        // 
        // birthDateToLabel
        // 
        birthDateToLabel.AutoSize = true;
        birthDateToLabel.Dock = DockStyle.Fill;
        birthDateToLabel.Location = new Point(745, 0);
        birthDateToLabel.Margin = new Padding(0, 0, 4, 0);
        birthDateToLabel.Name = "birthDateToLabel";
        birthDateToLabel.Size = new Size(24, 35);
        birthDateToLabel.TabIndex = 6;
        birthDateToLabel.Text = "по:";
        birthDateToLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // birthDateToPicker
        // 
        birthDateToPicker.Checked = false;
        birthDateToPicker.Dock = DockStyle.Fill;
        birthDateToPicker.Format = DateTimePickerFormat.Short;
        birthDateToPicker.Location = new Point(773, 4);
        birthDateToPicker.Margin = new Padding(0, 4, 10, 4);
        birthDateToPicker.Name = "birthDateToPicker";
        birthDateToPicker.ShowCheckBox = true;
        birthDateToPicker.Size = new Size(108, 24);
        birthDateToPicker.TabIndex = 7;
        // 
        // searchButton
        // 
        searchButton.Dock = DockStyle.Fill;
        searchButton.ImageAlign = ContentAlignment.MiddleLeft;
        searchButton.Location = new Point(891, 2);
        searchButton.Margin = new Padding(0, 2, 6, 2);
        searchButton.Name = "searchButton";
        searchButton.Padding = new Padding(6, 0, 4, 0);
        searchButton.Size = new Size(92, 31);
        searchButton.TabIndex = 8;
        searchButton.Text = "Найти";
        searchButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        searchButton.UseVisualStyleBackColor = true;
        searchButton.Click += searchButton_Click;
        // 
        // resetFilterButton
        // 
        resetFilterButton.Dock = DockStyle.Fill;
        resetFilterButton.ImageAlign = ContentAlignment.MiddleLeft;
        resetFilterButton.Location = new Point(989, 2);
        resetFilterButton.Margin = new Padding(0, 2, 0, 2);
        resetFilterButton.Name = "resetFilterButton";
        resetFilterButton.Padding = new Padding(6, 0, 4, 0);
        resetFilterButton.Size = new Size(87, 31);
        resetFilterButton.TabIndex = 9;
        resetFilterButton.Text = "Сбросить";
        resetFilterButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        resetFilterButton.UseVisualStyleBackColor = true;
        resetFilterButton.Click += resetFilterButton_Click;
        // 
        // gridContainer
        // 
        gridContainer.Controls.Add(listGroupBox);
        gridContainer.Dock = DockStyle.Fill;
        gridContainer.Location = new Point(0, 140);
        gridContainer.Name = "gridContainer";
        gridContainer.Padding = new Padding(12, 4, 12, 8);
        gridContainer.Size = new Size(1120, 518);
        gridContainer.TabIndex = 1;
        // 
        // listGroupBox
        // 
        listGroupBox.Controls.Add(employeesGrid);
        listGroupBox.Dock = DockStyle.Fill;
        listGroupBox.Location = new Point(12, 4);
        listGroupBox.Name = "listGroupBox";
        listGroupBox.Padding = new Padding(10, 8, 10, 10);
        listGroupBox.Size = new Size(1096, 506);
        listGroupBox.TabIndex = 0;
        listGroupBox.TabStop = false;
        listGroupBox.Text = "Работники организации";
        // 
        // employeesGrid
        // 
        employeesGrid.AllowUserToAddRows = false;
        employeesGrid.AllowUserToDeleteRows = false;
        employeesGrid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 249, 252);
        employeesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        employeesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        employeesGrid.BackgroundColor = SystemColors.Window;
        employeesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        employeesGrid.Columns.AddRange(new DataGridViewColumn[] { FullNameColumn, BirthDateColumn, LocalityNameColumn, DepartmentNameColumn, PositionNameColumn, PhoneColumn, EmailColumn, SalaryColumn });
        employeesGrid.Dock = DockStyle.Fill;
        employeesGrid.EditMode = DataGridViewEditMode.EditProgrammatically;
        employeesGrid.Location = new Point(10, 25);
        employeesGrid.MultiSelect = false;
        employeesGrid.Name = "employeesGrid";
        employeesGrid.ReadOnly = true;
        employeesGrid.RowHeadersVisible = false;
        employeesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        employeesGrid.Size = new Size(1076, 471);
        employeesGrid.TabIndex = 0;
        employeesGrid.CellDoubleClick += employeesGrid_CellDoubleClick;
        employeesGrid.SelectionChanged += employeesGrid_SelectionChanged;
        // 
        // FullNameColumn
        // 
        FullNameColumn.DataPropertyName = "FullName";
        FullNameColumn.FillWeight = 24F;
        FullNameColumn.HeaderText = "ФИО";
        FullNameColumn.Name = "FullNameColumn";
        FullNameColumn.ReadOnly = true;
        // 
        // BirthDateColumn
        // 
        BirthDateColumn.DataPropertyName = "BirthDate";
        dataGridViewCellStyle2.Format = "dd.MM.yyyy";
        BirthDateColumn.DefaultCellStyle = dataGridViewCellStyle2;
        BirthDateColumn.FillWeight = 11F;
        BirthDateColumn.HeaderText = "Дата рождения";
        BirthDateColumn.Name = "BirthDateColumn";
        BirthDateColumn.ReadOnly = true;
        // 
        // LocalityNameColumn
        // 
        LocalityNameColumn.DataPropertyName = "LocalityName";
        LocalityNameColumn.FillWeight = 13F;
        LocalityNameColumn.HeaderText = "Место рождения";
        LocalityNameColumn.Name = "LocalityNameColumn";
        LocalityNameColumn.ReadOnly = true;
        // 
        // DepartmentNameColumn
        // 
        DepartmentNameColumn.DataPropertyName = "DepartmentName";
        DepartmentNameColumn.FillWeight = 16F;
        DepartmentNameColumn.HeaderText = "Подразделение";
        DepartmentNameColumn.Name = "DepartmentNameColumn";
        DepartmentNameColumn.ReadOnly = true;
        // 
        // PositionNameColumn
        // 
        PositionNameColumn.DataPropertyName = "PositionName";
        PositionNameColumn.FillWeight = 16F;
        PositionNameColumn.HeaderText = "Должность";
        PositionNameColumn.Name = "PositionNameColumn";
        PositionNameColumn.ReadOnly = true;
        // 
        // PhoneColumn
        // 
        PhoneColumn.DataPropertyName = "Phone";
        PhoneColumn.FillWeight = 12F;
        PhoneColumn.HeaderText = "Телефон";
        PhoneColumn.Name = "PhoneColumn";
        PhoneColumn.ReadOnly = true;
        // 
        // EmailColumn
        // 
        EmailColumn.DataPropertyName = "Email";
        EmailColumn.FillWeight = 14F;
        EmailColumn.HeaderText = "Email";
        EmailColumn.Name = "EmailColumn";
        EmailColumn.ReadOnly = true;
        // 
        // SalaryColumn
        // 
        SalaryColumn.DataPropertyName = "Salary";
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Format = "#,##0.00 'BYN'";
        SalaryColumn.DefaultCellStyle = dataGridViewCellStyle3;
        SalaryColumn.FillWeight = 13F;
        SalaryColumn.HeaderText = "Зарплата (BYN)";
        SalaryColumn.Name = "SalaryColumn";
        SalaryColumn.ReadOnly = true;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 658);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1120, 22);
        statusStrip.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(109, 17);
        statusLabel.Text = "Загрузка данных...";
        // 
        // EmployeeListForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 680);
        Controls.Add(gridContainer);
        Controls.Add(topContainer);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(940, 560);
        Name = "EmployeeListForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список работников организации";
        Load += EmployeeListForm_Load;
        topContainer.ResumeLayout(false);
        searchGroupBox.ResumeLayout(false);
        searchTableLayout.ResumeLayout(false);
        searchTableLayout.PerformLayout();
        actionsGroupBox.ResumeLayout(false);
        gridContainer.ResumeLayout(false);
        listGroupBox.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)employeesGrid).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolTip toolTip;
    private Panel topContainer;
    private GroupBox searchGroupBox;
    private TableLayoutPanel searchTableLayout;
    private Label fullNameLabel;
    private TextBox fullNameTextBox;
    private Label departmentLabel;
    private ComboBox departmentComboBox;
    private Label birthDateFromLabel;
    private DateTimePicker birthDateFromPicker;
    private Label birthDateToLabel;
    private DateTimePicker birthDateToPicker;
    private Button searchButton;
    private Button resetFilterButton;
    private GroupBox actionsGroupBox;
    private Button createButton;
    private Button openButton;
    private Button deleteButton;
    private Button refreshButton;
    private Panel gridContainer;
    private GroupBox listGroupBox;
    private DataGridView employeesGrid;
    private DataGridViewTextBoxColumn FullNameColumn;
    private DataGridViewTextBoxColumn BirthDateColumn;
    private DataGridViewTextBoxColumn LocalityNameColumn;
    private DataGridViewTextBoxColumn DepartmentNameColumn;
    private DataGridViewTextBoxColumn PositionNameColumn;
    private DataGridViewTextBoxColumn PhoneColumn;
    private DataGridViewTextBoxColumn EmailColumn;
    private DataGridViewTextBoxColumn SalaryColumn;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
}
