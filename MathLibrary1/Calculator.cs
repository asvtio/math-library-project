using System;

namespace MathLibrary1
{
   
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        
        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }
            return a / b;
        }

        // Оптимизированный метод IsPrime

        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;


            // Проверка только нечетных делителей до квадратного корня
            int limit = (int)Math.Sqrt(number);
            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }
      

       

        public static double Power(double number, double power)
        {
            return Math.Pow(number, power);
        }

        /// <summary>
        /// Вычисляет факториал числа.
        /// </summary>
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа n</returns>
        /// <exception cref="ArgumentException">Выбрасывается при отрицательном аргументе</exception>
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал отрицательного числа не определен.", nameof(n));

            if (n > 20)
                throw new OverflowException($"Факториал {n} превышает максимальное значение для типа long.");

            if (n <= 1) return 1;

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                checked { result *= i; }
            }
            return result;
        }

        /// <param name="a">Коэффициент a</param>
        /// <param name="b">Коэффициент b</param>
        /// <param name="c">Коэффициент c</param>
        /// <param name="x1">Первый корень (или null, если нет действительных корней)</param>
        /// <param name="x2">Второй корень (или null, если нет действительных корней)</param>
        /// <returns>true, если уравнение имеет действительные корни, иначе false</returns>
        // Оптимизация для частого случая в SolveQuadratic
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            // Проверка на бесконечные значения (из extended-math)
            if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(c))
                throw new ArgumentException("Коэффициенты не могут быть бесконечными");

            // Проверка на NaN (из extended-math)
            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c))
                throw new ArgumentException("Коэффициенты не могут быть NaN");

            // Быстрая проверка для линейного случая (из performance)
            if (Math.Abs(a) < double.Epsilon)
            {
                if (Math.Abs(b) < double.Epsilon)
                    return false;
                x1 = -c / b;
                x2 = x1;
                return true;
            }

            // Кэширование значения для повторного использования (из performance)
            double twoA = 2 * a;
            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
                return false;

            double sqrtDiscriminant = Math.Sqrt(discriminant);

            if (Math.Abs(discriminant) < double.Epsilon)
            {
                x1 = -b / twoA;
                x2 = x1;
            }
            else
            {
                x1 = (-b - sqrtDiscriminant) / twoA;
                x2 = (-b + sqrtDiscriminant) / twoA;
            }
            return true;
        }
        // Разбиение сложного метода на вспомогательные
        private static double CalculateDiscriminant(double a, double b, double c)
        {
            return b * b - 4 * a * c;
        }
        private static bool CalculateRoots(double a, double b, double discriminant,
                                            out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (Math.Abs(discriminant) < double.Epsilon)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }

            double sqrtD = Math.Sqrt(discriminant);
            x1 = (-b - sqrtD) / (2 * a);
            x2 = (-b + sqrtD) / (2 * a);
            return true;
        }
        /// <summary>
        /// Вычисляет площадь круга по радиусу
        /// </summary>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным", nameof(radius));

            return Math.PI * radius * radius;
        }

        /// <summary>
        /// Конвертирует температуру из Цельсия в Фаренгейт
        /// </summary>
        public static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        /// <summary>
        /// Конвертирует температуру из Фаренгейта в Цельсий
        /// </summary>
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        /// <summary>
        /// Вычисляет гипотенузу прямоугольного треугольника
        /// </summary>
        public static double Hypotenuse(double a, double b)
        {
            if (a < 0 || b < 0)
                throw new ArgumentException("Катеты не могут быть отрицательными");

            return Math.Sqrt(a * a + b * b);
        }

    }
}
    
