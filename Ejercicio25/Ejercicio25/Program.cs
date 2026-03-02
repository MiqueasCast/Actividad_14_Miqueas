int options = 0;

while (options != 5)
{
    Console.Write("Menú: \n1. Sumar \n2. Restar \n3. Multiplicar \n4. Dividir \n5. Salir \n");
    Console.WriteLine("Ingrese opción: ");
    options = int.Parse(Console.ReadLine());

    switch (options)
    {
        case 1:
            Console.WriteLine("Sumar");
            break;
        case 2:
            Console.WriteLine("Restar");
            break;
        case 3:
            Console.WriteLine("Multiplicar");
            break;
        case 4:
            Console.WriteLine("Dividir");
            break;
        case 5:
            Console.WriteLine("Fin del programa");
            break;
        default:
            Console.WriteLine("Opción no valida");
            break;
    }
    Console.ReadLine();
    Console.Clear();
}