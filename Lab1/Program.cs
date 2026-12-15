using System.Globalization;
using System.Numerics;

// Лабораторная работа №1 (Вариант 1)
Console.WriteLine("Выберите действие:");
Console.WriteLine("1 - Вычислить факториал");
Console.WriteLine("2 - Последовательность Фибоначчи");
Console.WriteLine("3 - Вычислить функцию по варианту");
Console.WriteLine("4 - Ряд Тейлора для sin(x)");
Console.Write("Ваш выбор: ");

string? choice = Console.ReadLine()?.Trim();

switch (choice)
{
    case "1":
        Console.Write("Введите неотрицательное целое число n: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
            Console.WriteLine($"{n}! = {Factorial(n)}");
        else
            Console.WriteLine("Ошибка: введите неотрицательное целое число.");
        break;
    case "2":
        Console.Write("Введите неотрицательное целое число n: ");
        if (int.TryParse(Console.ReadLine(), out int nFib) && nFib >= 0)
        {
            if (nFib > 1000)
            {
                Console.Write("Большое значение n может замедлить вывод. Продолжить? (да/нет): ");
                string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (answer != "да" && answer != "yes" && answer != "y")
                {
                    Console.WriteLine("Отмена выполнения.");
                    break;
                }
            }

            BigInteger[] fibonacci = GetFibonacci(nFib);
            Console.WriteLine("Последовательность Фибоначчи: " + string.Join(", ", fibonacci));
        }
        else
        {
            Console.WriteLine("Ошибка: введите неотрицательное целое число.");
        }
        break;
    case "3":
        Console.Write("Введите вещественное число x: ");
        if (TryParseDouble(Console.ReadLine(), out double xFunc))
        {
            double result = CalculateFunction(xFunc);
            if (double.IsNaN(result) || double.IsInfinity(result))
                Console.WriteLine("Ошибка: функция не определена при данном значении x.");
            else
                Console.WriteLine($"Результат функции: {result}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено не число.");
        }
        break;
    case "4":
        Console.Write("Введите угол x (в радианах) для ряда Тейлора: ");
        if (TryParseDouble(Console.ReadLine(), out double xTaylor))
        {
            const double epsilon = 1e-6;
            var (taylorSum, termsCount) = TaylorSin(xTaylor, epsilon);
            double mathSin = Math.Sin(xTaylor);

            Console.WriteLine($"Сумма ряда Тейлора: {taylorSum}");
            Console.WriteLine($"Math.Sin({xTaylor}): {mathSin}");
            Console.WriteLine($"Разница: {Math.Abs(taylorSum - mathSin)}");
            Console.WriteLine($"Количество просуммированных членов: {termsCount}");
        }
        else
        {
            Console.WriteLine("Ошибка: введено не число.");
        }
        break;
    default:
        Console.WriteLine("Недопустимый выбор!");
        break;
}

if (!Console.IsInputRedirected)
    Console.ReadKey();

static BigInteger Factorial(int n)
{
    BigInteger result = 1;
    for (int i = 2; i <= n; i++)
        result *= i;
    return result;
}

static BigInteger[] GetFibonacci(int n)
{
    BigInteger[] sequence = new BigInteger[n + 1];
    BigInteger a = 0, b = 1;

    for (int i = 0; i <= n; i++)
    {
        sequence[i] = a;
        (a, b) = (b, a + b);
    }

    return sequence;
}

static bool TryParseDouble(string? input, out double value)
{
    value = 0;
    if (string.IsNullOrWhiteSpace(input))
        return false;

    string normalized = input.Trim().Replace(',', '.');
    return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value);
}

static double CalculateFunction(double x)
{
    // Вариант 1: sqrt(ln(4/3)) + (x + 9/7) - exp(sin(1.3*x - 0.7))
    double lnValue = Math.Log(4.0 / 3.0);
    if (lnValue < 0)
        return double.NaN;

    double sqrtPart = Math.Sqrt(lnValue);
    double linearPart = x + 9.0 / 7.0;
    double expPart = Math.Exp(Math.Sin(1.3 * x - 0.7));
    return sqrtPart + linearPart - expPart;
}

static (double Sum, int TermsCount) TaylorSin(double x, double epsilon = 1e-6)
{
    // Приводим x к [-pi, pi], чтобы избежать потери точности при больших значениях x
    double xReduced = Math.IEEERemainder(x, 2.0 * Math.PI);

    double sum = 0.0;
    int termsCount = 0;
    int k = 0;

    while (true)
    {
        int power = 2 * k + 1;
        double sign = (k % 2 == 0) ? 1.0 : -1.0;
        double term = sign * Math.Pow(xReduced, power) / (double)Factorial(power);

        if (Math.Abs(term) <= epsilon)
            break;

        sum += term;
        termsCount++;
        k++;
    }

    return (sum, termsCount);
}
