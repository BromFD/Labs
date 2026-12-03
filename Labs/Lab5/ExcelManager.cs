using NPOI.SS.UserModel;
 
class ExcelManager
{
    private string _path;
    private static readonly DataFormatter Formatter = new();
 
    public ExcelManager(string path)
    {
        if (!Validate(path, out string error))
        {
            throw new InvalidDataException(error);
        }
        _path = path;
        Console.WriteLine("База данных инициализирована!");
    }
 
    private static bool Validate(string path, out string error)
    {
        error = "";
        if (!File.Exists(path))
        {
            error = "Файл не найден.";
            return false;
        }
        try
        {
            IWorkbook workbook = OpenWorkbook(path);
            workbook.Close();
            return true;
        }
        catch (IOException ex)
        {
            error = $"Не удалось прочитать файл: {ex.Message}";
        }
        catch (UnauthorizedAccessException)
        {
            error = "Нет доступа к файлу.";
        }
        catch (Exception ex)
        {
            error = $"Файл не является корректной таблицей Excel (xls/xlsx): {ex.Message}";
        }
        return false;
    }
 
    public static IWorkbook OpenWorkbook(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return WorkbookFactory.Create(fs);
    }
 
    public List<string> Sheets2List()
    {
        using IWorkbook workbook = OpenWorkbook(_path);
        List<string> names =
            Enumerable
            .Range(0, workbook.NumberOfSheets)
            .Select(workbook.GetSheetName).ToList();
        return names;
    }
 
    public static string Cell2String(ICell? cell) =>
        cell == null ? "" : Formatter.FormatCellValue(cell).Trim();
 
    public List<string> Col2List(string sheetName, string colName, int headerPosition = 0)
    {
        using IWorkbook workbook = OpenWorkbook(_path);
 
        ISheet sheet = workbook.GetSheet(sheetName)
            ?? throw new InvalidDataException($"Таблица с названием \"{sheetName}\" не найдена.");
 
        IRow header = sheet.GetRow(headerPosition)
            ?? throw new InvalidDataException($"Таблица \"{sheetName}\" не содержит заголовка.");
 
        int? colIndex = (
            from i in Enumerable.Range(0, header.LastCellNum)
            let cell = header.GetCell(i)
            where cell != null && Cell2String(cell) == colName
            select (int?)i
        ).FirstOrDefault();
 
        if (colIndex == null)
        {
            throw new InvalidDataException($"Столбец \"{colName}\" не найден.");
        }
 
        List<string> column = (
            from i in Enumerable.Range(1, sheet.LastRowNum)
            let row = sheet.GetRow(i)
            where row != null
            let cell = row.GetCell(colIndex.Value)
            select Cell2String(cell)
        ).ToList();
 
        return column;
    }
 
    public List<string> Row2List(string sheetName, int rowIndex)
    {
        using IWorkbook workbook = OpenWorkbook(_path);
 
        ISheet sheet = workbook.GetSheet(sheetName)
            ?? throw new InvalidDataException($"Таблица с названием \"{sheetName}\" не найдена.");
 
        return ReadRow(sheet, rowIndex);
    }
 
    private List<string> ReadRow(ISheet sheet, int rowIndex)
    {
        IRow row = sheet.GetRow(rowIndex)
            ?? throw new InvalidDataException($"Ряд \"{rowIndex}\" не найден.");
 
        return (
            from cell in row
            select Cell2String(cell)
        ).ToList();
    }
 
    public List<List<string>> Rows2List(string sheetName, int? start = null, int? end = null)
    {
        using IWorkbook workbook = OpenWorkbook(_path);
 
        ISheet sheet = workbook.GetSheet(sheetName)
            ?? throw new InvalidDataException($"Таблица с названием \"{sheetName}\" не найдена.");
 
        int since = start ?? sheet.FirstRowNum + 1;
        int to = end ?? sheet.LastRowNum;
 
        List<List<string>> rows = (
            from i in Enumerable.Range(since, Math.Max(0, to - since + 1))
            where sheet.GetRow(i) != null
            select ReadRow(sheet, i)
        ).ToList();
 
        return rows;
    }
 
    public List<string> Headers2String(string sheetName)
    {
        using IWorkbook workbook = OpenWorkbook(_path);
 
        ISheet sheet = workbook.GetSheet(sheetName)
            ?? throw new InvalidDataException($"Таблица с названием \"{sheetName}\" не найдена.");
 
        return ReadRow(sheet, sheet.FirstRowNum);
    }
 
    public void WriteRows(string sheetName, List<List<string>> rows)
    {
        using IWorkbook workbook = OpenWorkbook(_path);
        ISheet sheet = workbook.GetSheet(sheetName)
            ?? throw new InvalidDataException($"Таблица с названием \"{sheetName}\" не найдена.");
 
        for (int i = sheet.LastRowNum; i > sheet.FirstRowNum; i--)
        {
            IRow old = sheet.GetRow(i);
            if (old != null)
            {
                sheet.RemoveRow(old);
            }
        }
 
        for (int r = 0; r < rows.Count; r++)
        {
            IRow row = sheet.CreateRow(sheet.FirstRowNum + 1 + r);
            for (int c = 0; c < rows[r].Count; c++)
            {
                row.CreateCell(c).SetCellValue(rows[r][c]);
            }
        }
 
        using var fs = new FileStream(_path, FileMode.Create, FileAccess.Write);
        workbook.Write(fs);
    }
}
 