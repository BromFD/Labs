namespace Labs.Lab4;

public class Triangle
{
    private double? _a;
    private double? _b;
    private double? _c;
    
    public double? A
    {
        get { return _a; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Сторона треугольника " +
                                  "должна быть положительна!");
                _a = null;
            }
            else
            {
                _a = value; 
            }
        }
    }
    public double? B
    {
        get { return _b; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Сторона треугольника " +
                                  "должна быть положительна!");
                _b = null;
            }
            else
            {
                _b = value; 
            }
        }
    }
    public double? C
    {
        get { return _c; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Сторона треугольника " +
                                  "должна быть положительна!");
                _c = null;
            }
            else
            {
                _c = value; 
            }
        }
    }

    public Triangle(
        double? a = null, 
        double? b = null, 
        double? c = null
        )
    {
        Create(a, b, c);
    }

    public Triangle(double[] sides)
    {
        if (sides.Length != 3)
        {
            Console.WriteLine("Массив сторон треугольника " +
                              "содержит не 3 стороны!");
            A = B = C = null;
        }
        else
        {
            Create(sides[0], sides[1], sides[2]);
        }
    }

    private void Create(
        double? a, 
        double? b, 
        double? c
        )
    {
        A = a;
        B = b;
        C = c;
    }

    public bool Exists()
    {
        return !(A >= B + C || B >= A + C ||  C >= A + B)
            && ((A != null && B != null && C != null));
    }

    public static Triangle Input()
    {
        return new Triangle(
            Scanner.GenericListInput<double>(
                " ",
                "Введите стороны треугольника " +
                "через пробел: ",
                "Ошибка ввода треугольника!"
            ).ToArray()
        );
    }

    public static double? operator -(Triangle triangle)
    {
        if (!triangle.Exists())
        {
            return  null;
        }
        double a = triangle.A!.Value;
        double b = triangle.B!.Value;
        double c = triangle.C!.Value;
        double p =
            (a + b + c) / 2;
        
        double S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        return S;
    }

    public static implicit operator double?(Triangle triangle)
    {
        return triangle.A + triangle.B + triangle.C;
    }
    
    public static explicit operator bool(Triangle triangle)
    {
        return triangle.Exists();
    }

    public static bool operator <(Triangle t1, Triangle t2)
    {
        if (!t1.Exists() || !t2.Exists())
        {
            Console.WriteLine("Треугольники невозможно " +
                              "сравнить!");
        }
        return -t1 < -t2;
    }
    
    public static bool operator >(Triangle t1, Triangle t2)
    {
        if (!t1.Exists() || !t2.Exists())
        {
            Console.WriteLine("Треугольники невозможно " +
                              "сравнить!");
        }
        return -t1 > -t2;
    }
    
    public override string ToString()
    {
        double? S = -this;
        double? p = this;
        return $"Треугольник\n" +
               $"Состояние: {((bool)this ? "Существует" 
                   : "Не существует")}\n" +
               $"A: {_a} B: {_b} C: {_c}\n" +
               $"S: {(S == null ? "-" : S)}\n" +
               $"p: {(p == null ? "-" : p)}";
    }
}