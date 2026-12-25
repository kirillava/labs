for (int i = 1; i <= 3; i++)
{
    Console.Write($"Введите x{i}: ");
    double x = double.Parse(Console.ReadLine());
    Console.Write($"Введите y{i}: ");
    double y = double.Parse(Console.ReadLine());
    if (x > 0 && y > 0)
        Console.WriteLine($"Точка A{i}({x}; {y}) лежит в первой четверти.\n");
    else
        Console.WriteLine($"Точка A{i}({x}; {y}) не лежит в первой четверти.\n");
}
