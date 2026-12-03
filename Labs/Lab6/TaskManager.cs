using Labs;
using Labs.Lab2;
/// <summary>
/// Менеджер задач лабораторной работы №6: запускает задания по номеру.
/// </summary>
public class Lab6Manager : TaskManager
{
    /// <summary>
    /// Словарь задач: ключ — номер задачи (номер задания и подзадачи подряд, например «21»), значение — метод её выполнения.
    /// </summary>
    private Dictionary<string, Action> _tasks;

    /// <summary>
    /// Создаёт менеджер и регистрирует в словаре все задачи лабораторной работы.
    /// </summary>
    public Lab6Manager()
    {
        _tasks = new Dictionary<string, Action>()
        {
            ["11"] = Task11,
            ["12"] = Task12,
            ["21"] = Task21,
            ["22"] = Task22,
            ["31"] = Task31,
            ["32"] = Task32,
            ["41"] = Task41,
            ["42"] = Task42,
            ["43"] = Task43,
            ["51"] = Task51,
            ["52"] = Task52,
            ["53"] = Task53,
            ["54"] = Task54,
        };
    }
    
    /// <summary>
    /// Запускает задачу по номеру. Если задачи с таким номером нет, выводит сообщение об этом.
    /// </summary>
    /// <param name="part">Номер задания.</param>
    /// <param name="task">Номер подзадачи.</param>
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

    /// <summary>
    /// Задание 1.1 (базовый делегат). Запрашивает два целых числа и выполняет сложение, вычитание и умножение через экземпляры делегата <see cref="MathOperation"/>.
    /// </summary>
    public static void Task11()
    {
        int a = Scanner.GenericInput<int>("Введите a: ", 
        "Ошибка ввода! A не целое число.");
        int b = Scanner.GenericInput<int>("Введите b: ", 
        "Ошибка ввода! B не целое число.");
        MathOperation add = Calculator.Add;
        MathOperation sub = Calculator.Sub;
        MathOperation mul = Calculator.Mul;

        Console.WriteLine($"Результат сложения a и b: {add(a,b)}");
        Console.WriteLine($"Результат вычитания b из a: {sub(a,b)}");
        Console.WriteLine($"Результат умножения a и b: {mul(a,b)}");
    }

    /// <summary>
    /// Задание 1.2 (делегат как параметр). Запрашивает два целых числа и выполняет сложение, вычитание и умножение, передавая методы в <see cref="Calculator.Calculate"/>.
    /// </summary>
    public static void Task12()
    {
        int a = Scanner.GenericInput<int>("Введите a: ", 
        "Ошибка ввода! A не целое число.");
        int b = Scanner.GenericInput<int>("Введите b: ", 
        "Ошибка ввода! B не целое число.");

        Console.WriteLine($"Результат сложения a и b: "
        + $"{Calculator.Calculate(a,b,Calculator.Add)}");
        Console.WriteLine($"Результат вычитания b из a: "
        + $"{Calculator.Calculate(a,b,Calculator.Sub)}");
        Console.WriteLine($"Результат умножения a и b: "
        + $"{Calculator.Calculate(a,b,Calculator.Mul)}");
    }

    /// <summary>
    /// Задание 2.1 (расширяющий метод для строки). Запрашивает слово и проверяет, является ли оно палиндромом, с помощью <see cref="StringExtensions.IsPalindrome"/>.
    /// </summary>
    public static void Task21()
    {
        Console.Write("Введите слово: ");
        string word = Console.ReadLine() ?? "";
        bool isPalindrome = word.IsPalindrome();
        string answer = $"Слово" 
         + $"{(isPalindrome ? "" : " не")} является палиндромом";
        Console.WriteLine(answer);
    }

    /// <summary>
    /// Задание 2.2 (расширяющий метод для коллекции). Запрашивает список чисел и выводит сумму чётных с помощью <see cref="ListExtensions.SumEven"/>.
    /// </summary>
    public static void Task22()
    {
        List<int> list = Scanner.GenericListInput<int>(" ", 
        "Введите список чисел через пробел: ",
        "Ошибка ввода! Введено не целое число.");
         Console.WriteLine($"Сумма чётных чисел: {list.SumEven()}");
    }

    /// <summary>
    /// Задание 3.1 (анонимный тип из объекта). Запрашивает данные книги, создаёт <see cref="Book"/> и анонимный объект, содержащий только название и автора, и выводит его свойства.
    /// </summary>
    public static void Task31()
    {
        Console.Write("Введите название книги: ");
        string title = Console.ReadLine() ?? "";
        Console.Write("Введите автора: ");
        string author = Console.ReadLine() ?? "";
        int year = Scanner.GenericInput<int>
        ("Введите год выпуска: ", "Ошибка ввода! "
        + "Год выпуска должен быть целым числом");
        Book book = new Book()
        {
            Title = title,
            Author = author,
            Year = year
        };

        var anon = new 
        { 
            Title = book.Title, 
            Author = book.Author 
        };

        Console.WriteLine($"Название из анонимного типа: "
        + $"{anon.Title}\n"
        + "Автор из анонимного типа: "
        + $"{anon.Author}");
    }

