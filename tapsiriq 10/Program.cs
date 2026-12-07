Console.Write("X: ");
int x = Convert.ToInt32(Console.ReadLine());   
Console.Write("Y: ");
int y = Convert.ToInt32(Console.ReadLine());
Console.Write("Z: ");   
int z = Convert.ToInt32(Console.ReadLine());

int min = x;

if (y < min)
{
    min = y;
}
if (z < min)
    {
    min = z;
}
Console.WriteLine("En kicik eded: " + min);
