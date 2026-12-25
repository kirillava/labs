bool prostoe(int number)
{
    if (number < 2) return false;
    for (int i = 2; i < number; i++)
    {
        if (number % i == 0) return false;
    }
    return true;
}
string CleanSpaces(string text)
{
    int lastDot = text.LastIndexOf('.');
    if (lastDot != -1)
    {
        text = text.Substring(0, lastDot + 1) + text.Substring(lastDot + 1).TrimEnd(' ');
    }
    string result = "";
    string probely = "([{«\"";
    int spaceCount = 0;
    for (int i = 0; i < text.Length; i++)
    {
        char current = text[i];
        if (current == ' ')
        {
            if (result.Length > 0 && probely.Contains(result[result.Length - 1]))
                continue;

            spaceCount++;
            if (spaceCount <= 2) result += current;
        }
        else
        {
            spaceCount = 0;
            result += current;
        }
    }
    return result;
}
Console.Write("Введите число: ");
int num = int.Parse(Console.ReadLine());
Console.WriteLine("Простое: " + prostoe(num));
string str = "Текст (   внутри скобок)   и    много пробелов.    ";
Console.WriteLine("Результат: \"" + CleanSpaces(str) + "\"");
