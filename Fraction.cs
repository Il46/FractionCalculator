using System;

namespace FractionCalculator
{
    public class Fraction : IEquatable<Fraction>, IComparable<Fraction>
    {
        private int numerator;
        private int denominator;

        public int Numerator => numerator;
        public int Denominator => denominator;

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю!");

            this.numerator = numerator;
            this.denominator = denominator;

            Simplify();
        }

        private static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        public void Simplify()
        {
            if (numerator == 0)
            {
                denominator = 1;
                return;
            }

            int gcd = GCD(numerator, denominator);

            if (gcd != 0)
            {
                numerator /= gcd;
                denominator /= gcd;
            }

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        public Fraction Add(Fraction other)
        {
            return new Fraction(
                numerator * other.denominator + other.numerator * denominator,
                denominator * other.denominator
            );
        }

        public Fraction Subtract(Fraction other)
        {
            return new Fraction(
                numerator * other.denominator - other.numerator * denominator,
                denominator * other.denominator
            );
        }

        public Fraction Multiply(Fraction other)
        {
            return new Fraction(
                numerator * other.numerator,
                denominator * other.denominator
            );
        }

        public Fraction Divide(Fraction other)
        {
            if (other.numerator == 0)
                throw new DivideByZeroException("Делить на ноль нельзя!");

            return new Fraction(
                numerator * other.denominator,
                denominator * other.numerator
            );
        }

        public int Compare(Fraction other)
        {
            long left = (long)numerator * other.denominator;
            long right = (long)other.numerator * denominator;

            return left.CompareTo(right);
        }

        public int CompareTo(Fraction? other)
        {
            if (other is null) return 1;
            return Compare(other);
        }

        public string ToMixedNumber()
        {
            int whole = numerator / denominator;
            int remainder = Math.Abs(numerator % denominator);

            if (remainder == 0)
                return whole.ToString();

            if (whole == 0)
                return $"{numerator}/{denominator}";

            return $"{whole} {remainder}/{denominator}";
        }

        public double ToDecimal()
        {
            return (double)numerator / denominator;
        }

        public Fraction Power(int exponent)
        {
            if (exponent == 0)
                return new Fraction(1, 1);

            if (exponent < 0)
            {
                if (numerator == 0)
                    throw new DivideByZeroException("Невозможно возвести ноль в отрицательную степень!");

                int absExp = Math.Abs(exponent);
                return new Fraction(
                    (int)Math.Pow(denominator, absExp),
                    (int)Math.Pow(numerator, absExp)
                );
            }

            return new Fraction(
                (int)Math.Pow(numerator, exponent),
                (int)Math.Pow(denominator, exponent)
            );
        }

        public Fraction Reciprocal()
        {
            if (numerator == 0)
                throw new DivideByZeroException("У нулевой дроби нет обратной!");

            return new Fraction(denominator, numerator);
        }

        public bool IsProper()
        {
            return Math.Abs(numerator) < Math.Abs(denominator);
        }

        public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);
        public static Fraction operator -(Fraction a, Fraction b) => a.Subtract(b);
        public static Fraction operator *(Fraction a, Fraction b) => a.Multiply(b);
        public static Fraction operator /(Fraction a, Fraction b) => a.Divide(b);

        public static bool operator ==(Fraction? a, Fraction? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Compare(b) == 0;
        }

        public static bool operator !=(Fraction? a, Fraction? b) => !(a == b);

        public static bool operator >(Fraction a, Fraction b) => a.Compare(b) > 0;
        public static bool operator <(Fraction a, Fraction b) => a.Compare(b) < 0;
        public static bool operator >=(Fraction a, Fraction b) => a.Compare(b) >= 0;
        public static bool operator <=(Fraction a, Fraction b) => a.Compare(b) <= 0;

        public bool Equals(Fraction? other)
        {
            if (other is null) return false;
            return Compare(other) == 0;
        }

        public override bool Equals(object? obj) => Equals(obj as Fraction);

        public override int GetHashCode() => HashCode.Combine(numerator, denominator);

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }
}
