Console.WriteLine("Ededi daxil edin: ");

int n = Convert.ToInt32(Console.ReadLine());

Console.Write("Bolenler: ");

for(int i = 1; i <= n; i++)
{
    if (n % i == 0)
    {
        Console.Write(i + " ");
    }
}
Console.WriteLine();   