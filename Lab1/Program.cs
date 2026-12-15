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
        Console.WriteLine("Задание 2 (в разработке)");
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
