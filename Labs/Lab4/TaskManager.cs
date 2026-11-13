using Labs.Lab3;
namespace Labs.Lab4;
using System.Text.RegularExpressions;

public class Lab4Manager : TaskManager
{
    private Dictionary<string, Action> _tasks;

    public Lab4Manager()
    {
        _tasks = new Dictionary<string, Action>()
        {
            ["110"] = Task110,
            ["210"] = Task210<string>,
            ["310"] = Task310,
            ["410"] = Task410,
            ["510"] = Task510,
            ["610"] = Task610,
            ["710"] = Task710,
        };
    }
    
    public override void Call(int part, int task)
    {
        string taskNumber = part.ToString() + task.ToString();
        if (_tasks.TryGetValue(taskNumber, out Action? action))
        {
            action();
        }
        else 
        { 
            Console.WriteLine($"Такой задачи " +
                                 $"нет в менеджере"); 
        }
    }

    public static void Task110()
    {
        List<string> elements = Scanner.GenericListInput<string>(
            " ", 
            "Введите список элементов через пробел: ",
            "Ошибка ввода!");
        int length = elements.Count;
        int index = 0;
        while (index + 1 < elements.Count)
        {
            if (elements[index] == elements[index + 1])
            {
                elements.RemoveAt(index + 1);
            }
            else
            {
                index++;
            }
        }
        EnumerableHelper.Show(elements, ", ");
    }
    
    public static void Task210<T>() 
        where T : notnull, IParsable<T>
    {
        ForwardList<T> L1 = new ForwardList<T>();
        LinkedList<T> L = new LinkedList<T>();
        T[] elements = Scanner.GenericArrayInput<T>(
            " ",
            "Введите список элементов через пробел: ",
            "Ошибка ввода!"
            );
        foreach (T element in elements)
        {
            L1.Add(element);
        }
        foreach (T element in L1)
        {
            L.AddLast(element);
        }
        Console.Write("Однонаправленный список: ");
        EnumerableHelper.Show(L1, ", ");
        Console.Write("Двунаправленный список: ");
        EnumerableHelper.Show(L, ", ");
    }
    
    public static void Task310()
    {
        int n = Scanner.GenericInput<int>(
            "Введите количество студентов: ",
            "Количество студентов должно быть " +
            "натуральным числом!", Scanner.IsNatural);
        HashSet<string> allElectives = new HashSet<string>()
        {
            "Основы программирования на Python", 
            "Английский разговорный клуб",
            "Робототехника", "Шахматы", "Анализ данных", 
            "Web-разработка",
            "Фотография", "Публичные выступления", 
            "Немецкий язык",
            "Основы финансовой грамотности", 
            "Театральная студия", "Волейбол",
            "Мобильная разработка", "Кибербезопасность", 
            "Дизайн интерфейсов",
            "Математические олимпиады", "Журналистика", 
            "Настольный теннис",
            "Искусственный интеллект", "Видеомонтаж"
        };
        HashSet<string> all = new HashSet<string>(allElectives);
        HashSet<string> someone = new HashSet<string>();
        HashSet<string> nobody = new HashSet<string>(allElectives);
        List<Student> group = new List<Student>();
        for (int i = 0; i < n; i++)
        {
            group.Add(new Student());
        }
        Console.WriteLine("Студенты группы:\n");
        EnumerableHelper.Show(group, "\n\n");
        foreach (var student in group)
        {
            all.IntersectWith(student.Electives);
            someone.UnionWith(student.Electives);
            nobody.ExceptWith(student.Electives);
        }
        Console.WriteLine($"\nФакультативы на которые ходят " +
                          $"все: {EnumerableHelper.
                              String(all, ", ")}");
        Console.WriteLine($"Факультативы на которые ходит " +
                          $"хотя бы 1: {EnumerableHelper.
                              String(someone, ", ")}");
        Console.WriteLine($"Факультативы на которые никто " +
                          $"не ходит: {EnumerableHelper.
                              String(nobody, ", ")}");
    }
    
