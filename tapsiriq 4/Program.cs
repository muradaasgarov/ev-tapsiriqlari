Console.Write("Ededi daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());
if (n <= 0)
{
    Console.WriteLine("Quvveti deyil");
}
else
{
    while (n % 2 == 0)
    {
        n = n / 2;
    }

    if (n == 1)
    {
        Console.WriteLine("Eded quvvetdir");
    }
    else
    {
        Console.WriteLine("Eded quvvet deyil");
    }
}