/// <summary>
/// Расширяющие методы для <see cref="string"/>.
/// </summary>
static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом (читается одинаково слева направо и справа налево). Регистр символов учитывается, пустая строка палиндромом не считается.
    /// </summary>
    /// <param name="str">Проверяемая строка.</param>
    /// <returns><c>true</c>, если строка является палиндромом; иначе <c>false</c>.</returns>
    public static bool IsPalindrome(this string str)
    {
        if (str.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < str.Length / 2 + 1; i++)
        {
            if (str[i] != str[^(i+1)])
            {
                return false;
            }
        }
        return true;
    }
}                                       