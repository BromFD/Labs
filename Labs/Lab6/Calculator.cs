class Calculator
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Sub(int a, int b)
    {
        return a - b;
    }

    public static int Mul(int a, int b)
    {
        return a * b;
    }

    public static int Calculate(int a, int b, MathOperation op)
    {
        return op(a,b);
    }
}