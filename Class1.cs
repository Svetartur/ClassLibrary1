using System;

namespace MyDLib
{
    public class Class1
    {
        public static void ShowMessage(string text)
        {
            Console.WriteLine("***************************");
            Console.WriteLine(text);
            Console.WriteLine("***************************");
        }

        public static long Factorial(int n) => (n <= 1) ? 1 : n * Factorial(n - 1);

        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++) if (n % i == 0) return false;
            return true;
        }

        public static bool IsEven(int n) => n % 2 == 0;
    }

    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }

        public Fraction(int num, int den)
        {
            Numerator = num;
            Denominator = den != 0 ? den : 1;
        }

        public void Print() => Console.WriteLine($"Дріб: {Numerator}/{Denominator}");
    }
}