    public static void Task410()
    {
        List<string> allWords = new List<string>();
        SortedSet<char> allChars = new SortedSet<char>();
        string[] words;
        
        Console.WriteLine("Генерация текстового файла...");
        FileManager.GenerateTextFile(
            FileManager.GenerateString!, 
            1024 * 2, 
            "/home/brom/RiderProjects/Labs/" +
            "Labs/Lab4/textfile.txt");
        Console.WriteLine("Чтение текстового файла...");
        string[] lines = FileManager.ReadTextFile<string>(
            "/home/brom/RiderProjects/Labs/" +
            "Labs/Lab4/textfile.txt") ?? [];
        foreach (string line in lines)
        {
            words = Regex.Split
                (line, @"[^а-яА-ЯёЁ]+");
            allWords.AddRange(words);
        }
        allWords = EnumerableHelper.Where(
            allWords, 
            string.IsNullOrWhiteSpace,
            false).ToList();
        for (int i = 0; i < allWords.Count; i += 2)
        {
            allChars.UnionWith(
                new HashSet<char>(allWords[i]));
        }
        Console.Write("Полный список слов: ");
        EnumerableHelper.Show(allWords, ", ");
        
        Console.Write("\nСписок символов " +
                      "встречающихся в нечётных словах: ");
        EnumerableHelper.Show(allChars, ", ");
    }
    
    public static void Task510()
    {
        string parameters;
        bool created = false;
        Dictionary<int,int> stats = new Dictionary<int, int>()
        {
            { 92, 0 },
            { 95, 0 },
            { 98, 0 },
        };
        Dictionary<int,int> minPrices = new Dictionary
            <int, int>()
        {
            { 92, Int32.MaxValue },
            { 95, Int32.MaxValue },
            { 98, Int32.MaxValue },
        };
        
        /*
        int n = Scanner.GenericInput<int>(
            "Введите количество компаний: ",
            "Количество компаний должно быть " +
            "натуральным числом!", Scanner.IsNatural);
        */
        FileManager.GenerateTextFile(
            FileManager.GenerateStations, 
            1024 * 1024,
            "/home/brom/RiderProjects" +
            "/Labs/Labs/Lab4/stations.txt"
            );
        GasStation[] stations =
            FileManager.ReadTextFile<GasStation>(
                "/home/brom/RiderProjects" +
                "/Labs/Labs/Lab4/stations.txt") ?? [];
        int mark;
        int price;
        foreach (var station in stations)
        {
            mark = station.Mark!.Value;
            price = station.Price!.Value;
            minPrices[mark] = Math.Min(minPrices[mark], price);
        }
        
        /*
        for (int i = 0; i < n; i++)
        {
            created = false;
            while (!created)
            {
                Console.Write($"Введите {i + 1} АЗС в " +
                              $"формате <Компания><Улица>" +
                              "<Марка><Цена>, через пробел: ");
                parameters = Console.ReadLine() ?? "";
                station =
                    new GasStation(parameters);
                created = !station.isNull();
                if (created)
                {
                    mark = station.Mark!.Value;
                    price = station.Price!.Value;
                    stations.Add(i, station);
                    minPrices[mark] = Math.Min(minPrices[mark], price);
                }
            }
        }
        */
        
        foreach (GasStation s in stations)
        {
            mark = s.Mark!.Value;
            if (minPrices[mark] == s.Price)
            {
                stats[mark]++;
            }
        }
        Console.WriteLine($"Количество АЗС продающих " +
                          $"бензин по минимальной цене:\n" +
                          $"Марка 92: {stats[92]}\n" +
                          $"Марка 95: {stats[95]}\n" +
                          $"Марка 98: {stats[98]}");
    }
    
    public static void Task610()
    {
        Triangle t = Triangle.Input();
        Console.WriteLine(t.ToString());
    }
    
    public static void Task710()
    {
        Console.WriteLine("Треугольник 1");
        Triangle t1 = Triangle.Input();
        Console.WriteLine(t1.ToString());
        
        Console.WriteLine("Треугольник 2");
        Triangle t2 = Triangle.Input();
        Console.WriteLine(t2.ToString());
        
        if (t1 > t2)
        {
            Console.WriteLine("Площадь первого треугольника " +
                              "больше площади второго");
        }
        else if (t1 < t2)
        {
            Console.WriteLine("Площадь второго треугольника " +
                              "больше площади первого");
        }
    }
    
}