namespace Labs;
using System.Collections;

public class EnumerableHelper
{
    public static void Show<T>(IEnumerable<T> 
        enumerable, string separator)
    {
        Console.WriteLine(string.Join(separator, enumerable)); 
    }
    public static string String<T>(IEnumerable<T> 
        enumerable, string separator)
    {
        return string.Join(separator, enumerable); 
    }

    public static IEnumerable<T> Where<T>(
        IEnumerable<T> collection,
        Func<T, bool> condition,
        bool take = true)
    {
        IEnumerable<T> newCollection = [];

        foreach (T element in collection)
        {
            if (condition(element) == take)
            {
                newCollection = newCollection.Append(element);
            }
        }
        return newCollection;
    }
}