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
        return a * b / GCD(a,b);
    }

    private static int GCD(int a, int b)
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
        return max;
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
        if (denominator == 0)
        {
            throw new DivideByZeroException(
                "Знаменатель не может быть равен 0");
        }
        int gcd = Math.Abs(GCD(nominator, denominator));
        _nominator = (denominator > 0 
        ? nominator : -nominator) / gcd;
        _denominator = Math.Abs(denominator) / gcd;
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
            f1.Nominator * f2.Denominator, 
            f1.Denominator * f2.Nominator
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
            f.Nominator, 
            f.Denominator * i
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

        return Nominator == other.Nominator &&
            Denominator == other.Denominator;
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