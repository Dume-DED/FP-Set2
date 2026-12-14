// Se da o secventa de n numere. Care este numarul maxim de numere consecutive egale din secventa?
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int anterior = 0;
int lc = 0;
int lcmax = 0;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());
    if (i == 0 || x != anterior)
    {
        lc = 1;
    }
    else
    {
        lc++;
    }
    if (lc > lcmax)
    {
        lcmax = lc;
    }
    anterior = x;
}
Console.WriteLine($"Numarul maxim de numere consecutive egale este: {lcmax}");

