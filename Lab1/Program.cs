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
        Console.WriteLine("Задание 1 (в разработке)");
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
