int numero = 1;
int contador = 0;

while (numero != 0)
{
    Console.Write("Ingrese un número (0 para salir): ");
    numero = int.Parse(Console.ReadLine());

    if (numero > 0)
    {
        contador++;
    }
}

Console.WriteLine("Cantidad de números positivos: " + contador);