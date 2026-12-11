using System.Text;

namespace EmployeeAccounting.Infrastructure.Persistence;

public static class CsvLookupReader
{
    // Читаем список названий из CSV-файла (первую строку-заголовок пропускаем)
    public static async Task<List<string>> ReadNamesAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Не найден файл справочника: {filePath}", filePath);

        var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);
        var result = new List<string>();
        // HashSet нужен чтобы не пропустить случайные дубли прямо внутри файла
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i < lines.Length; i++)
        {
            var value = lines[i].Trim().Trim('"');
            if (!string.IsNullOrWhiteSpace(value) && seen.Add(value))
            {
                result.Add(value);
            }
        }

        return result;
    }
}
