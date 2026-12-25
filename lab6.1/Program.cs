int sum(int n)
{
    return n / 10 + n % 10;
}
Console.Write("Введите число a: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Введите число b: ");
int b = int.Parse(Console.ReadLine());
Console.WriteLine("Сумма цифр: " + (sum(a) + sum(b)));
