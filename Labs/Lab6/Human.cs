/// <summary>
/// Человек. Пример произвольного класса, реализующего <see cref="IMeowable"/>.
/// </summary>
class Human : IMeowable
{
    /// <summary>
    /// Имя человека.
    /// </summary>
    public required string Name {get;set;}
    /// <summary>
    /// Фамилия человека.
    /// </summary>
    public required string LastName {get;set;}

    /// <summary>
    /// Человек «мяукает»: выводит на экран «Фамилия Имя: Ня!».
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{LastName} {Name}: Ня!");
    }
}