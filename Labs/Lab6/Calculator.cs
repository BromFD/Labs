/// <summary>
/// Калькулятор: набор базовых арифметических операций, подходящих под делегат <see cref="MathOperation"/>.
/// </summary>
class Calculator
{
    /// <summary>
    /// Складывает два числа.
    /// </summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма <paramref name="a"/> и <paramref name="b"/>.</returns>
    public static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Вычитает второе число из первого.
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность <paramref name="a"/> и <paramref name="b"/>.</returns>
    public static int Sub(int a, int b)
    {
        return a - b;
    }

    /// <summary>
    /// Умножает два числа.
    /// </summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение <paramref name="a"/> и <paramref name="b"/>.</returns>
    public static int Mul(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// Выполняет переданную операцию над двумя числами.
    /// </summary>
    /// <param name="a">Первый операнд.</param>
    /// <param name="b">Второй операнд.</param>
    /// <param name="op">Делегат, выполняющий операцию.</param>
    /// <returns>Результат выполнения <paramref name="op"/> для <paramref name="a"/> и <paramref name="b"/>.</returns>
    public static int Calculate(int a, int b, MathOperation op)
    {
        return op(a,b);
    }
}