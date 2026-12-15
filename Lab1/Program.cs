using System.Numerics;

// Лабораторная работа №1 (Вариант 1)
Console.WriteLine("Выберите действие:");
Console.WriteLine("1 - Вычислить факториал");
Console.WriteLine("2 - Последовательность Фибоначчи");
Console.WriteLine("3 - Вычислить функцию по варианту");
Console.WriteLine("4 - Ряд Тейлора для sin(x)");
Console.Write("Ваш выбор: ");

string? choice = Console.ReadLine();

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
        Console.WriteLine("Задание 3 (в разработке)");
        break;
    case "4":
        Console.WriteLine("Задание 4 (в разработке)");
        break;
    default:
        Console.WriteLine("Недопустимый выбор!");
        break;
}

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
