// Se da o secventa de n numere.  se determine cate din ele sunt pare.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int nule = 0;int poz = 0; int neg = 0;
for (int i = 1; i <= n; i++)
{
    Console.Write($"Numarul {i}: ");
    int x = int.Parse(Console.ReadLine());
    if (x  == 0)
        nule++;
    else if (x > 0) { poz++; }
    else { neg++; }
}
Console.WriteLine($"Numerele nule sunt: {nule}");
Console.WriteLine($"Numerele pozitive sunt: {poz}");
Console.WriteLine($"Numerele negative sunt: {neg}");
