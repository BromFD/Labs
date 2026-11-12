using System.Globalization;

namespace Labs.Lab4;

public class GasStation 
{
    private string? _name;
    private string? _street;
    private int? _mark;
    private int? _price;

    public string? Name
    {
        get { return _name; }
        set
        {
            if (value?.Length >= 20 || 
                value?.Contains(" ") == true)
            {
                Console.WriteLine("Название компании" +
                                  " должно состоять из " +
                                  "20 и менее символов, " +
                                  "без пробелов!");
                _name = null;
            }
            else
            {
                _name = value;
            }
        }
    }
    public string? Street
    {
        get { return _street; }
        set 
        { 
            if (value?.Length >= 20 || 
                  value?.Contains(" ") == true)
            {
                Console.WriteLine("Название компании" +
                                  " должно состоять из " +
                                  "20 и менее символов, " +
                                  "без пробелов!");
                _street = null;
            }
            else
            {
                _street = value;
            } 
        }
    }
    public int? Mark
    {
        get { return _mark; }
        set
        {
            HashSet<int> marks = new HashSet<int>()
                { 92, 95, 98 };
            if (!marks.Contains(value ?? default))
            {
                Console.WriteLine($"Марки {value} не " +
                                  $"существует!");
                _mark = null;
            }
            else
            {
                _mark = value;
            }
        }
    }
    public int? Price
    {
        get { return _price; }
        set
        {
            if (!(value >= 1000 && value <= 3000))
            {
                Console.WriteLine("Цена должна находится в " +
                                  "диапазоне от 1000 до 3000!");
                _price = null;
            }
            else
            {
                _price = value;
            }
        }
    }

    public GasStation()
    {
        Random rng = new Random();
        string[] companies =
        {
            "Лукойл", "Роснефть", "Газпромнефть", "Татнефть",
            "Башнефть",
            "Синойл", "ТопливныйДвор", "ЭкоБензин",
            "АвтоЗаправка", "НефтьПром",
            "БензинОпт", "ТрансНефть", "СеверНефть", "ЮгТопливо",
            "ЗаправьКа"
        };

        string[] streets = 
        {
            "Ленина", "Пушкина", "Гагарина", "Мира", "Советская",
            "Садовая", "Кирова", "Чехова", "Горького", "Некрасова",
            "Лермонтова", "Есенина", "Маяковского", "Жукова", "Толстого",
            "Цветочная", "Строителей", "Победы", "Молодёжная", "Школьная",
            "Лесная", "Полевая", "Заводская", "Парковая", "Центральная"
        };
        int[] marks = { 92, 95, 98 };
        
        Name = companies[rng.Next(companies.Length)];
        Street = streets[rng.Next(streets.Length)];
        Mark = marks[rng.Next(marks.Length)];
        Price = rng.Next(1000, 3001);
    }
    
    public GasStation(string creationString)
    {
        try
        {
            string[] properties = creationString.Split(" ");
            if (properties?.Length != 4)
            {
                throw new FormatException();
            }
            Name = properties[0];
            Street = properties[1];
            Mark = int.TryParse(properties[2], out var result1)
                ? result1
                : null;
            Price = int.TryParse(properties[3], out var result2)
                ? result2
                : null;
            if (isNull())
            {
                throw new ArgumentException();
            }
            
        }
        catch (FormatException f)
        {
            Console.WriteLine("Неверное " +
                              "количество указанных " +
                              "свойств объекта");
        }
        catch (ArgumentException a)
        {
            Console.WriteLine("Не удалось создать объект!");
        }
    }

    public bool isNull()
    {
        return _name == null ||  
               _street == null || 
               _mark == null || 
               _price == null;
    }

    public string Serialize()
    {
        return $"{_name} {_street} " +
               $"{_mark} {_price}";
    }
    
    public override string ToString()
    {
        return $"АЗС\n" +
               $"Компания: {_name}\n" +
               $"Улица: {_street}\n" +
               $"Марка: {_mark}\n" +
               $"Цена: {_price}";
    }
}