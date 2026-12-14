using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;

namespace EmployeeAccounting.WinForms;

public partial class EmployeeDetailsForm : Form
{
    private readonly IEmployeeService _employeeService;
    private readonly ILookupRepository _lookupRepository;
    private readonly IEmployeeValidator _employeeValidator;
    private readonly int? _employeeId;

    private byte[]? _photoBytes;
    private bool _isBusy;

    public EmployeeDetailsForm(
        IEmployeeService employeeService,
        ILookupRepository lookupRepository,
        IEmployeeValidator employeeValidator,
        int? employeeId = null)
    {
        _employeeService = employeeService;
        _lookupRepository = lookupRepository;
        _employeeValidator = employeeValidator;
        _employeeId = employeeId;

        InitializeComponent();

        // Ограничиваем календарь допустимым возрастом работника (16-90 лет)
        birthDatePicker.MinDate = DateTime.Today.AddYears(-EmployeeValidator.MaxEmployeeAge);
        birthDatePicker.MaxDate = DateTime.Today.AddYears(-EmployeeValidator.MinEmployeeAge);

        SetupIconsAndToolTips();

        // Кнопка обновления из БД нужна только при редактировании существующей записи
        Text = _employeeId.HasValue ? "Карточка работника" : "Новый работник";
        refreshButton.Visible = _employeeId.HasValue;
    }

    private void SetupIconsAndToolTips()
    {
        uploadPhotoButton.Image = IconLoader.Load("upload.png");
        clearPhotoButton.Image = IconLoader.Load("delete.png");
        refreshButton.Image = IconLoader.Load("refresh.png");
        saveButton.Image = IconLoader.Load("save.png");
        closeButton.Image = IconLoader.Load("close.png");

        toolTip.SetToolTip(addLocalityButton, "Добавить новый населенный пункт в справочник БД");
        toolTip.SetToolTip(phoneTextBox, "Поддерживаются номера РБ: +375 (29/33/44/25/17/...) и 8 (029/033/044/025/017/...)");
        toolTip.SetToolTip(uploadPhotoButton, "Выбрать фотографию работника с диска (до 10 МБ)");
        toolTip.SetToolTip(clearPhotoButton, "Удалить загруженную фотографию");
        toolTip.SetToolTip(refreshButton, "Заново загрузить актуальные данные работника из базы данных");
        toolTip.SetToolTip(saveButton, "Проверить заполненные данные и сохранить изменения в базу данных");
        toolTip.SetToolTip(closeButton, "Закрыть карточку без сохранения изменений");
        toolTip.SetToolTip(birthDatePicker, "Отметьте флажок и выберите дату рождения работника");
    }

