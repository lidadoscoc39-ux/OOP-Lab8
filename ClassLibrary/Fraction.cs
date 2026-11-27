using System;

namespace ClassLibrary
{
    public class Fraction
    {
        private int numerator;  
        private int denominator;

        public int Numerator
        {
            get => numerator;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Numerator), "Чисельник натурального дробу повинен бути більшим за 0.");
                numerator = value;
                Reduce();
            }
        }

        public int Denominator
        {
            get => denominator;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Denominator), "Знаменник дробу повинен бути більшим за 0.");
                denominator = value;
                Reduce();
            }
        }

        public Fraction()
        {
            numerator = 1;
            denominator = 1;
        }

        public Fraction(int numerator)
        {
            if (numerator <= 0)
                throw new ArgumentOutOfRangeException(nameof(numerator), "Чисельник натурального дробу повинен бути більшим за 0.");

            this.numerator = numerator;
            this.denominator = 1;
            Reduce();
        }

        public Fraction(int numerator, int denominator)
        {
            if (numerator <= 0)
                throw new ArgumentOutOfRangeException(nameof(numerator), "Чисельник натурального дробу повинен бути більшим за 0.");
            if (denominator <= 0)
                throw new ArgumentOutOfRangeException(nameof(denominator), "Знаменник дробу повинен бути більшим за 0.");

            this.numerator = numerator;
            this.denominator = denominator;
            Reduce();
        }

        public Fraction(Fraction other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            numerator = other.numerator;
            denominator = other.denominator;
        }

        private static int Gcd(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        public void Reduce()
        {
            int gcd = Gcd(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;
        }

        public static Fraction operator +(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            return new Fraction(f.numerator, f.denominator);
        }

        public static Fraction operator -(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            throw new InvalidOperationException("Унарний мінус для натурального дробу призводить до від'ємного значення.");
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = checked(a.numerator * b.denominator + b.numerator * a.denominator);
            int den = checked(a.denominator * b.denominator);
            return new Fraction(num, den);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = checked(a.numerator * b.denominator - b.numerator * a.denominator);
            if (num <= 0)
                throw new InvalidOperationException("Різниця натуральних дробів не є додатним натуральним дробом.");
            int den = checked(a.denominator * b.denominator);
            return new Fraction(num, den);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = checked(a.numerator * b.numerator);
            int den = checked(a.denominator * b.denominator);
            return new Fraction(num, den);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (a == null || b == null) throw new ArgumentNullException();
            int num = checked(a.numerator * b.denominator);
            int den = checked(a.denominator * b.numerator);
            return new Fraction(num, den);
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return false;
            if (a is null || b is null) return false;
            return (long)a.numerator * b.denominator > (long)b.numerator * a.denominator;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return false;
            if (a is null || b is null) return false;
            return (long)a.numerator * b.denominator < (long)b.numerator * a.denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return a > b || a == b;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return a < b || a == b;
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return (long)a.numerator * b.denominator == (long)b.numerator * a.denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public static explicit operator double(Fraction f)
        {
            if (f == null) throw new ArgumentNullException(nameof(f));
            return (double)f.numerator / f.denominator;
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }
}