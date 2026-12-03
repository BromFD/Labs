class Human : IMeowable
{
    public required string Name {get;set;}
    public required string LastName {get;set;}

    public void Meow()
    {
        Console.WriteLine($"{LastName} {Name}: Ня!");
    }
}