    private async void EmployeeDetailsForm_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    // Подгружаем справочники и, если редактируем, данные самого работника из БД
    private async Task LoadDataAsync()
    {
        if (_isBusy)
            return;

        SetBusyState(true);
        errorProvider.Clear();

        try
        {
            await LoadLookupsAsync();

            if (_employeeId.HasValue)
            {
                var employee = await _employeeService.GetByIdAsync(_employeeId.Value);
                if (employee == null)
                {
                    MessageBox.Show(
                        "Запись о работнике не найдена в базе данных. Возможно, она была удалена.",
                        "Запись не найдена",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                FillForm(employee);
            }
            else
            {
                ClearFormForNewEmployee();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки данных карточки:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    // Загружаем списки городов, отделов и должностей для выпадающих списков
    private async Task LoadLookupsAsync()
    {
        var localitiesList = await _lookupRepository.GetLocalitiesAsync();
        var departmentsList = await _lookupRepository.GetDepartmentsAsync();
        var positionsList = await _lookupRepository.GetPositionsAsync();

        var localities = new List<LookupItemDto> { new LookupItemDto(0, "- Выберите населенный пункт -") };
        localities.AddRange(localitiesList);

        var departments = new List<LookupItemDto> { new LookupItemDto(0, "- Не назначено -") };
        departments.AddRange(departmentsList);

        var positions = new List<LookupItemDto> { new LookupItemDto(0, "- Не назначена -") };
        positions.AddRange(positionsList);

        BindComboBox(localityComboBox, localities);
        BindComboBox(departmentComboBox, departments);
        BindComboBox(positionComboBox, positions);
    }

    private static void BindComboBox(ComboBox comboBox, List<LookupItemDto> items)
    {
        comboBox.DisplayMember = "Name";
        comboBox.ValueMember = "Id";
        comboBox.DataSource = items;
        if (items.Count > 0)
            comboBox.SelectedIndex = 0;
    }

    // Очищаем поля для создания нового работника (дата рождения не отмечена)
    private void ClearFormForNewEmployee()
    {
        lastNameTextBox.Clear();
        firstNameTextBox.Clear();
        patronymicTextBox.Clear();
        birthDatePicker.Value = DateTime.Today.AddYears(-25);
        birthDatePicker.Checked = false;
        SelectById(localityComboBox, 0);

        phoneTextBox.Clear();
        emailTextBox.Clear();
        addressTextBox.Clear();

        SelectById(departmentComboBox, 0);
        SelectById(positionComboBox, 0);
        salaryNumericUpDown.Value = 0M;
        noteTextBox.Clear();

        SetPhoto(null);
    }

    // Заполняем все поля формы значениями из DTO, полученного из БД
    private void FillForm(EmployeeDetailsDto dto)
    {
        lastNameTextBox.Text = dto.LastName;
        firstNameTextBox.Text = dto.FirstName;
        patronymicTextBox.Text = dto.Patronymic;

        var birthDate = dto.BirthDate.Date;
        if (birthDate < birthDatePicker.MinDate) birthDate = birthDatePicker.MinDate;
        if (birthDate > birthDatePicker.MaxDate) birthDate = birthDatePicker.MaxDate;
        birthDatePicker.Value = birthDate;
        birthDatePicker.Checked = true;

        SelectById(localityComboBox, dto.LocalityId);
        phoneTextBox.Text = dto.Phone;
        emailTextBox.Text = dto.Email;
        addressTextBox.Text = dto.Address;

        SelectById(departmentComboBox, dto.DepartmentId ?? 0);
        SelectById(positionComboBox, dto.PositionId ?? 0);

        var salary = dto.Salary;
        if (salary < salaryNumericUpDown.Minimum) salary = salaryNumericUpDown.Minimum;
        if (salary > salaryNumericUpDown.Maximum) salary = salaryNumericUpDown.Maximum;
        salaryNumericUpDown.Value = salary;

        noteTextBox.Text = dto.Note;
        SetPhoto(dto.Photo);
    }

    private static void SelectById(ComboBox comboBox, int id)
    {
        var items = comboBox.DataSource as List<LookupItemDto>;
        if (items == null)
            return;

        var index = items.FindIndex(x => x.Id == id);
        comboBox.SelectedIndex = index >= 0 ? index : 0;
    }

    private static int GetSelectedId(ComboBox comboBox)
    {
        var item = comboBox.SelectedItem as LookupItemDto;
        return item != null ? item.Id : 0;
    }

    // Собираем текущие значения всех контролов в DTO для валидации и сохранения
    private EmployeeDetailsDto ReadDtoFromForm()
    {
        var departmentId = GetSelectedId(departmentComboBox);
        var positionId = GetSelectedId(positionComboBox);

        return new EmployeeDetailsDto
        {
            Id = _employeeId ?? 0,
            LastName = lastNameTextBox.Text,
            FirstName = firstNameTextBox.Text,
            Patronymic = patronymicTextBox.Text,
            BirthDate = birthDatePicker.Checked ? birthDatePicker.Value.Date : default,
            LocalityId = GetSelectedId(localityComboBox),
            Phone = phoneTextBox.Text,
            Email = emailTextBox.Text,
            Address = addressTextBox.Text,
            DepartmentId = departmentId > 0 ? departmentId : null,
            PositionId = positionId > 0 ? positionId : null,
            Salary = salaryNumericUpDown.Value,
            Note = noteTextBox.Text,
            Photo = _photoBytes
        };
    }

    // Проверяем заполненные поля через валидатор и подсвечиваем ошибки в ErrorProvider
    private bool ValidateForm(EmployeeDetailsDto dto)
    {
        errorProvider.Clear();

        var result = _employeeValidator.Validate(dto);
        if (result.IsValid)
            return true;

        foreach (var error in result.Errors)
        {
            var control = GetControlByFieldName(error.Field);
            if (control != null)
                errorProvider.SetError(control, error.Message);
        }

        var message = "Пожалуйста, исправьте ошибки заполнения:\n\n- " +
            string.Join("\n- ", result.Errors.Select(e => e.Message));

        MessageBox.Show(message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private Control? GetControlByFieldName(string fieldName)
    {
        switch (fieldName)
        {
            case "LastName": return lastNameTextBox;
            case "FirstName": return firstNameTextBox;
            case "Patronymic": return patronymicTextBox;
            case "BirthDate": return birthDatePicker;
            case "LocalityId": return addLocalityButton;
            case "Phone": return phoneTextBox;
            case "Email": return emailTextBox;
            case "Address": return addressTextBox;
            case "Salary": return salaryNumericUpDown;
            case "Photo": return photoPictureBox;
            default: return null;
        }
    }

    // Освобождаем старое изображение и отображаем новое фото в PictureBox
    private void SetPhoto(byte[]? photoBytes)
    {
        if (photoPictureBox.Image != null)
        {
            var oldImage = photoPictureBox.Image;
            photoPictureBox.Image = null;
            oldImage.Dispose();
        }

        if (photoBytes == null || photoBytes.Length == 0)
        {
            _photoBytes = null;
            photoInfoLabel.Text = "Фото не загружено (макс. 10 МБ)";
            clearPhotoButton.Enabled = false;
            return;
        }

        try
        {
            // Делаем копию Bitmap, чтобы можно было сразу закрыть MemoryStream
            using var ms = new MemoryStream(photoBytes);
            using var source = Image.FromStream(ms);
            photoPictureBox.Image = new Bitmap(source);
            _photoBytes = photoBytes;
            photoInfoLabel.Text = $"Размер фото: {FormatFileSize(photoBytes.Length)}";
            clearPhotoButton.Enabled = true;
        }
        catch
        {
            _photoBytes = null;
            photoInfoLabel.Text = "Не удалось отобразить фотографию";
            clearPhotoButton.Enabled = false;
        }
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} Б";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} КБ";
        return $"{bytes / (1024.0 * 1024.0):F2} МБ";
    }

    private void SetBusyState(bool busy)
    {
        _isBusy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        saveButton.Enabled = !busy;
        refreshButton.Enabled = !busy && _employeeId.HasValue;
        uploadPhotoButton.Enabled = !busy;
        clearPhotoButton.Enabled = !busy && _photoBytes != null;
    }

    // Выбор фотографии с диска с проверкой размера до 10 МБ и формата файла
    private void uploadPhotoButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Title = "Выберите фотографию работника";
        dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
        dialog.Multiselect = false;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var fileInfo = new FileInfo(dialog.FileName);
            if (fileInfo.Length > EmployeeValidator.MaxPhotoSizeBytes)
            {
                MessageBox.Show(
                    $"Размер выбранного файла ({FormatFileSize(fileInfo.Length)}) превышает максимально допустимые 10 МБ.",
                    "Слишком большой файл",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var bytes = File.ReadAllBytes(dialog.FileName);

            using (var ms = new MemoryStream(bytes))
            using (var testImage = Image.FromStream(ms))
            {
            }

            SetPhoto(bytes);
            errorProvider.SetError(photoPictureBox, string.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось загрузить изображение:\n{ex.Message}", "Ошибка загрузки фото", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void clearPhotoButton_Click(object? sender, EventArgs e)
    {
        SetPhoto(null);
    }

    // Добавление нового населенного пункта в таблицу localities прямо из карточки
    private async void addLocalityButton_Click(object? sender, EventArgs e)
    {
        var newLocality = ShowNewLocalityDialog();
        if (string.IsNullOrWhiteSpace(newLocality))
            return;

        try
        {
            var created = await _lookupRepository.EnsureLocalityAsync(newLocality);
            var localitiesList = await _lookupRepository.GetLocalitiesAsync();

            var items = new List<LookupItemDto> { new LookupItemDto(0, "- Выберите населенный пункт -") };
            items.AddRange(localitiesList);

            BindComboBox(localityComboBox, items);
            SelectById(localityComboBox, created.Id);
            errorProvider.SetError(addLocalityButton, string.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось добавить населенный пункт:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string? ShowNewLocalityDialog()
    {
        using var dialog = new Form();
        dialog.Text = "Новый населенный пункт";
        dialog.ClientSize = new Size(420, 130);
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.MaximizeBox = false;
        dialog.MinimizeBox = false;
        dialog.Font = Font;

        var label = new Label
        {
            Text = "Введите название населенного пункта:",
            Left = 14,
            Top = 14,
            Width = 392
        };

        var input = new TextBox
        {
            Left = 14,
            Top = 42,
            Width = 392,
            MaxLength = 200
        };

        var okButton = new Button
        {
            Text = "Добавить",
            Left = 226,
            Top = 82,
            Width = 90,
            DialogResult = DialogResult.OK
        };

        var cancelButton = new Button
        {
            Text = "Отмена",
            Left = 322,
            Top = 82,
            Width = 84,
            DialogResult = DialogResult.Cancel
        };

        dialog.Controls.AddRange(new Control[] { label, input, okButton, cancelButton });
        dialog.AcceptButton = okButton;
        dialog.CancelButton = cancelButton;

        if (dialog.ShowDialog(this) == DialogResult.OK)
            return input.Text.Trim();

        return null;
    }

    private async void refreshButton_Click(object? sender, EventArgs e)
    {
        if (_employeeId.HasValue)
            await LoadDataAsync();
    }

    // Валидируем форму и сохраняем нового или обновленного работника в PostgreSQL
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (_isBusy)
            return;

        var dto = ReadDtoFromForm();
        if (!ValidateForm(dto))
            return;

        SetBusyState(true);

        try
        {
            if (_employeeId.HasValue)
                await _employeeService.UpdateAsync(dto);
            else
                await _employeeService.CreateAsync(dto);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось сохранить данные работника:\n{ex.Message}", "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void closeButton_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
