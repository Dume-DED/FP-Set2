  // Cate grupuri de numere consecutive diferite de zero sunt intr-o secventa de n numere.
// Considerati fiecare astfel de grup ca fiind un cuvant, zero fiind delimitator de cuvinte.
// De exemplu, pentru secventa 1, 2, 0, 3, 4, 5, 0, 0, 6, 7, 0, 0 raspunsul este 3.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int count = 0;
int anterior = 0;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());
    if (x != 0 && anterior == 0)
    {
        count++;
    }
    anterior = x;
}
Console.WriteLine($"Numarul de grupuri de numere consecutive diferite de zero este: {count}");
