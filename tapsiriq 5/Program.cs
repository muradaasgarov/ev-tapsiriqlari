Console.Write("Ededi  daxil edin: ");
int m = Convert.ToInt32(Console.ReadLine());
int say = 0;
for (int i = 1; i <= m; i++)
{
    if (i % 3 == 0)
    {
        say++;
    }
}
Console.WriteLine("3-ə bölünən ədədlərin sayı: " + say);