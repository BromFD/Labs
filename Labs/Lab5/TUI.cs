using System.Collections;
using System.Globalization;

namespace Labs.Lab5;
public class TUI
{
    private readonly Dictionary<string, Action> _tests;
    private Database? _db;
    private Queries? _q;

    public TUI()
    {
        _tests = new Dictionary<string, Action>()
        {
            ["1"] = Option1,
            ["2"] = Option2,
            ["3"] = Option3,
            ["4"] = Option4,
            ["5"] = Option5,
            ["6"] = Option6,
            ["7"] = Option7,
            ["8"] = Option8,
            ["9"] = Option9,
        };
        _db = null;
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(
                    input,
                    new[] { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                return date;
            }

            Console.WriteLine(
                "Неверная дата. Используйте формат ДД.ММ.ГГГГ или ГГГГ-ММ-ДД.");
        }
    }

    public void Run()
    {
        string menuText =
        "===================================================================\n" +
        "|                     Менеджер Excel таблиц                       |\n" +
        "===================================================================\n" +
        "1) Прочитать базу данных из excel файла\n" +
        "2) Просмотр базы данных\n" +
        "3) Удаление элементов по ключу\n" +
        "4) Добавление элементов\n" +
        "5) Сумма поступлений товара X в магазины района Y\n" +
        "6) Товары отдела X, проданные в магазинах на улице Y за период\n" +
        "7) Проданные товары по убыванию числа проданных упаковок\n" +
        "8) Количество товаров в отделе X\n" +
        "9) Сохранение изменений в Excel таблицу\n" +
        ": ";
        bool exit = false;
        while (!exit)
        {
            Console.Write(menuText);

            if (!int.TryParse(Console.ReadLine(), out int task))
                Console.WriteLine("Введено не число");
            else
            {
                Console.Clear();
                Call(task);
            }

            Console.Write("Продолжить? (y/n, по умолчанию y): ");
            exit = Console.ReadLine() == "n";
            Console.Clear();
        }
    }

    public void Call(int task)
    {
        string taskNumber = task.ToString();
        if (_tests.TryGetValue(taskNumber, out Action? action))
        {
            action();
        }
        else
        {
            Console.WriteLine("Такой задачи нет в менеджере");
        }
    }

    public void Option1()
    {
        Console.Write("Укажите путь к базе данных: ");
        string path = Console.ReadLine() ?? "";
        try
        {
            _db = new Database(path);
            _db.Load();
            _q = new Queries(_db);
        }
        catch (InvalidDataException)
        {
            Console.WriteLine("Файл не найдён!");
            _db = null;
            return;
        }
    }

    public void Option2()
    {
        if (_db == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.Write("Таблица (магазин / движение товаров / товар): ");
        string sheet = Console.ReadLine()?.ToLower() ?? "";

        if (_db.s2t.TryGetValue(sheet.Trim(), out var getTable))
        {
            IList table = getTable();

            if (table.Count == 0)
            {
                Console.WriteLine("Таблица пуста.");
                return;
            }

            Console.WriteLine($"Записей: {table.Count}");
            int i = 1;
            foreach (var item in table)
                Console.WriteLine($"{i++,3}. {item}");
        }
        else
        {
            Console.WriteLine("Таблицы с таким названием нет в базе!");
        }
    }

    public void Option3()
    {
        if (_db == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.Write("Таблица (магазин / движение товаров / товар): ");
        string sheet = (Console.ReadLine() ?? "").Trim();

        Console.Write("Ключ записи: ");
        string key = (Console.ReadLine() ?? "").Trim();

        if (key == "")
        {
            Console.WriteLine("Ключ не может быть пустым.");
            return;
        }

        try
        {
            Console.WriteLine(_db.Delete(key, sheet)
                ? "Запись удалена."
                : "Записи с таким ключом нет.");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public void Option4()
    {
        if (_db == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.Write("Таблица (магазин / движение товаров / товар): ");
        string sheet = (Console.ReadLine() ?? "").Trim();

        try
        {
            List<string> headers = _db.Headers(sheet);
            var row = new List<string>();

            foreach (string header in headers)
            {
                Console.Write($"{header}: ");
                row.Add((Console.ReadLine() ?? "").Trim());
            }

            Console.WriteLine(_db.Add(sheet, row)
                ? "Запись добавлена."
                : "Запись с таким ключом уже есть.");
        }
        catch (Exception e) when (e is ArgumentException
                                    or FormatException
                                    or InvalidDataException)
        {
            Console.WriteLine($"Ошибка ввода: {e.Message}");
        }
    }

    public void Option5()
    {
        if (_db == null || _q == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.WriteLine("=== Сумма поступлений товара ===");

        string productName = ReadRequired("Название товара: ");
        string district = ReadRequired("Район: ");

        int total = _q.Query1(productName, district);

        Console.WriteLine();
        Console.WriteLine($"Товар: {productName}");
        Console.WriteLine($"Район: {district}");
        Console.WriteLine($"Общая сумма поступлений: {total}");
    }

    public void Option6()
    {
        if (_db == null || _q == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.WriteLine("=== Проданные товары за период ===");

        string productType = ReadRequired("Название отдела: ");
        string street = ReadRequired("Улица: ");

        DateTime since = ReadDate("Дата начала периода: ");
        DateTime to = ReadDate("Дата окончания периода: ");

        if (since > to)
        {
            Console.WriteLine("Дата начала не может быть позже даты окончания.");
            return;
        }

        List<(string, string)> result =
            _q.Query2(productType, street, since, to);

        Console.WriteLine();
        Console.WriteLine($"Отдел: {productType}");
        Console.WriteLine($"Улица: {street}");
        Console.WriteLine($"Период: {since:dd.MM.yyyy} — {to:dd.MM.yyyy}");
        Console.WriteLine();

        if (result.Count == 0)
        {
            Console.WriteLine("Подходящих товаров не найдено.");
            return;
        }

        Console.WriteLine($"Найдено товаров: {result.Count}");
        Console.WriteLine("Артикул | Название");

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Item1} | {item.Item2}");
        }
    }

    public void Option7()
    {
        if (_db == null || _q == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.WriteLine("=== Проданные товары по количеству упаковок ===");

        List<(string, string)> result = _q.Query3();

        if (result.Count == 0)
        {
            Console.WriteLine("Продаж не найдено.");
            return;
        }

        Console.WriteLine($"Найдено товаров: {result.Count}");
        Console.WriteLine("Артикул | Название");

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Item1} | {item.Item2}");
        }
    }

    public void Option8()
    {
        if (_db == null || _q == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        Console.WriteLine("=== Количество товаров в отделе ===");

        string productType = ReadRequired("Название отдела: ");

        int count = _q.Query4(productType);

        Console.WriteLine();
        Console.WriteLine($"Отдел: {productType}");
        Console.WriteLine($"Количество товаров: {count}");
    }

    public void Option9()
    {
        if (_db == null)
        {
            Console.WriteLine("База данных не инициализирована!");
            return;
        }

        try
        {
            _db.Save();
            Console.WriteLine("Изменения сохранены.");
        }
        catch (IOException)
        {
            Console.WriteLine("Не удалось записать файл. Возможно, он открыт в Excel.");
        }
    }
}