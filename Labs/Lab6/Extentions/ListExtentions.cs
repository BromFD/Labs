using System;

static class ListExtensions
{
    public static int SumEven(this List<int> list)
    {
        return (
            from num in list
            where num % 2 == 0
            select num
        ).Sum();
    }
}