Console.Write("Ingrese un número: ");
int numero = int.Parse(Console.ReadLine());

int resultado = 1;

while (numero > 0)
{
    resultado *= numero;
    numero--;
}

Console.WriteLine("El factorial es: " + resultado);