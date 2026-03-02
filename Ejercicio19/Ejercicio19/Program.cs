Console.Write("Ingrese número: ");
int numero = int.Parse(Console.ReadLine());

int contador = 1;
while (contador <= 10)
{
    Console.WriteLine($"{numero} x {contador} = {numero *  contador}");
    contador++;
}