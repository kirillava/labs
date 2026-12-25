Console.Write("Количество работников: ");
int n = int.Parse(Console.ReadLine());
Worker[] list = new Worker[n];
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"\nРаботник №{i + 1}");
    Console.Write("Фамилия: ");
    list[i].LastName = Console.ReadLine();
    Console.Write("Год рождения: ");
    list[i].BirthYear = int.Parse(Console.ReadLine());
    Console.Write("Должность: ");
    list[i].Position = Console.ReadLine();
    Console.Write("Зарплата: ");
    list[i].Salary = double.Parse(Console.ReadLine());
    Console.Write("Образование: ");
    list[i].Education = Console.ReadLine();
}
int minIndex = 0;
for (int i = 1; i < n; i++)
{
    if (list[i].BirthYear > list[minIndex].BirthYear)
    {
        minIndex = i;
    }
}
Console.WriteLine("\nСамый младший работник:");
Console.WriteLine("Фамилия: " + list[minIndex].LastName);
Console.WriteLine("Год рождения: " + list[minIndex].BirthYear);
Console.WriteLine("Должность: " + list[minIndex].Position);
Console.WriteLine("Зарплата: " + list[minIndex].Salary);
Console.WriteLine("Образование: " + list[minIndex].Education);
struct Worker
{
    public string LastName;
    public int BirthYear;
    public string Position;
    public double Salary;
    public string Education;
}
