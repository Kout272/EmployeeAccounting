using System.Text;

namespace EmployeeAccounting.Infrastructure.Persistence;

public static class CsvLookupReader
{
    public static async Task<IReadOnlyList<string>> ReadNamesAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Не найден файл справочника: {filePath}", filePath);
        }

        string[] lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8, cancellationToken);
        List<string> result = [];
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

        // Пропускаем первую строку с заголовком (Name)
        for (int i = 1; i < lines.Length; i++)
        {
            string value = lines[i].Trim().Trim('"');
            if (!string.IsNullOrWhiteSpace(value) && seen.Add(value))
            {
                result.Add(value);
            }
        }

        return result;
    }
}
