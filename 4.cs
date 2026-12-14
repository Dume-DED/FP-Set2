// Se da o secventa de n numere. Determinati pe ce pozitie se afla in secventa un numara a.
// Se considera ca primul element din secventa este pe pozitia zero.
// Daca numarul nu se afla in secventa raspunsul va fi -1. 
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
Console.Write("a = ");
int a = int.Parse(Console.ReadLine());
int index = -1;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i}: ");
    int x = int.Parse(Console.ReadLine());
    if(x == a)
    {
        index = i;
    }
}

if(index != -1)
{
    Console.WriteLine($"Numarul {a} se afla pe pozitia {index}");
}
else
{
    Console.WriteLine($"Numarul {a} nu se afla in secventa");
}
