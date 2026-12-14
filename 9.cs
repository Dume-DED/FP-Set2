//sa se determine daca o secventa de n numere este monotona.
//Secventa monotona = secventa monoton crescatoare sau monoton descrescatoare. 
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
int anterior = 0;
int crescator = 0;
int descrescator = 0;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());
    if(anterior != 0)
    {
        if(x > anterior)
        {
            crescator++;
        }
        else if (x < anterior)
        {
            descrescator++;
        }
    }
    anterior = x;
}

    if (crescator == n - 1 || descrescator == n - 1)
    {
        Console.WriteLine("Secventa este monotona.");
    }
    else
    {
        Console.WriteLine("Secventa nu este monotona.");
    }

