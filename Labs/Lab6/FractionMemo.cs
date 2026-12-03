/// <summary>
/// Дробь с кэшированием вещественного значения (декоратор над <see cref="IFraction"/>).
/// </summary>
class FractionMemo : IFraction
{
    /// <summary>
    /// Обёрнутая дробь.
    /// </summary>
    private IFraction _fraction;
    /// <summary>
    /// Закэшированное вещественное значение; <c>null</c>, если оно ещё не вычислялось или было сброшено.
    /// </summary>
    private double? _cachedValue;

    /// <summary>
    /// Числитель обёрнутой дроби.
    /// </summary>
    public int Nominator => _fraction.Nominator;
    /// <summary>
    /// Знаменатель обёрнутой дроби.
    /// </summary>
    public int Denominator => _fraction.Denominator;

    /// <summary>
    /// Создаёт дробь с кэшированием на основе существующей дроби.
    /// </summary>
    /// <param name="fraction">Обёртываемая дробь.</param>
    public FractionMemo(IFraction fraction)
    {
        _fraction = fraction;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби. Значение вычисляется один раз и затем берётся из кэша до следующего изменения дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    public double GetDouble()
    {
        return _cachedValue ??= _fraction.GetDouble();;
    }

    /// <summary>
    /// Устанавливает новые числитель и знаменатель обёрнутой дроби и сбрасывает кэш.
    /// </summary>
    /// <param name="nominator">Новый числитель.</param>
    /// <param name="denominator">Новый знаменатель.</param>
    public void ChangeFraction(int nominator, int denominator)
    {
        _fraction.ChangeFraction(nominator, denominator);
        _cachedValue = null;
    }
}