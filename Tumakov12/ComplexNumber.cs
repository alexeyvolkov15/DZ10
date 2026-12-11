namespace DZ10.Tumakov12;

internal sealed class ComplexNumber : IEquatable<ComplexNumber>
{
    private readonly double real;
    private readonly double imaginary;

    public ComplexNumber(double real, double imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(left.real + right.real, left.imaginary + right.imaginary);
    }

    public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(left.real - right.real, left.imaginary - right.imaginary);
    }

    public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(left.real * right.real - left.imaginary * right.imaginary,
                                 left.real * right.imaginary + left.imaginary * right.real);
    }

    public bool Equals(ComplexNumber? other)
    {
        return other is not null && real.Equals(other.real) && imaginary.Equals(other.imaginary);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ComplexNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(real, imaginary);
    }

    public static bool operator ==(ComplexNumber? left, ComplexNumber? right)
    {
        return object.Equals(left, right);
    }

    public static bool operator !=(ComplexNumber? left, ComplexNumber? right)
    {
        return !(left == right);
    }

    public override string ToString()
    {
        string sign = imaginary < 0 ? "-" : "+";
        return $"{real} {sign} {Math.Abs(imaginary)}i";
    }
}
