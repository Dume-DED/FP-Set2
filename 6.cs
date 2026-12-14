// Sa se determine daca numerele din secventa sunt in ordine crescatoare.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int ok = 1;
int anterior = 0;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());
    if (i > 0 && x <= anterior)
    {
        ok = 0;
    }
    anterior = x;
}
if (ok == 1)
{
    Console.WriteLine("Numerele sunt in ordine crescatoare.");
}
else
{
    Console.WriteLine("Numerele nu sunt in ordine crescatoare.");
}
