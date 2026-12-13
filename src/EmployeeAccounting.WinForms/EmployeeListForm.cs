using EmployeeAccounting.Application.DTOs;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Validation;

namespace EmployeeAccounting.WinForms;

public partial class EmployeeListForm : Form
{
    private readonly IEmployeeService _employeeService;
    private readonly ILookupRepository _lookupRepository;
    private readonly IEmployeeValidator _employeeValidator;

    private bool _isLoading;

    public EmployeeListForm(
        IEmployeeService employeeService,
        ILookupRepository lookupRepository,
        IEmployeeValidator employeeValidator)
    {
        _employeeService = employeeService;
        _lookupRepository = lookupRepository;
        _employeeValidator = employeeValidator;

        InitializeComponent();
        employeesGrid.AutoGenerateColumns = false;
        SetupIconsAndToolTips();
    }

    // Назначаем PNG-иконки и всплывающие подсказки для кнопок и фильтров
    private void SetupIconsAndToolTips()
    {
        createButton.Image = IconLoader.Load("add.png");
        openButton.Image = IconLoader.Load("edit.png");
        deleteButton.Image = IconLoader.Load("delete.png");
        refreshButton.Image = IconLoader.Load("refresh.png");
        searchButton.Image = IconLoader.Load("search.png");
        resetFilterButton.Image = IconLoader.Load("reset.png");

        toolTip.SetToolTip(createButton, "Создать новую запись о работнике");
        toolTip.SetToolTip(openButton, "Открыть карточку выбранного работника для просмотра и редактирования");
        toolTip.SetToolTip(deleteButton, "Удалить выбранного работника из базы данных");
        toolTip.SetToolTip(refreshButton, "Обновить список работников и справочники из базы данных");
        toolTip.SetToolTip(searchButton, "Выполнить поиск работников по заданным условиям");
        toolTip.SetToolTip(resetFilterButton, "Сбросить все параметры поиска и показать всех работников");
        toolTip.SetToolTip(birthDateFromPicker, "Отметьте флажок, чтобы указать начальную дату рождения");
        toolTip.SetToolTip(birthDateToPicker, "Отметьте флажок, чтобы указать конечную дату рождения");
    }

    // При открытии формы сразу подгружаем список отделов и всех работников
    private async void EmployeeListForm_Load(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
        await LoadEmployeesAsync();
    }

