double a = 2.0, b = 4.0;
Console.Write("Введите шаг h: ");
double h = double.Parse(Console.ReadLine());
Console.WriteLine("\n x\t\t y");
Console.WriteLine("------------------------");
for (double x = a; x <= b + 1e-9; x += h)
{
    double y = Math.Pow(2, x) - 2 * Math.Pow(x, 2) - 1;
    Console.WriteLine($"{x,6:F2}\t\t{y,8:F4}");
}