Console.Write("1-ci mehsulun qiymetini daxil edin: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("2-ci mehsulun qiymetini daxil edin: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("3-ci mehsulun qiymetini daxil edin: ");
double c = Convert.ToDouble(Console.ReadLine());

double enUcuz = a;
if (b < enUcuz)
{
    enUcuz = b;
}
if (c < enUcuz)
{
    enUcuz = c;
}

double cem = a + b + c;
double odenis = cem - enUcuz;

Console.WriteLine("Umumi mehsulun qiymeti: " + cem + "manat");
Console.WriteLine("Pulsuz mehsulun qiymeti: " + enUcuz + "manat");
Console.WriteLine("Odenilecek mebleg: " + odenis + "manat");
