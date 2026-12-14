using System;

// Se da o secventa de n numere. Sa se determine cate din ele sunt pare.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int pare = 0;
for (int i = 1; i <= n; i++)
{
    Console.Write($"Numarul {i}: ");
    int x = int.Parse(Console.ReadLine());
    if (x % 2 == 0)
        pare++;
}
Console.WriteLine($"Numarul de elemente pare este: {pare}");
