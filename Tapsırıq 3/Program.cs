Console.Write("Ededi daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());

int merte = 1;
while (n > 0)
{
    int reqem = n % 10;

    if (merte == 1)
        Console.WriteLine("Teklikler: " + reqem);
    else if (merte == 2)
        Console.WriteLine("Onluqlar: " + reqem);
    else if (merte == 3)
        Console.WriteLine("Yuzlukler: " + reqem);
    else if (merte == 4)
        Console.WriteLine("Minlikler: " + reqem);
    else
        Console.WriteLine(merte + "-ci mertebe: " + reqem);
    n = n / 10;
    merte++;
}