int sumador = 0;

while (sumador < 100)
{
    Console.WriteLine("Ingrese número: ");
    int numero = int.Parse(Console.ReadLine());
    sumador += numero;
    if (sumador > 100)
    {
        Console.WriteLine(sumador);
    }
}

