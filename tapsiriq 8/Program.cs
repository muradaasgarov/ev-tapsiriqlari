Console.WriteLine("3 reqemli ededi daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine());
if (n < 100 || n > 999)
{
    Console.WriteLine("Daxil etdiyiniz eded 3 reqemli deyil.");
}
else
{
    int yuzluk = n / 100;
    int onluq = (n / 10) % 10;
    int teklik = n % 10;
    
    int hasil = yuzluk * onluq * teklik;
    Console.WriteLine(yuzluk + " * " + onluq + " * " + teklik + " = " + hasil);
}
