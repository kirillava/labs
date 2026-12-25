Console.Write("Введите строку: ");
string str = Console.ReadLine();
if (str.Length > 2)
{
    str = str.Remove(1, str.Length - 2);
}
Console.WriteLine($"Результат: {str}");
