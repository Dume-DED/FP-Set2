// Determinati al n-lea numar din sirul lui Fibonacci.
// Sirul se construieste astfel: f1 = 0, f2 = 1, fn = f(n-1) + f(n-2).
Console.Write("n = ");
int n = int.Parse(Console.ReadLine());
long f1 = 0;
long f2 = 1;
long fn = 0;
if (n == 1)
{
    fn = f1;
}
else
{
    for (int i = 3; i <= n; i++)
    {
        fn = f1 + f2;
        f1 = f2;
        f2 = fn;
    }
    fn = f2;
}
Console.WriteLine($"Al {n}-lea numar din sirul lui Fibonacci este: {fn}");
