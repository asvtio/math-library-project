using System;
using MathLibrary1; 

namespace MathLibrary.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация работы MathLibrary.dll");
            Console.WriteLine("Версия 2.0 - Расширенный функционал");

            DemonstrateBasicOperations();

            DemonstratePrimeCheck();

            DemonstratePower();

            DemonstrateFactorial();

            DemonstrateQuadraticEquations();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateBasicOperations()
        {
            Console.WriteLine("Базовые арифметические операции");
            double x = 10, y = 4;

            Console.WriteLine($"Числа: x = {x}, y = {y}");
            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");

            try
            {
                Console.WriteLine("Попытка деления на ноль: 10 / 0");
                double result = Calculator.Divide(10, 0);
                Console.WriteLine($"Результат: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void DemonstratePrimeCheck()
        {
            Console.WriteLine("Проверка чисел на простоту");
            int[] testNumbers = { 2, 3, 4, 17, 19, 20, 97, 100 };

            foreach (int num in testNumbers)
            {
                bool isPrime = Calculator.IsPrime(num);
                Console.WriteLine($"Число {num} простое? {isPrime}");
            }
            Console.WriteLine();
        }

        static void DemonstratePower()
        {
            Console.WriteLine("Возведение в степень");
            Console.WriteLine($"2 в степени 3 = {Calculator.Power(2, 3)}");
            Console.WriteLine($"5 в степени 2 = {Calculator.Power(5, 2)}");
            Console.WriteLine($"10 в степени 0 = {Calculator.Power(10, 0)}");
            Console.WriteLine($"4 в степени 0.5 (квадратный корень) = {Calculator.Power(4, 0.5)}");
            Console.WriteLine($"2 в степени -1 = {Calculator.Power(2, -1)}");
            Console.WriteLine();
        }

        static void DemonstrateFactorial()
        {
            Console.WriteLine("Вычисление факториала");
            int[] testFactorials = { 0, 1, 2, 3, 4, 5, 10 };

            foreach (int n in testFactorials)
            {
                try
                {
                    Console.WriteLine($"{n}! = {Calculator.Factorial(n)}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка для {n}: {ex.Message}");
                }
            }

            try
            {
                Console.WriteLine("Попытка вычислить факториал (-5)");
                Calculator.Factorial(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void DemonstrateQuadraticEquations()
        {
            Console.WriteLine("Решение квадратных уравнений ax² + bx + c = 0");

            var testCases = new (double a, double b, double c, string description)[]
            {
                (1, -3, 2, "Два корня: x² - 3x + 2 = 0"),
                (1, -2, 1, "Один корень: x² - 2x + 1 = 0"),
                (1, 0, -4, "Два корня: x² - 4 = 0"),
                (1, 0, 4, "Нет корней: x² + 4 = 0"),
                (0, 2, -4, "Линейное: 2x - 4 = 0"),
                (0, 0, 5, "Нет решения: 5 = 0")
            };

            foreach (var test in testCases)
            {
                Console.WriteLine($"{test.description}");
                Console.WriteLine($"Уравнение: {test.a}x² + {test.b}x + {test.c} = 0");

                bool hasRoots = Calculator.SolveQuadratic(test.a, test.b, test.c, out double? x1, out double? x2);

                if (hasRoots)
                {
                    if (Math.Abs(x1.Value - x2.Value) < double.Epsilon)
                        Console.WriteLine($"Один корень: x = {x1:F4}");
                    else
                        Console.WriteLine($"Корни: x1 = {x1:F4}, x2 = {x2:F4}");
                }
                else
                {
                    Console.WriteLine("Действительных корней нет");
                }
            }
        }
    }
}