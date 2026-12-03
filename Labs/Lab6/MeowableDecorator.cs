class MeowableDecorator : IMeowable
{
    public required IMeowable Cat {get;set;}
    public int Counter {get;set;}

    public void Meow()
    {
        Cat.Meow();
        Counter++;
    }

}