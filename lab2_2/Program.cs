Console.Write("Введите x: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите y: ");
double y = Convert.ToDouble(Console.ReadLine());
if (x > 0 && y < 0)
    {
        Console.WriteLine("Точка находится в четвертой четверти");
    }
else
    {
        Console.WriteLine("Точка не находится в четвертой четверти");
    }
