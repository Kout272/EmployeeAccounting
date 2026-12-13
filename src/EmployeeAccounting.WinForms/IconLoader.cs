namespace EmployeeAccounting.WinForms;

internal static class IconLoader
{
    // Загружает PNG-иконку из Resources/Icons и приводит ее к размеру 16x16 для кнопок
    public static Image? Load(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Icons", fileName);
        if (!File.Exists(path))
            return null;

        using var source = Image.FromFile(path);
        return new Bitmap(source, new Size(16, 16));
    }
}
