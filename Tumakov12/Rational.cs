using System.Numerics;

namespace DZ10.Tumakov12;

internal sealed class Rational : IEquatable<Rational>
{
    private readonly BigInteger numerator;
    private readonly BigInteger denominator;

    public Rational(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
            throw new DivideByZeroException("Знаменатель не может быть нулём.");

        BigInteger divisor = BigInteger.GreatestCommonDivisor(numerator, denominator);
        if (denominator.Sign < 0)
            divisor = -divisor;

        this.numerator = numerator / divisor;
        this.denominator = denominator / divisor;
    }

    public bool Equals(Rational? other)
    {
        return other is not null && numerator == other.numerator && denominator == other.denominator;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Rational);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }

    public static bool operator ==(Rational? left, Rational? right)
    {
        return object.Equals(left, right);
    }

    public static bool operator !=(Rational? left, Rational? right)
    {
        return !(left == right);
    }

    public static bool operator <(Rational left, Rational right)
    {
        return left.numerator * right.denominator < right.numerator * left.denominator;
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
        return new Rational(left.numerator * right.denominator + right.numerator * left.denominator,
                            left.denominator * right.denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        return new Rational(left.numerator * right.denominator - right.numerator * left.denominator,
                            left.denominator * right.denominator);
    }

    public static Rational operator ++(Rational value)
    {
        return new Rational(value.numerator + value.denominator, value.denominator);
    }

    public static Rational operator --(Rational value)
    {
        return new Rational(value.numerator - value.denominator, value.denominator);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        return new Rational(left.numerator * right.numerator, left.denominator * right.denominator);
    }

    public static Rational operator /(Rational left, Rational right)
    {
        return new Rational(left.numerator * right.denominator, left.denominator * right.numerator);
    }

    public static Rational operator %(Rational left, Rational right)
    {
        Rational quotient = left / right;
        BigInteger wholePart = quotient.numerator / quotient.denominator;
        return left - new Rational(wholePart, 1) * right;
    }

    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    public static explicit operator int(Rational value)
    {
        return (int)(value.numerator / value.denominator);
    }

    public static explicit operator Rational(float value)
    {
        if (!float.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value), "Ожидается конечное число.");

        int bits = BitConverter.SingleToInt32Bits(value);
        int exponent = (bits >> 23) & 255;
        int mantissa = bits & 0x7FFFFF;
        if (exponent != 0)
            mantissa |= 1 << 23;
        if (bits < 0)
            mantissa = -mantissa;

        int power = Math.Max(exponent, 1) - 150;
        return power >= 0
            ? new Rational((BigInteger)mantissa << power, 1)
            : new Rational(mantissa, BigInteger.One << -power);
    }

    public static explicit operator float(Rational value)
    {
        BigInteger absoluteNumerator = BigInteger.Abs(value.numerator);
        int numeratorShift = (int)Math.Max(0, absoluteNumerator.GetBitLength() - 53);
        int denominatorShift = (int)Math.Max(0, value.denominator.GetBitLength() - 53);
        double scaledNumerator = (double)(absoluteNumerator >> numeratorShift);
        double scaledDenominator = (double)(value.denominator >> denominatorShift);
        double result = Math.ScaleB(scaledNumerator / scaledDenominator, numeratorShift - denominatorShift);
        return (float)(value.numerator.Sign * result);
    }
}
