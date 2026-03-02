Console.Write("Ingrese número: ");
int numero = int.Parse(Console.ReadLine());

int contador = 0;

while (numero > 0)
{
    numero /= 10;
    contador++;
}

Console.WriteLine($"El número tiene {contador} digitos");