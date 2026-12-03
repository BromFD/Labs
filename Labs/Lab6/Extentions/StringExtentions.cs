using System;

static class StringExtensions
{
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