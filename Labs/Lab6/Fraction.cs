/// <summary>
/// Обыкновенная дробь. Хранится в сокращённом виде, знаменатель всегда положителен, а знак дроби хранится в числителе. Арифметические операции возвращают новую дробь и не изменяют исходные.
/// </summary>
class Fraction : ICloneable, IFraction
{
    /// <summary>
    /// Числитель дроби.
    /// </summary>
    private int _nominator;
    /// <summary>
    /// Знаменатель дроби (всегда положительный).
    /// </summary>
    private int _denominator;
    /// <summary>
    /// Числитель дроби (только чтение).
    /// </summary>
    public int Nominator
    {
        get => _nominator; 
    }
    /// <summary>
    /// Знаменатель дроби (только чтение).
    /// </summary>
    public int Denominator
    {
        get => _denominator;
    }

    /// <summary>
    /// Создаёт дробь с указанными числителем и знаменателем. Дробь сокращается, отрицательный знаменатель переносится в числитель.
    /// </summary>
    /// <param name="nominator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
    public Fraction(int nominator, int denominator)
    {
        ChangeFraction(nominator, denominator);
    }

    /// <summary>
    /// Вычисляет наименьшее общее кратное двух чисел через их наибольший общий делитель.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Наименьшее общее кратное <paramref name="a"/> и <paramref name="b"/>.</returns>
    private static int LCM(int a, int b)
    {
        return a * b / GCD(a,b);
    }

    /// <summary>
    /// Вычисляет наибольший общий делитель двух чисел по алгоритму Евклида.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Наибольший общий делитель <paramref name="a"/> и <paramref name="b"/>.</returns>
    /// <remarks>
    /// Если среди аргументов есть отрицательное число, результат может быть отрицательным, поэтому вызывающий код берёт его по модулю.
    /// </remarks>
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

    /// <summary>
    /// Создаёт копию дроби: новый объект с теми же значениями числителя и знаменателя.
    /// </summary>
    /// <returns>Новая дробь, равная исходной.</returns>
    public object Clone()
    {
        return new Fraction
        (
            _nominator = Nominator,
            _denominator = Denominator
        );
    }

    /// <summary>
    /// Устанавливает новые числитель и знаменатель. Дробь сокращается, отрицательный знаменатель переносится в числитель.
    /// </summary>
    /// <param name="nominator">Новый числитель.</param>
    /// <param name="denominator">Новый знаменатель.</param>
    /// <exception cref="DivideByZeroException">Если знаменатель равен нулю.</exception>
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

    /// <summary>
    /// Складывает две дроби (через наименьший общий знаменатель).
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns>Новая дробь — сумма <paramref name="f1"/> и <paramref name="f2"/>.</returns>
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

    /// <summary>
    /// Вычитает из первой дроби вторую (через наименьший общий знаменатель).
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns>Новая дробь — разность <paramref name="f1"/> и <paramref name="f2"/>.</returns>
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

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns>Новая дробь — произведение <paramref name="f1"/> и <paramref name="f2"/>.</returns>
    public static Fraction operator *(Fraction f1, Fraction f2)
    {
        return new Fraction(
            f1.Nominator * f2.Nominator, 
            f1.Denominator * f2.Denominator
        );
    }

    /// <summary>
    /// Делит первую дробь на вторую.
    /// </summary>
    /// <param name="f1">Делимое.</param>
    /// <param name="f2">Делитель.</param>
    /// <returns>Новая дробь — частное <paramref name="f1"/> и <paramref name="f2"/>.</returns>
    /// <exception cref="DivideByZeroException">Если делитель равен нулю.</exception>
    public static Fraction operator /(Fraction f1, Fraction f2)
    {
        return new Fraction(
            f1.Nominator * f2.Denominator, 
            f1.Denominator * f2.Nominator
        );
    }

    /// <summary>
    /// Прибавляет к дроби целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="i">Целое число.</param>
    /// <returns>Новая дробь — сумма <paramref name="f"/> и <paramref name="i"/>.</returns>
    public static Fraction operator +(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator + f.Denominator * i, 
            f.Denominator
        );
    }

    /// <summary>
    /// Вычитает из дроби целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="i">Целое число.</param>
    /// <returns>Новая дробь — разность <paramref name="f"/> и <paramref name="i"/>.</returns>
    public static Fraction operator -(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator - f.Denominator * i, 
            f.Denominator
        );
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="i">Целое число.</param>
    /// <returns>Новая дробь — произведение <paramref name="f"/> и <paramref name="i"/>.</returns>
    public static Fraction operator *(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator * i, 
            f.Denominator
        );
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    /// <param name="f">Делимое (дробь).</param>
    /// <param name="i">Делитель (целое число).</param>
    /// <returns>Новая дробь — частное <paramref name="f"/> и <paramref name="i"/>.</returns>
    /// <exception cref="DivideByZeroException">Если <paramref name="i"/> равно нулю.</exception>
    public static Fraction operator /(Fraction f, int i)
    {
        return new Fraction(
            f.Nominator, 
            f.Denominator * i
        );
    }

    /// <summary>
    /// Сравнивает две дроби по состоянию: они равны, если совпадают числители и знаменатели.
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns><c>true</c>, если дроби равны; иначе <c>false</c>.</returns>
    public static bool operator ==(Fraction f1, Fraction f2)
    {
        return f1.Nominator == f2.Nominator 
        && f1.Denominator == f2.Denominator;
    }

    /// <summary>
    /// Проверяет, что две дроби не равны (см. <see cref="op_Equality"/>).
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns><c>true</c>, если дроби не равны; иначе <c>false</c>.</returns>
    public static bool operator !=(Fraction f1, Fraction f2)
    {
        return !(f1 == f2);
    }

    /// <summary>
    /// Сравнивает дробь с объектом по состоянию: дроби равны, если совпадают числители и знаменатели.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns><c>true</c>, если <paramref name="obj"/> — равная дробь; иначе <c>false</c>.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not Fraction other)
        {
            return false;
        }

        return Nominator == other.Nominator &&
            Denominator == other.Denominator;
    }

    /// <summary>
    /// Возвращает хэш-код дроби, согласованный с <see cref="Equals(object?)"/>.
    /// </summary>
    /// <returns>Хэш-код, вычисленный по числителю и знаменателю.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(Nominator, Denominator);
    }

    /// <summary>
    /// Возвращает строковое представление дроби.
    /// </summary>
    /// <returns>Строка вида «числитель/знаменатель».</returns>
    public override string ToString()
    {
        return $"{Nominator}/{Denominator}";
    }
}