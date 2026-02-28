# MathLibrary

Библиотека математических функций на C# для .NET приложений.

## Описание

MathLibrary предоставляет набор статических методов для выполнения различных математических операций. Библиотека разработана с акцентом на надежность, обработку ошибок и простоту использования.

## Состав библиотеки

### 1. Базовые арифметические операции
- `Add(double a, double b)` – сложение двух чисел
- `Subtract(double a, double b)` – вычитание двух чисел
- `Multiply(double a, double b)` – умножение двух чисел
- `Divide(double a, double b)` – деление двух чисел (с защитой от деления на ноль)

### 2. Теория чисел
- `IsPrime(int number)` – проверка числа на простоту

### 3. Расширенные математические функции
- `Power(double number, double power)` – возведение числа в степень
- `Factorial(int n)` – вычисление факториала числа (с проверкой на переполнение)

### 4. Алгебра
- `SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)` – решение квадратного уравнения ax² + bx + c = 0

## Примеры использования

### Базовые операции

```csharp
using MathLibrary;

double sum = Calculator.Add(10, 5); 

double difference = Calculator.Subtract(10, 5); 

double product = Calculator.Multiply(10, 5); 

double quotient = Calculator.Divide(10, 5); 