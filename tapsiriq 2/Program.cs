Console.Write("Ededi daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());
int say = 0;
for (int i = 1; i <= n; i++)
{
    if (n % i == 0)
    {
        say++;
    }
}
if (say == 2)
{
    Console.WriteLine("Eded sadedir.");
}
else if (say > 2)
{
    Console.WriteLine("Eded murekkebdir.");
}
else
{  Console.WriteLine("Eded ne sade ne murekkeb.");
}
