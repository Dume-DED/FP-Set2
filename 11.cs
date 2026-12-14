// Se da o secventa de n numere. Se cere sa se calculeze suma inverselor acestor numere.
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
double suma = 0;
bool contineZero = false;
for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    int x = int.Parse(Console.ReadLine());

    if (x == 0)
    {
        contineZero = true;
    }
    else
    {
        suma = suma + 1.0 / x;
    }
}
if (contineZero)
{
    Console.WriteLine("Suma inverselor nu este definita deoarece secventa contine 0.");
}
else
{
    Console.WriteLine($"Suma inverselor este: {suma}");
}
