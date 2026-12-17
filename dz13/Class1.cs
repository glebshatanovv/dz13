using System;

// Атрибут можно ставить на класс и повторять несколько раз
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
class DeveloperInfoAttribute : Attribute
{
    public string DeveloperName { get; }
    public string DevelopmentDate { get; }

    // Вариант только с именем
    public DeveloperInfoAttribute(string developerName)
    {
        DeveloperName = developerName;
        DevelopmentDate = "не указана";
    }

    // Вариант с именем и датой
    public DeveloperInfoAttribute(string developerName, string developmentDate)
    {
        DeveloperName = developerName;
        DevelopmentDate = developmentDate;
    }
}

// Атрибут применён дважды для демонстрации AllowMultiple = true
[DeveloperInfo("Имя разработчика")]
[DeveloperInfo("Имя разработчика", "17.12.2026")]
class Rational
{
    private int numerator;
    private int denominator;

    public Rational(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю.");

        this.numerator = numerator;
        this.denominator = denominator;
        Normalize();
    }

    private void Normalize()
    {
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        int gcd = Gcd(Math.Abs(numerator), Math.Abs(denominator));
        numerator /= gcd;
        denominator /= gcd;
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        return a == 0 ? 1 : a;
    }

    public override string ToString()
    {
        return denominator == 1
            ? numerator.ToString()
            : $"{numerator}/{denominator}";
    }

    public override bool Equals(object obj)
    {
        return obj is Rational other
            && numerator == other.numerator
            && denominator == other.denominator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }

    public static bool operator ==(Rational left, Rational right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(Rational left, Rational right)
    {
        return !(left == right);
    }

    public static bool operator <(Rational left, Rational right)
    {
        return (long)left.numerator * right.denominator
             < (long)right.numerator * left.denominator;
    }

    public static bool operator >(Rational left, Rational right)
    {
        return right < left;
    }

    public static bool operator <=(Rational left, Rational right)
    {
        return !(left > right);
    }

    public static bool operator >=(Rational left, Rational right)
    {
        return !(left < right);
    }

    public static Rational operator +(Rational left, Rational right)
    {
        return new Rational(
            left.numerator * right.denominator
                + right.numerator * left.denominator,
            left.denominator * right.denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        return new Rational(
            left.numerator * right.denominator
                - right.numerator * left.denominator,
            left.denominator * right.denominator);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        return new Rational(
            left.numerator * right.numerator,
            left.denominator * right.denominator);
    }

    public static Rational operator /(Rational left, Rational right)
    {
        if (right.numerator == 0)
            throw new DivideByZeroException("Нельзя делить на ноль.");

        return new Rational(
            left.numerator * right.denominator,
            left.denominator * right.numerator);
    }

    public static Rational operator %(Rational left, Rational right)
    {
        Rational quotient = left / right;
        int wholePart =
            (int)((double)quotient.numerator / quotient.denominator);

        return left - new Rational(wholePart, 1) * right;
    }

    public static Rational operator ++(Rational value)
    {
        return new Rational(
            value.numerator + value.denominator,
            value.denominator);
    }

    public static Rational operator --(Rational value)
    {
        return new Rational(
            value.numerator - value.denominator,
            value.denominator);
    }

    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    public static explicit operator int(Rational value)
    {
        return value.numerator / value.denominator;
    }

    public static implicit operator Rational(float value)
    {
        const int precision = 10000;
        return new Rational(
            (int)Math.Round(value * precision),
            precision);
    }

    public static explicit operator float(Rational value)
    {
        return (float)value.numerator / value.denominator;
    }
}

class Program
{
    static void Main()
    {
        Rational first = new Rational(1, 2);
        Rational second = new Rational(1, 3);

        Console.WriteLine($"Первое число: {first}");
        Console.WriteLine($"Второе число: {second}");
        Console.WriteLine($"Сложение: {first + second}");
        Console.WriteLine($"Равны: {first == second}");

        Console.WriteLine("\nСведения об атрибуте Rational:");

        object[] attributes =
            typeof(Rational).GetCustomAttributes(
                typeof(DeveloperInfoAttribute),
                false);

        foreach (DeveloperInfoAttribute attribute in attributes)
        {
            Console.WriteLine("Разработчик: " + attribute.DeveloperName);
            Console.WriteLine("Дата разработки: " + attribute.DevelopmentDate);
            Console.WriteLine();
        }
    }
}