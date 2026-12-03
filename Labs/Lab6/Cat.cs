/// <summary>
/// Кот, умеющий мяукать. Реализует интерфейс <see cref="IMeowable"/>.
/// </summary>
class Cat : IMeowable
{
    /// <summary>
    /// Имя кота. Обязательно указывается при создании.
    /// </summary>
    public required string Name {get;set;}

    /// <summary>
    /// Кот мяукает один раз: выводит на экран «Имя: Мяу!».
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: Мяу!");
    }

    /// <summary>
    /// Кот мяукает <paramref name="N"/> раз: выводит на экран «Имя: Мяу-Мяу-...-Мяу!».
    /// </summary>
    /// <param name="N">Количество мяуканий.</param>
    public void Meows(int N)
    {
        string start = $"{Name}: ";
        start += string.Join("-", (
            from _ in Enumerable.Range(0, N) 
            select "Мяу"
        ));
        Console.WriteLine(start + "!");
    }

    /// <summary>
    /// Возвращает текстовое представление кота.
    /// </summary>
    /// <returns>Строка вида «Кот: Имя».</returns>
    public override string ToString()
    {
        return $"Кот: {Name}";
    }
}