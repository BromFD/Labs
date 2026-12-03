class Fraction : ICloneable, IFraction
{
    private int _nominator;
    private int _denominator;
    public int Nominator
    {
        get => _nominator; 
    }
    public int Denominator
    {
        get => _denominator;
    }

    public Fraction(int nominator, int denominator)
    {
        ChangeFraction(nominator, denominator);
    }

    private static int LCM(int a, int b)
    {
        int max = Math.Max(a,b);
        int min = Math.Min(a,b);
        int remainder;
        do
        {
            remainder = max % min;
            max = min;
            min = remainder;
        } while(remainder != 0);
        return a * b / max;
    }

    public object Clone()
    {
        return new Fraction
        (
            _nominator = Nominator,
            _denominator = Denominator
        );
    }

    public void ChangeFraction(int nominator, int denominator)
    {
        _nominator = nominator;
        _denominator = denominator > 0
            ? denominator
            : throw new ArgumentException(
                "Знаменатель не может быть равен 0"
                +" или быть отрицательным!");
    }

    public static Fraction operator +(Fraction f1, Fraction f2)
    {
        int lcm = LCM(f1.Denominator, f2.Denominator);
        int f1Mult = lcm / f1.Denominator;
        int f2Mult = lcm / f2.Denominator;
        return new Fraction(
             f1Mult * f1.Nominator
            + f2Mult * f2.Nominator, 
            lcm
        );
    }

    public static Fraction operator -(Fraction f1, Fraction f2)
    {
        int lcm = LCM(f1.Denominator, f2.Denominator);
        int f1Mult = lcm / f1.Denominator;
        int f2Mult = lcm / f2.Denominator;
        return new Fraction(
            f1Mult * f1.Nominator
            - f2Mult * f2.Nominator, 
            lcm
        );
    }

    public static Fraction operator *(Fraction f1, Fraction f2)
    {
        return new Fraction(
            f1.Nominator * f2.Nominator, 
            f1.Denominator * f2.Denominator
        );
    }

    public static Fraction operator /(Fraction f1, Fraction f2)
    {
        return new Fraction(
            f1.Nominator * f2.Denominator 
            * (f2.Nominator > 0 ? 1 : -1), 
            f1.Denominator * Math.Abs(f2.Nominator)
        );
    }

    public static Fraction operator +(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator + f.Denominator * i, 
            f.Denominator
        );
    }

    public static Fraction operator -(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator - f.Denominator * i, 
            f.Denominator
        );
    }

    public static Fraction operator *(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator * i, 
            f.Denominator
        );
    }

    public static Fraction operator /(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator * (i > 0 ? 1 : -1), 
            f.Denominator * Math.Abs(i)
        );
    }

    public static bool operator ==(Fraction f1, Fraction f2)
    {
        return f1.Nominator == f2.Nominator 
        && f1.Denominator == f2.Denominator;
    }

    public static bool operator !=(Fraction f1, Fraction f2)
    {
        return !(f1 == f2);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Fraction other)
        {
            return false;
        }

        return Nominator == other.Denominator &&
            other.Nominator == Denominator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Nominator, Denominator);
    }

    public override string ToString()
    {
        return $"{Nominator}/{Denominator}";
    }
}