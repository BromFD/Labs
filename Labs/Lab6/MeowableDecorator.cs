/// <summary>
/// Декоратор мяукающего объекта: передаёт вызов <see cref="IMeowable.Meow"/> обёрнутому объекту и считает количество мяуканий, не изменяя сам объект.
/// </summary>
class MeowableDecorator : IMeowable
{
    /// <summary>
    /// Обёрнутый мяукающий объект.
    /// </summary>
    public required IMeowable Cat {get;set;}
    /// <summary>
    /// Количество мяуканий, выполненных через декоратор.
    /// </summary>
    public int Counter {get;set;}

    /// <summary>
    /// Заставляет обёрнутый объект мяукнуть и увеличивает счётчик мяуканий.
    /// </summary>
    public void Meow()
    {
        Cat.Meow();
        Counter++;
    }

}