Console.Write("x-i daxil edin: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("y-i daxil edin: ");
int y = Convert.ToInt32(Console.ReadLine());

int netice = -1;
if (y != 0)
{
    for (int i = x; i >= 1; i--)
    {
        if (i % y == 0)
        {
            netice = i;
            break;
        }
    }
}
Console.WriteLine(netice);