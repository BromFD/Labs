/// <summary>
/// Вспомогательный класс для работы с мяукающими объектами.
/// </summary>
class MeowableHelper
{
    /// <summary>
    /// Вызывает мяуканье у каждого объекта из набора.
    /// </summary>
    /// <param name="mewers">Набор мяукающих объектов.</param>
    public static void GetMeows(IEnumerable<IMeowable> mewers)
    {
        foreach (IMeowable mewer in mewers)
        {
            mewer.Meow();
        };
    }
}