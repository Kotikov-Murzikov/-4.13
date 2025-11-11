
Console.Write("Введите массу первого тела: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите объём первого тела: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите массу второго тела: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите объём второго тела: ");
double d = Convert.ToDouble(Console.ReadLine());

double t;
t = a/b;
double z = Math.Round(t, 2);
double f;
f = c/d;
double g = Math.Round(f, 2);

if (z > g)
{
    Console.WriteLine($"Плотность первого иатериала больше.");
}
else if (g > z)
{
    Console.WriteLine($"Плотность второго материала больше.");
}