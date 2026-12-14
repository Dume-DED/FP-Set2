// Sa se determine cea mai mare si cea mai mica valoare din secventa.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int maxim = int.MinValue;
int minim = int.MaxValue;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());
    if (x > maxim)
    {
        maxim = x;
    }
    if (x < minim)
    {
        minim = x;
    }
}
Console.WriteLine($"Cea mai mare valoare este: {maxim}");
Console.WriteLine($"Cea mai mica valoare este: {minim}");
