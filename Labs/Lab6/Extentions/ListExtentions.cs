/// <summary>
/// Расширяющие методы для <see cref="List{T}"/> целых чисел.
/// </summary>
/// 
static class ListExtensions
{
    /// <summary>
    /// Вычисляет сумму только чётных чисел списка.
    /// </summary>
    /// <param name="list">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов списка (0, если чётных элементов нет).</returns>
    public static int SumEven(this List<int> list)
    {
        return (
            from num in list
            where num % 2 == 0
            select num
        ).Sum();
    }
}