    private async Task LoadDepartmentsAsync()
    {
        try
        {
            var currentItem = departmentComboBox.SelectedItem as LookupItemDto;
            int? selectedId = currentItem != null ? currentItem.Id : null;

            var departments = await _lookupRepository.GetDepartmentsAsync();

            // Первый пункт списка нужен для сброса фильтра по отделу
            var items = new List<LookupItemDto>();
            items.Add(new LookupItemDto(0, "Все подразделения"));
            items.AddRange(departments);

            departmentComboBox.DisplayMember = "Name";
            departmentComboBox.ValueMember = "Id";
            departmentComboBox.DataSource = items;

            if (selectedId.HasValue)
            {
                var index = items.FindIndex(x => x.Id == selectedId.Value);
                departmentComboBox.SelectedIndex = index >= 0 ? index : 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось загрузить список подразделений:\n{ex.Message}",
                "Ошибка загрузки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // Загружает список работников с учетом текущих фильтров поиска
    private async Task LoadEmployeesAsync()
    {
        if (_isLoading)
            return;

        _isLoading = true;
        SetBusyState(true);

        try
        {
            var filter = GetCurrentFilter();
            var employees = await _employeeService.SearchAsync(filter);

            employeesGrid.DataSource = employees;
            UpdateActionButtons();

            if (filter.HasAnyCriteria)
                statusLabel.Text = $"Найдено работников по фильтру: {employees.Count}";
            else
                statusLabel.Text = $"Всего работников в организации: {employees.Count}";
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Некорректные параметры поиска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Ошибка загрузки данных.";
            MessageBox.Show($"Не удалось загрузить список работников:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            SetBusyState(false);
        }
    }

    // Собираем объект фильтра из полей панели поиска
    private EmployeeSearchFilter GetCurrentFilter()
    {
        var selectedDepartment = departmentComboBox.SelectedItem as LookupItemDto;
        int? departmentId = null;
        if (selectedDepartment != null && selectedDepartment.Id > 0)
            departmentId = selectedDepartment.Id;

        return new EmployeeSearchFilter
        {
            FullName = string.IsNullOrWhiteSpace(fullNameTextBox.Text) ? null : fullNameTextBox.Text.Trim(),
            DepartmentId = departmentId,
            BirthDateFrom = birthDateFromPicker.Checked ? birthDateFromPicker.Value.Date : null,
            BirthDateTo = birthDateToPicker.Checked ? birthDateToPicker.Value.Date : null
        };
    }

    private EmployeeListItemDto? GetSelectedEmployee()
    {
        if (employeesGrid.CurrentRow == null)
            return null;

        return employeesGrid.CurrentRow.DataBoundItem as EmployeeListItemDto;
    }

    private void UpdateActionButtons()
    {
        var hasSelection = GetSelectedEmployee() != null;
        openButton.Enabled = !_isLoading && hasSelection;
        deleteButton.Enabled = !_isLoading && hasSelection;
    }

    // Блокируем кнопки на время запроса к БД, чтобы избежать повторных нажатий
    private void SetBusyState(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        searchButton.Enabled = !busy;
        resetFilterButton.Enabled = !busy;
        createButton.Enabled = !busy;
        refreshButton.Enabled = !busy;
        UpdateActionButtons();
    }

    private async void searchButton_Click(object? sender, EventArgs e)
    {
        await LoadEmployeesAsync();
    }

    private async void resetFilterButton_Click(object? sender, EventArgs e)
    {
        // Сбрасываем все поля фильтра и перезагружаем общий список
        fullNameTextBox.Clear();
        if (departmentComboBox.Items.Count > 0)
            departmentComboBox.SelectedIndex = 0;

        birthDateFromPicker.Checked = false;
        birthDateToPicker.Checked = false;

        await LoadEmployeesAsync();
    }

    // Запускаем поиск по нажатию Enter в поле ФИО
    private async void fullNameTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await LoadEmployeesAsync();
        }
    }

    // Открываем пустую карточку для создания нового работника
    private async void createButton_Click(object? sender, EventArgs e)
    {
        using var detailsForm = new EmployeeDetailsForm(_employeeService, _lookupRepository, _employeeValidator);
        if (detailsForm.ShowDialog(this) == DialogResult.OK)
        {
            await LoadEmployeesAsync();
        }
    }

    private async void openButton_Click(object? sender, EventArgs e)
    {
        await OpenSelectedEmployeeAsync();
    }

    private async void employeesGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            await OpenSelectedEmployeeAsync();
    }

    private async Task OpenSelectedEmployeeAsync()
    {
        var selected = GetSelectedEmployee();
        if (selected == null)
            return;

        using var detailsForm = new EmployeeDetailsForm(_employeeService, _lookupRepository, _employeeValidator, selected.Id);
        if (detailsForm.ShowDialog(this) == DialogResult.OK)
        {
            await LoadEmployeesAsync();
        }
    }

    // Удаляем выбранного работника после подтверждения пользователем
    private async void deleteButton_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedEmployee();
        if (selected == null)
            return;

        var confirm = MessageBox.Show(
            $"Вы действительно хотите удалить работника '{selected.FullName}'?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            await _employeeService.DeleteAsync(selected.Id);
            await LoadEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить запись:\n{ex.Message}", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void refreshButton_Click(object? sender, EventArgs e)
    {
        await LoadDepartmentsAsync();
        await LoadEmployeesAsync();
    }

    private void employeesGrid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtons();
    }
}
