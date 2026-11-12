namespace Labs.Lab4;

public class Student
{
    private string _name;
    private HashSet<string> _electives;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public HashSet<string> Electives
    {
        get { return _electives; }
        set { _electives = value; }
    }

    public Student()
    {
        Random rng = new Random();
        _electives = new HashSet<string>();
        string[] maleFirstNames = new string[]
        {
            "Александр", "Дмитрий", "Сергей", "Андрей", "Максим",
            "Владимир", "Артём", "Николай", "Иван", "Кирилл",
            "Павел", "Алексей", "Роман", "Григорий", "Евгений",
            "Денис", "Игорь", "Михаил", "Олег", "Станислав",
            "Виктор", "Константин", "Борис", "Валерий", "Геннадий"
        };
        string[] femaleFirstNames = new string[]
        {
            "Мария", "Анна", "Елена", "Ольга", "Наталья",
            "Татьяна", "Юлия", "Светлана", "Екатерина", "Дарья",
            "Виктория", "Ксения", "Марина", "Алина", "Оксана",
            "Ирина", "Людмила", "Галина", "Вера", "Надежда",
            "Оксана", "Тамара", "Лариса", "Жанна", "Раиса"
        };
        string[] lastNames = new string[]
        {
            "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов",
            "Васильев", "Попов", "Новиков", "Фёдоров", "Морозов",
            "Волков", "Алексеев", "Лебедев", "Семёнов", "Егоров",
            "Павлов", "Козлов", "Степанов", "Николаев", "Орлов",
            "Андреев", "Захаров", "Белов", "Соловьёв", "Зайцев"
        };
        string[] electives =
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
        if (rng.Next(0, 2) == 0)
        {
            _name = $"{femaleFirstNames[
                rng.Next(0, femaleFirstNames.Length)]} " +
                    $"{lastNames[rng.Next(0, 
                        lastNames.Length)]}a";
        }
        else
        {
            _name = $"{maleFirstNames[
                rng.Next(0, femaleFirstNames.Length)]} " +
                    $"{lastNames[rng.Next(0, 
                        lastNames.Length)]}";
        }
        foreach (var elective in electives)
        {
            if (rng.Next(0, 2) == 0)
            {
                _electives.Add(elective);
            }
        }
    }

    public override string ToString()
    {
        return $"Студент\n" +
               $"Имя: {_name}\n" +
               $"Факультативы: \n[{EnumerableHelper.String(
                   _electives, ",\n")}]";
    }
}