    /// <summary>
    /// Задание 3.2 (массив анонимных типов). Генерирует массив из пяти анонимных объектов со случайными координатами X и Y и выводит их.
    /// </summary>
    public static void Task32()
    {
        Console.WriteLine("Генерация массива точек...");
        Random rng = new Random();
        var array = (
            from _ in Enumerable.Range(0, 5)
            let point = new 
            { X = rng.Next(1000), Y = rng.Next(1000)}
            select point
        ).ToArray();
        Console.WriteLine("Вывод массива точек...");

        Array.ForEach(array, 
        point => Console.WriteLine($"(X = {point.X}; Y = {point.Y})"));
    }

    /// <summary>
    /// Задание 4.1 (кот мяукает). Создаёт кота «Барсик», который мяукает один раз, а затем три раза.
    /// </summary>
    public static void Task41()
    {
        Cat cat = new Cat()
        {
            Name = "Барсик"
        };

        cat.Meow();
        cat.Meows(3);
    }

    /// <summary>
    /// Задание 4.2 (интерфейс «Мяуканье»). Передаёт в <see cref="MeowableHelper.GetMeows"/> двух котов и человека — все объекты, реализующие <see cref="IMeowable"/>.
    /// </summary>
    public static void Task42()
    {
        Cat cat1 = new Cat()
        {
            Name = "Снежок"
        }; 
        Cat cat2 = new Cat()
        {
            Name = "Красавчик"
        }; 
        Human human = new Human()
        {
            Name = "Виталий",
            LastName = "Бочкарёв"
        }; 
        
        MeowableHelper.GetMeows([cat1, cat2, human]);
    }

    /// <summary>
    /// Задание 4.3 (количество мяуканий). Передаёт кота в метод через декоратор <see cref="MeowableDecorator"/> и выводит, сколько раз кот мяукнул.
    /// </summary>
    public static void Task43()
    {
        IMeowable cat = new Cat()
        {
            Name = "Максвелл"
        };
        MeowableDecorator deco = new MeowableDecorator()
        {
            Cat = cat
        };
        for (int i = 0; i < 5; i++)
        {
            MeowableHelper.GetMeows([deco]);
        }
        Console.WriteLine($"Кот мяукал {deco.Counter} раз");
    }

    /// <summary>
    /// Задание 5.1 (дроби). Демонстрирует сложение, вычитание, умножение и деление дробей между собой и с целыми числами, а также вычисляет выражение (f1 + f2) / f3 – 5.
    /// </summary>
    public static void Task51()
    {
        Fraction f1 = new Fraction(-1,16);
        Fraction f2 = new Fraction(1,12);
        Fraction f3 = new Fraction(1,3);

        Console.WriteLine("Проверка операций с дробями...");
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f3} = {f1 - f3}");
        Console.WriteLine($"{f2} * {f3} = {f2 * f3}");
        Console.WriteLine($"{f3} / {f1} = {f3 / f1}");

        Console.WriteLine("\nПроверка операций с числами...");
        Console.WriteLine($"{f1} + 10 = {f1 + 10}");
        Console.WriteLine($"{f1} - 2 = {f1 - 2}");
        Console.WriteLine($"{f2} * 3 = {f2 * 3}");
        Console.WriteLine($"{f3} / -5 = {f3 / -5}");

        Console.WriteLine("\nРасчёт (f1 + f2) / f3 – 5");
        Console.WriteLine($"({f1} + {f2}) / {f3} – 5 = {(f1 + f2) / f3 - 5}");
    }

    /// <summary>
    /// Задание 5.2 (сравнение дробей). Демонстрирует сравнение дробей по состоянию операторами == и !=.
    /// </summary>
    public static void Task52()
    {
        Fraction f1 = new Fraction(1,12);
        Fraction f2 = new Fraction(1,12);
        Fraction f3 = new Fraction(1,3);

        Console.WriteLine("Проверка оператора сравнения...");
        Console.WriteLine($"{f1} == {f2} : {f1 == f2}");
        Console.WriteLine($"{f1} == {f3} : {f1 == f3}");
        Console.WriteLine($"{f1} != {f3} : {f1 != f3}");
    }

    /// <summary>
    /// Задание 5.3 (клонирование дроби). Клонирует дробь, меняет оригинал и показывает, что клон остался прежним.
    /// </summary>
    public static void Task53()
    {
        Fraction f = new Fraction(1,10);
        Fraction clone = (Fraction)f.Clone();

        Console.WriteLine($"Исходная дробь: {f}");
        Console.WriteLine($"Клон: {clone}");

        Console.WriteLine("\nМеняем оригинал...\n");
        f.ChangeFraction(5,7);
        Console.WriteLine($"Исходная дробь: {f}");
        Console.WriteLine($"Клон: {clone}");
    }

    /// <summary>
    /// Задание 5.4 (интерфейс и кэширование). Работает с дробью через интерфейс <see cref="IFraction"/>, обёрнутую в <see cref="FractionMemo"/>, которая кэширует вещественное значение.
    /// </summary>
    public static void Task54()
    {
        IFraction fraction = new FractionMemo(new Fraction(1, 16));
        Console.WriteLine($"Дробь: 1/16 " + 
        $"| Вещественное значение: {fraction.GetDouble()}");
        fraction.ChangeFraction(3, 4);
        Console.WriteLine($"Дробь: 3/4 " + 
        $"| Вещественное значение: {fraction.GetDouble()}");
    }
}