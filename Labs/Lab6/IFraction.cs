/// <summary>
/// Интерфейс дроби: доступ к числителю и знаменателю, получение вещественного значения и изменение дроби.
/// </summary>
interface IFraction
{
    /// <summary>
    /// Числитель дроби.
    /// </summary>
    int Nominator { get; }
    /// <summary>
    /// Знаменатель дроби.
    /// </summary>
    int Denominator { get; }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    public double GetDouble()
    {
        return (double)Nominator / Denominator;
    }

    /// <summary>
    /// Устанавливает новые числитель и знаменатель дроби. Реализующие классы должны переопределить этот метод.
    /// </summary>
    /// <param name="nominator">Новый числитель.</param>
    /// <param name="denominator">Новый знаменатель.</param>
    public void ChangeFraction(int nominator, int denominator)
    {
        
    }
}