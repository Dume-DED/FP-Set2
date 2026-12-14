using System;
using System.IO;
//Se da o secventa de n numere. Sa se determine cate din ele sunt pare
using StreamReader fin = new StreamReader("TextFile2.txt");
string linie = fin.ReadLine();

int[] v = Array.ConvertAll(
    linie.Split(' ', StringSplitOptions.RemoveEmptyEntries), int.Parse);
int par = 0;
foreach (int x in v)
{
    if (x % 2 == 0)
    {
        par++;
    }
}
Console.WriteLine($"Numarul de elemente pare este: {par}");
