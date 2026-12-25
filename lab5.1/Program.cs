
char[,] matrix = new char[5, 4];
char[] symbols = { '+', '*', 'a', 'b', '0', '-' };
Random rnd = new Random();
int Plus = 0, Star = 0;
Console.WriteLine("Матрица символов 5x4:");
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 4; j++)
    {
        matrix[i, j] = symbols[rnd.Next(symbols.Length)];
        Console.Write(matrix[i, j] + " ");
        if (matrix[i, j] == '+') Plus++;
        else if (matrix[i, j] == '*') Star++;
    }
    Console.WriteLine();
}
Console.WriteLine($"\nСимвол '+' встречается: {Plus} раз(а)");
Console.WriteLine($"Символ '*' встречается: {Star} раз(а)");
