namespace EmployeeAccounting.WinForms;

partial class EmployeeDetailsForm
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
        toolTip = new ToolTip(components);
        errorProvider = new ErrorProvider(components);
        personalGroupBox = new GroupBox();
        lastNameLabel = new Label();
        lastNameTextBox = new TextBox();
        firstNameLabel = new Label();
        firstNameTextBox = new TextBox();
        patronymicLabel = new Label();
        patronymicTextBox = new TextBox();
        birthDateLabel = new Label();
        birthDatePicker = new DateTimePicker();
        localityLabel = new Label();
        localityComboBox = new ComboBox();
        addLocalityButton = new Button();
        contactsGroupBox = new GroupBox();
        phoneLabel = new Label();
        phoneTextBox = new TextBox();
        emailLabel = new Label();
        emailTextBox = new TextBox();
        addressLabel = new Label();
        addressTextBox = new TextBox();
        workGroupBox = new GroupBox();
        departmentLabel = new Label();
        departmentComboBox = new ComboBox();
        positionLabel = new Label();
        positionComboBox = new ComboBox();
        salaryLabel = new Label();
        salaryNumericUpDown = new NumericUpDown();
        photoGroupBox = new GroupBox();
        photoPictureBox = new PictureBox();
        photoInfoLabel = new Label();
        uploadPhotoButton = new Button();
        clearPhotoButton = new Button();
        noteGroupBox = new GroupBox();
        noteTextBox = new TextBox();
        requiredHintLabel = new Label();
        refreshButton = new Button();
        saveButton = new Button();
        closeButton = new Button();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        personalGroupBox.SuspendLayout();
        contactsGroupBox.SuspendLayout();
        workGroupBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)salaryNumericUpDown).BeginInit();
        photoGroupBox.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).BeginInit();
        noteGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // toolTip
        // 
        toolTip.AutoPopDelay = 5000;
        toolTip.InitialDelay = 300;
        toolTip.ReshowDelay = 150;
        toolTip.ShowAlways = true;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // personalGroupBox
        // 
        personalGroupBox.Controls.Add(addLocalityButton);
        personalGroupBox.Controls.Add(localityComboBox);
        personalGroupBox.Controls.Add(localityLabel);
        personalGroupBox.Controls.Add(birthDatePicker);
        personalGroupBox.Controls.Add(birthDateLabel);
        personalGroupBox.Controls.Add(patronymicTextBox);
        personalGroupBox.Controls.Add(patronymicLabel);
        personalGroupBox.Controls.Add(firstNameTextBox);
        personalGroupBox.Controls.Add(firstNameLabel);
        personalGroupBox.Controls.Add(lastNameTextBox);
        personalGroupBox.Controls.Add(lastNameLabel);
        personalGroupBox.Location = new Point(14, 12);
        personalGroupBox.Name = "personalGroupBox";
        personalGroupBox.Size = new Size(520, 214);
        personalGroupBox.TabIndex = 0;
        personalGroupBox.TabStop = false;
        personalGroupBox.Text = "Личные данные";
        // 
        // lastNameLabel
        // 
        lastNameLabel.AutoSize = true;
        lastNameLabel.Location = new Point(14, 27);
        lastNameLabel.Name = "lastNameLabel";
        lastNameLabel.Size = new Size(78, 17);
        lastNameLabel.TabIndex = 0;
        lastNameLabel.Text = "Фамилия *:";
        // 
        // lastNameTextBox
        // 
        lastNameTextBox.Location = new Point(155, 24);
        lastNameTextBox.MaxLength = 100;
        lastNameTextBox.Name = "lastNameTextBox";
        lastNameTextBox.Size = new Size(334, 24);
        lastNameTextBox.TabIndex = 1;
        // 
        // firstNameLabel
        // 
        firstNameLabel.AutoSize = true;
        firstNameLabel.Location = new Point(14, 62);
        firstNameLabel.Name = "firstNameLabel";
        firstNameLabel.Size = new Size(46, 17);
        firstNameLabel.TabIndex = 2;
        firstNameLabel.Text = "Имя *:";
        // 
        // firstNameTextBox
        // 
        firstNameTextBox.Location = new Point(155, 59);
        firstNameTextBox.MaxLength = 100;
        firstNameTextBox.Name = "firstNameTextBox";
        firstNameTextBox.Size = new Size(334, 24);
        firstNameTextBox.TabIndex = 3;
        // 
        // patronymicLabel
        // 
        patronymicLabel.AutoSize = true;
        patronymicLabel.Location = new Point(14, 98);
        patronymicLabel.Name = "patronymicLabel";
        patronymicLabel.Size = new Size(79, 17);
        patronymicLabel.TabIndex = 4;
        patronymicLabel.Text = "Отчество *:";
        // 
        // patronymicTextBox
        // 
        patronymicTextBox.Location = new Point(155, 95);
        patronymicTextBox.MaxLength = 100;
        patronymicTextBox.Name = "patronymicTextBox";
        patronymicTextBox.Size = new Size(334, 24);
        patronymicTextBox.TabIndex = 5;
        // 
        // birthDateLabel
        // 
        birthDateLabel.AutoSize = true;
        birthDateLabel.Location = new Point(14, 134);
        birthDateLabel.Name = "birthDateLabel";
        birthDateLabel.Size = new Size(116, 17);
        birthDateLabel.TabIndex = 6;
        birthDateLabel.Text = "Дата рождения *:";
        // 
        // birthDatePicker
        // 
        birthDatePicker.Checked = false;
        birthDatePicker.Format = DateTimePickerFormat.Short;
        birthDatePicker.Location = new Point(155, 131);
        birthDatePicker.Name = "birthDatePicker";
        birthDatePicker.ShowCheckBox = true;
        birthDatePicker.Size = new Size(334, 24);
        birthDatePicker.TabIndex = 7;
        // 
        // localityLabel
        // 
        localityLabel.AutoSize = true;
        localityLabel.Location = new Point(14, 171);
        localityLabel.Name = "localityLabel";
        localityLabel.Size = new Size(124, 17);
        localityLabel.TabIndex = 8;
        localityLabel.Text = "Место рождения *:";
        // 
        // localityComboBox
        // 
        localityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        localityComboBox.FormattingEnabled = true;
        localityComboBox.Location = new Point(155, 168);
        localityComboBox.Name = "localityComboBox";
        localityComboBox.Size = new Size(302, 24);
        localityComboBox.TabIndex = 9;
        // 
        // addLocalityButton
        // 
        addLocalityButton.Location = new Point(463, 168);
        addLocalityButton.Name = "addLocalityButton";
        addLocalityButton.Size = new Size(26, 24);
        addLocalityButton.TabIndex = 10;
        addLocalityButton.Text = "+";
        addLocalityButton.UseVisualStyleBackColor = true;
        addLocalityButton.Click += addLocalityButton_Click;
        // 
        // contactsGroupBox
        // 
        contactsGroupBox.Controls.Add(addressTextBox);
        contactsGroupBox.Controls.Add(addressLabel);
        contactsGroupBox.Controls.Add(emailTextBox);
        contactsGroupBox.Controls.Add(emailLabel);
        contactsGroupBox.Controls.Add(phoneTextBox);
        contactsGroupBox.Controls.Add(phoneLabel);
        contactsGroupBox.Location = new Point(14, 234);
        contactsGroupBox.Name = "contactsGroupBox";
        contactsGroupBox.Size = new Size(520, 146);
        contactsGroupBox.TabIndex = 1;
        contactsGroupBox.TabStop = false;
        contactsGroupBox.Text = "Контактные данные";
        // 
        // phoneLabel
        // 
        phoneLabel.AutoSize = true;
        phoneLabel.Location = new Point(14, 28);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new Size(65, 17);
        phoneLabel.TabIndex = 0;
        phoneLabel.Text = "Телефон:";
        // 
        // phoneTextBox
        // 
        phoneTextBox.Location = new Point(155, 25);
        phoneTextBox.MaxLength = 30;
        phoneTextBox.Name = "phoneTextBox";
        phoneTextBox.PlaceholderText = "+375 (29) 123-45-67 или 8 (029) 123-45-67";
        phoneTextBox.Size = new Size(334, 24);
        phoneTextBox.TabIndex = 1;
        // 
        // emailLabel
        // 
        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(14, 63);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(44, 17);
        emailLabel.TabIndex = 2;
        emailLabel.Text = "Email:";
        // 
        // emailTextBox
        // 
        emailTextBox.Location = new Point(155, 60);
        emailTextBox.MaxLength = 150;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.PlaceholderText = "ivanov@example.by";
        emailTextBox.Size = new Size(334, 24);
        emailTextBox.TabIndex = 3;
        // 
        // addressLabel
        // 
        addressLabel.AutoSize = true;
        addressLabel.Location = new Point(14, 99);
        addressLabel.Name = "addressLabel";
        addressLabel.Size = new Size(125, 17);
        addressLabel.TabIndex = 4;
        addressLabel.Text = "Адрес проживания:";
        // 
        // addressTextBox
        // 
        addressTextBox.Location = new Point(155, 96);
        addressTextBox.MaxLength = 300;
        addressTextBox.Name = "addressTextBox";
        addressTextBox.PlaceholderText = "г. Минск, ул. ...";
        addressTextBox.Size = new Size(334, 24);
        addressTextBox.TabIndex = 5;
        // 
        // workGroupBox
        // 
        workGroupBox.Controls.Add(salaryNumericUpDown);
        workGroupBox.Controls.Add(salaryLabel);
        workGroupBox.Controls.Add(positionComboBox);
        workGroupBox.Controls.Add(positionLabel);
        workGroupBox.Controls.Add(departmentComboBox);
        workGroupBox.Controls.Add(departmentLabel);
        workGroupBox.Location = new Point(14, 388);
        workGroupBox.Name = "workGroupBox";
        workGroupBox.Size = new Size(520, 152);
        workGroupBox.TabIndex = 2;
        workGroupBox.TabStop = false;
        workGroupBox.Text = "Работа и должность";
        // 
        // departmentLabel
        // 
        departmentLabel.AutoSize = true;
        departmentLabel.Location = new Point(14, 30);
        departmentLabel.Name = "departmentLabel";
        departmentLabel.Size = new Size(109, 17);
        departmentLabel.TabIndex = 0;
        departmentLabel.Text = "Подразделение:";
        // 
        // departmentComboBox
        // 
        departmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        departmentComboBox.FormattingEnabled = true;
        departmentComboBox.Location = new Point(155, 27);
        departmentComboBox.Name = "departmentComboBox";
        departmentComboBox.Size = new Size(334, 24);
        departmentComboBox.TabIndex = 1;
        // 
        // positionLabel
        // 
        positionLabel.AutoSize = true;
        positionLabel.Location = new Point(14, 67);
        positionLabel.Name = "positionLabel";
        positionLabel.Size = new Size(78, 17);
        positionLabel.TabIndex = 2;
        positionLabel.Text = "Должность:";
        // 
        // positionComboBox
        // 
        positionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        positionComboBox.FormattingEnabled = true;
        positionComboBox.Location = new Point(155, 64);
        positionComboBox.Name = "positionComboBox";
        positionComboBox.Size = new Size(334, 24);
        positionComboBox.TabIndex = 3;
        // 
        // salaryLabel
        // 
        salaryLabel.AutoSize = true;
        salaryLabel.Location = new Point(14, 105);
        salaryLabel.Name = "salaryLabel";
        salaryLabel.Size = new Size(104, 17);
        salaryLabel.TabIndex = 4;
        salaryLabel.Text = "Зарплата (BYN):";
        // 
        // salaryNumericUpDown
        // 
        salaryNumericUpDown.DecimalPlaces = 2;
        salaryNumericUpDown.Location = new Point(155, 102);
        salaryNumericUpDown.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
        salaryNumericUpDown.Name = "salaryNumericUpDown";
        salaryNumericUpDown.Size = new Size(334, 24);
        salaryNumericUpDown.TabIndex = 5;
        salaryNumericUpDown.ThousandsSeparator = true;
        // 
        // photoGroupBox
        // 
        photoGroupBox.Controls.Add(clearPhotoButton);
        photoGroupBox.Controls.Add(uploadPhotoButton);
        photoGroupBox.Controls.Add(photoInfoLabel);
        photoGroupBox.Controls.Add(photoPictureBox);
        photoGroupBox.Location = new Point(546, 12);
        photoGroupBox.Name = "photoGroupBox";
        photoGroupBox.Size = new Size(300, 368);
        photoGroupBox.TabIndex = 3;
        photoGroupBox.TabStop = false;
        photoGroupBox.Text = "Фотография";
        // 
        // photoPictureBox
        // 
        photoPictureBox.BackColor = Color.FromArgb(245, 247, 250);
        photoPictureBox.BorderStyle = BorderStyle.FixedSingle;
        photoPictureBox.Location = new Point(12, 24);
        photoPictureBox.Name = "photoPictureBox";
        photoPictureBox.Size = new Size(276, 266);
        photoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        photoPictureBox.TabIndex = 0;
        photoPictureBox.TabStop = false;
        // 
        // photoInfoLabel
        // 
        photoInfoLabel.Font = new Font("Segoe UI", 8.5F);
        photoInfoLabel.ForeColor = Color.DimGray;
        photoInfoLabel.Location = new Point(12, 294);
        photoInfoLabel.Name = "photoInfoLabel";
        photoInfoLabel.Size = new Size(276, 22);
        photoInfoLabel.TabIndex = 1;
        photoInfoLabel.Text = "Фото не загружено (макс. 10 МБ)";
        photoInfoLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // uploadPhotoButton
        // 
        uploadPhotoButton.ImageAlign = ContentAlignment.MiddleLeft;
        uploadPhotoButton.Location = new Point(12, 322);
        uploadPhotoButton.Name = "uploadPhotoButton";
        uploadPhotoButton.Padding = new Padding(8, 0, 8, 0);
        uploadPhotoButton.Size = new Size(134, 32);
        uploadPhotoButton.TabIndex = 2;
        uploadPhotoButton.Text = "Загрузить";
        uploadPhotoButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        uploadPhotoButton.UseVisualStyleBackColor = true;
        uploadPhotoButton.Click += uploadPhotoButton_Click;
        // 
        // clearPhotoButton
        // 
        clearPhotoButton.Enabled = false;
        clearPhotoButton.ImageAlign = ContentAlignment.MiddleLeft;
        clearPhotoButton.Location = new Point(154, 322);
        clearPhotoButton.Name = "clearPhotoButton";
        clearPhotoButton.Padding = new Padding(8, 0, 8, 0);
        clearPhotoButton.Size = new Size(134, 32);
        clearPhotoButton.TabIndex = 3;
        clearPhotoButton.Text = "Очистить";
        clearPhotoButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        clearPhotoButton.UseVisualStyleBackColor = true;
        clearPhotoButton.Click += clearPhotoButton_Click;
        // 
        // noteGroupBox
        // 
        noteGroupBox.Controls.Add(noteTextBox);
        noteGroupBox.Location = new Point(546, 388);
        noteGroupBox.Name = "noteGroupBox";
        noteGroupBox.Size = new Size(300, 152);
        noteGroupBox.TabIndex = 4;
        noteGroupBox.TabStop = false;
        noteGroupBox.Text = "Примечание";
        // 
        // noteTextBox
        // 
        noteTextBox.Location = new Point(12, 24);
        noteTextBox.Multiline = true;
        noteTextBox.Name = "noteTextBox";
        noteTextBox.ScrollBars = ScrollBars.Vertical;
        noteTextBox.Size = new Size(276, 114);
        noteTextBox.TabIndex = 0;
        // 
        // requiredHintLabel
        // 
        requiredHintLabel.AutoSize = true;
        requiredHintLabel.ForeColor = Color.DimGray;
        requiredHintLabel.Location = new Point(14, 560);
        requiredHintLabel.Name = "requiredHintLabel";
        requiredHintLabel.Size = new Size(243, 17);
        requiredHintLabel.TabIndex = 5;
        requiredHintLabel.Text = "* - обязательные поля для сохранения";
        // 
        // refreshButton
        // 
        refreshButton.ImageAlign = ContentAlignment.MiddleLeft;
        refreshButton.Location = new Point(422, 552);
        refreshButton.Name = "refreshButton";
        refreshButton.Padding = new Padding(8, 0, 8, 0);
        refreshButton.Size = new Size(156, 34);
        refreshButton.TabIndex = 6;
        refreshButton.Text = "Обновить из БД";
        refreshButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        refreshButton.UseVisualStyleBackColor = true;
        refreshButton.Click += refreshButton_Click;
        // 
        // saveButton
        // 
        saveButton.ImageAlign = ContentAlignment.MiddleLeft;
        saveButton.Location = new Point(588, 552);
        saveButton.Name = "saveButton";
        saveButton.Padding = new Padding(8, 0, 8, 0);
        saveButton.Size = new Size(130, 34);
        saveButton.TabIndex = 7;
        saveButton.Text = "Сохранить";
        saveButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        // 
        // closeButton
        // 
        closeButton.ImageAlign = ContentAlignment.MiddleLeft;
        closeButton.Location = new Point(728, 552);
        closeButton.Name = "closeButton";
        closeButton.Padding = new Padding(8, 0, 8, 0);
        closeButton.Size = new Size(118, 34);
        closeButton.TabIndex = 8;
        closeButton.Text = "Закрыть";
        closeButton.TextImageRelation = TextImageRelation.ImageBeforeText;
        closeButton.UseVisualStyleBackColor = true;
        closeButton.Click += closeButton_Click;
        // 
        // EmployeeDetailsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = closeButton;
        ClientSize = new Size(860, 600);
        Controls.Add(closeButton);
        Controls.Add(saveButton);
        Controls.Add(refreshButton);
        Controls.Add(requiredHintLabel);
        Controls.Add(noteGroupBox);
        Controls.Add(photoGroupBox);
        Controls.Add(workGroupBox);
        Controls.Add(contactsGroupBox);
        Controls.Add(personalGroupBox);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmployeeDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка работника";
        Load += EmployeeDetailsForm_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        personalGroupBox.ResumeLayout(false);
        personalGroupBox.PerformLayout();
        contactsGroupBox.ResumeLayout(false);
        contactsGroupBox.PerformLayout();
        workGroupBox.ResumeLayout(false);
        workGroupBox.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)salaryNumericUpDown).EndInit();
        photoGroupBox.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).EndInit();
        noteGroupBox.ResumeLayout(false);
        noteGroupBox.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolTip toolTip;
    private ErrorProvider errorProvider;
    private GroupBox personalGroupBox;
    private Label lastNameLabel;
    private TextBox lastNameTextBox;
    private Label firstNameLabel;
    private TextBox firstNameTextBox;
    private Label patronymicLabel;
    private TextBox patronymicTextBox;
    private Label birthDateLabel;
    private DateTimePicker birthDatePicker;
    private Label localityLabel;
    private ComboBox localityComboBox;
    private Button addLocalityButton;
    private GroupBox contactsGroupBox;
    private Label phoneLabel;
    private TextBox phoneTextBox;
    private Label emailLabel;
    private TextBox emailTextBox;
    private Label addressLabel;
    private TextBox addressTextBox;
    private GroupBox workGroupBox;
    private Label departmentLabel;
    private ComboBox departmentComboBox;
    private Label positionLabel;
    private ComboBox positionComboBox;
    private Label salaryLabel;
    private NumericUpDown salaryNumericUpDown;
    private GroupBox photoGroupBox;
    private PictureBox photoPictureBox;
    private Label photoInfoLabel;
    private Button uploadPhotoButton;
    private Button clearPhotoButton;
    private GroupBox noteGroupBox;
    private TextBox noteTextBox;
    private Label requiredHintLabel;
    private Button refreshButton;
    private Button saveButton;
    private Button closeButton;
}
