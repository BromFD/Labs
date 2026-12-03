class Cat : IMeowable
{
    public required string Name {get;set;}

    public void Meow()
    {
        Console.WriteLine($"{Name}: Мяу!");
    }

    public void Meows(int N)
    {
        string start = $"{Name}: ";
        start += string.Join("-", (
            from _ in Enumerable.Range(0, N) 
            select "Мяу"
        ));
        Console.WriteLine(start + "!");
    }

    public override string ToString()
    {
        return $"Кот: {Name}";
    }
}